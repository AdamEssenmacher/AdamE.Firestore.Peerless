package com.adame.firestore.peerless

import com.google.firebase.Timestamp
import com.google.firebase.firestore.Blob
import com.google.firebase.firestore.BsonObjectId
import com.google.firebase.firestore.BsonTimestamp
import com.google.firebase.firestore.Decimal128Value
import com.google.firebase.firestore.DocumentChange
import com.google.firebase.firestore.DocumentSnapshot
import com.google.firebase.firestore.FirebaseFirestore
import com.google.firebase.firestore.FirebaseFirestoreException
import com.google.firebase.firestore.Int32Value
import com.google.firebase.firestore.MaxKey
import com.google.firebase.firestore.MetadataChanges
import com.google.firebase.firestore.MinKey
import com.google.firebase.firestore.QueryDocumentSnapshot
import com.google.firebase.firestore.QuerySnapshot
import com.google.firebase.firestore.RecordingQuery
import com.google.firebase.firestore.RegexValue
import com.google.firebase.firestore.UserDataReader
import com.google.firebase.firestore.core.DocumentViewChange
import com.google.firebase.firestore.core.EventManager
import com.google.firebase.firestore.core.OnlineState
import com.google.firebase.firestore.core.OrderBy
import com.google.firebase.firestore.core.QueryListener
import com.google.firebase.firestore.core.ViewSnapshot
import com.google.firebase.firestore.model.DatabaseId
import com.google.firebase.firestore.model.Document
import com.google.firebase.firestore.model.DocumentCollections
import com.google.firebase.firestore.model.DocumentKey
import com.google.firebase.firestore.model.DocumentSet
import com.google.firebase.firestore.model.FieldPath
import com.google.firebase.firestore.model.MutableDocument
import com.google.firebase.firestore.model.ResourcePath
import com.google.firebase.firestore.model.SnapshotVersion
import com.google.firebase.firestore.remote.TargetChange
import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNotSame
import org.junit.Assert.assertNull
import org.junit.Assert.assertSame
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test
import java.io.File
import java.lang.reflect.Constructor
import java.nio.ByteBuffer
import java.nio.ByteOrder
import java.util.Random
import com.google.firebase.firestore.Query as PublicQuery
import com.google.firebase.firestore.core.Query as CoreQuery

/**
 * Which snapshots the encoder sends a frame for, which frame it chooses, and what a changes-only frame holds, against
 * the SDK's own snapshots: each one comes from the SDK's View of a query, fed documents the way its sync engine feeds
 * it, and reaches the encoder through the SDK's own QueryListener, so the change lists, their order and which
 * snapshots a listener is raised are Firestore's and not this test's idea of them. Every changes-only frame is
 * applied here, by the rule in docs/wire-format.md, to the result the frames before it left, and must give the
 * snapshot's own result. And a second QueryListener, registered the way the app asked, says for every snapshot
 * whether the app is to be shown it.
 *
 * Nothing here needs a device, but it does reach into the SDK: a QuerySnapshot has no public constructor and needs a
 * FirebaseFirestore, which the documents used here never consult. The shim's tests pin SDK 27.3.0.
 */
class EncodeQueryTest {
    // Stored as maps with reserved keys. The SDK must hand each back as its own type, and the encoder must name that type.
    @Test
    fun bsonValuesReadFromTheSdkAreUnsupported() {
        val values = mapOf(
            "min" to MinKey.instance(), "max" to MaxKey.instance(), "regex" to RegexValue("a", "i"),
            "int" to Int32Value(7), "oid" to BsonObjectId("507f191e810c19729de860ea"), "time" to BsonTimestamp(1, 2),
            "decimal" to Decimal128Value("1.5"), "binary" to Blob.createBsonBinary(128, byteArrayOf(5, 6)),
        )
        val fields = READER.parseSetData(values + ("rank" to 1L)).data
        val document = MutableDocument.newFoundDocument(
            DocumentKey.fromPathString("items/a"), SnapshotVersion(Timestamp(1, 0)), fields)
        val listener = Listener(FULL)
        listener.server(document)
        val read = listener.lastSnapshot.documents.single().data!!
        for ((name, value) in values) {
            assertEquals(value, read[name])
            val writer = FrameWriter()
            writer.writeValue(read[name])
            val expected = FrameWriter().apply { writeUnsupported(value.javaClass.name) }
            assertArrayEquals(expected.toByteArray(), writer.toByteArray())
        }
    }

    @Test
    fun theFirstSnapshotIsSentInFullWithSequenceZero() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        assertEquals(listOf(FULL), listener.kinds)
        assertEquals(listOf("items/a", "items/b", "items/c"), listener.paths)
    }

    @Test
    fun aDocumentChangedInPlaceIsSentAlone() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(doc("b", 2, "changed"))
        assertEquals(listOf(FULL, CHANGES), listener.kinds)
        assertEquals(listOf(Change(MODIFIED, 1, 1)), listener.lastChanges)
        assertEquals(listOf("items/b"), listener.lastCarried)
        // Nothing pending and nothing but a change the app is told of: the SDK is asked once, for the frame's list.
        assertEquals(listOf(false, true), listener.asked)
        assertEquals(listOf(false, false), listener.probed)
    }

    @Test
    fun aDocumentThatMovesIsTakenOutAndPutBack() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(doc("a", 9))
        assertEquals(listOf(Change(MODIFIED, 0, 2)), listener.lastChanges)
        assertEquals(listOf("items/b", "items/c", "items/a"), listener.paths)
    }

    @Test
    fun removalsAdditionsAndModificationsInOneSnapshot() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        listener.server(gone("b"), gone("d"), doc("e", 0), doc("f", 10), doc("c", 3, "changed"), doc("a", 5))
        assertEquals(listOf(FULL, CHANGES), listener.kinds)
        assertEquals(listOf("items/e", "items/c", "items/a", "items/f"), listener.paths)
        // The SDK lists removals, then additions, then modifications, which is what keeps the decoder's working list
        // within the larger of the two results.
        assertEquals(listOf(REMOVED, REMOVED, ADDED, ADDED, MODIFIED, MODIFIED), listener.lastChanges.map { it.type })
        assertEquals(4, listener.lastCarried.size)
    }

    @Test
    fun aFullLimitQueryTradesItsLastDocumentForANewOne() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS, limit = 3)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(doc("z", 0))
        assertEquals(listOf(Change(REMOVED, 2, -1), Change(ADDED, -1, 0)), listener.lastChanges)
        assertEquals(listOf("items/z", "items/a", "items/b"), listener.paths)
    }

    // An emptied result is a full frame with nothing in it, which costs less than the list of what left. And against
    // an empty base the SDK lists every document as added; that is sent as the full frame it amounts to. Neither
    // asks the SDK for anything, in every mode.
    @Test
    fun anEmptiedResultAndWhatFollowsItAreSentInFull() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2))
        listener.server(gone("a"), gone("b"))
        assertEquals(listOf(FULL, FULL), listener.kinds)
        assertEquals(emptyList<String>(), listener.paths)
        listener.server(doc("c", 3))
        assertEquals(listOf(FULL, FULL, FULL), listener.kinds)
        assertEquals(listOf(false, false, false), listener.asked)
        assertEquals(listOf(false, false, false), listener.probed)
        // The full frame is a base like any other.
        listener.server(doc("c", 3, "changed"))
        assertEquals("FFFC", listener.trace)
    }

    // ---- Which snapshots the app is shown, and what is sent for the others. ----

    // A local write is a changes-only frame that carries the written document with its pending writes, in a snapshot
    // that has them. An app that didn't ask for metadata changes isn't shown the acknowledgement, in which only the
    // document's pending state changes; the document is sent all the same, in a frame that says the app isn't shown
    // it, so what .NET keeps is what the SDK holds.
    @Test
    fun aLocalWriteAndItsAcknowledgementAreChangesOnlyFrames() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(doc("a", 1, "changed"))
        listener.local(doc("c", 3, "written here", pending = true))
        assertEquals("FCC", listener.trace)
        assertEquals(listOf(Change(MODIFIED, 2, 2)), listener.lastChanges)
        assertEquals(listOf("items/c"), listener.lastCarried)
        // Section 1 says the snapshot has pending writes, and the carried document's flags say it exists and has them.
        assertArrayEquals(byteArrayOf(0x02), listener.lastFrame.section(1))
        assertEquals(0x05, carriedFlags(listener.lastFrame, "items/c"))
        assertEquals(listOf(false, false, true), listener.held.map { it.pending })
        // The write changed the document where it is, around pending writes, which could have been a change of
        // pending state alone: only the SDK's list without metadata changes says it wasn't.
        assertEquals(true, listener.probed.last())

        // A change from outside while the write is pending: the written document isn't in the frame and keeps its
        // pending writes, and the snapshot still has them.
        listener.server(doc("b", 2, "changed"))
        assertEquals("FCCC", listener.trace)
        assertEquals(listOf("items/b"), listener.lastCarried)
        assertArrayEquals(byteArrayOf(0x02), listener.lastFrame.section(1))
        assertEquals(0x01, carriedFlags(listener.lastFrame, "items/b"))
        assertEquals(listOf(false, false, true), listener.held.map { it.pending })

        // The server's echo of the write changes only that document's pending state.
        listener.server(doc("c", 3, "written here"))
        assertEquals("FCCCc", listener.trace)
        assertEquals(listOf(Change(MODIFIED, 2, 2)), listener.lastChanges)
        assertEquals(listOf("items/c"), listener.lastCarried)
        assertArrayEquals(byteArrayOf(0x00), listener.lastFrame.section(1))
        assertEquals(0x01, carriedFlags(listener.lastFrame, "items/c"))
        assertEquals(listOf(false, false, false), listener.held.map { it.pending })

        listener.server(doc("b", 2, "changed again"))
        assertEquals("FCCCcC", listener.trace)
        assertEquals(listOf(0, 1, 2, 3, 4, 5), listener.sequences)
    }

    // An app that asked for metadata changes is shown every snapshot, as the SDK shows it every one, and nothing has
    // to be asked of the SDK to know it.
    @Test
    fun anAppThatAskedForMetadataChangesIsShownEverySnapshot() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS, metadata = true)
        listener.cache(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server()
        assertEquals(emptyList<Change>(), listener.lastChanges)
        listener.local(doc("c", 3, "written here", pending = true))
        listener.server(doc("c", 3, "written here"))
        assertEquals(listOf("items/c"), listener.lastCarried)
        assertEquals(0x01, carriedFlags(listener.lastFrame, "items/c"))
        listener.local(doc("a", 1, pending = true)) // a write of what was there
        listener.server(doc("a", 1))
        listener.offline()
        assertEquals("FCCCCCC", listener.trace)
        assertEquals(List(7) { false }, listener.probed)
        assertEquals(listOf(0, 1, 2, 3, 4, 5, 6), listener.sequences)
    }

    // The first snapshot is the listener's initial event, which the SDK raises to every listener alike, whatever
    // its metadata says.
    @Test
    fun theFirstSnapshotIsShownWhateverItsMetadata() {
        for (metadata in listOf(false, true)) {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS, metadata = metadata)
            listener.local(doc("a", 1, pending = true), doc("b", 2))
            assertTrue(listener.lastSnapshot.metadata.isFromCache)
            assertTrue(listener.lastSnapshot.metadata.hasPendingWrites())
            assertEquals("F", listener.trace)
            assertEquals(listOf(false), listener.asked)
            assertEquals(listOf(false), listener.probed)
            assertEquals(listOf(true, false), listener.held.map { it.pending })
        }
    }

    // The stale value the design closes. The app writes a value the SDK's comparison calls equal to the one that is
    // there (on Android: a NaN with another payload). To the SDK only the document's pending state changes, so a
    // listener registered without metadata changes is never given the new document, and a changes-only frame made
    // from that listener's list for some later snapshot would leave the old value in .NET. Listening with metadata
    // changes, the encoder is given it, and sends it in a frame the app isn't shown.
    @Test
    fun aLocalWriteTheSdkCallsEqualStillReachesDotNet() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2, score = NAN_ONE), doc("c", 3))
        val before = listener.held[1].fields

        listener.local(doc("b", 2, score = NAN_TWO, pending = true))
        assertTrue(listener.lastSnapshot.metadata.hasPendingWrites())
        // Not shown to the app: the list the app's own listener would get is empty.
        assertEquals(emptyList<Any>(), listener.lastSnapshot.documentChanges)
        assertEquals("Fc", listener.trace)
        assertEquals(listOf(Change(MODIFIED, 1, 1)), listener.lastChanges)
        assertEquals(listOf("items/b"), listener.lastCarried)
        assertEquals(0x05, carriedFlags(listener.lastFrame, "items/b"))
        assertEquals("the platform keeps a NaN's payload", 1L, NAN_ONE.toRawBits() and 0xF)
        assertTrue("the frame carries the written NaN", contains(listener.lastFrame.section(2), bits(NAN_TWO)))
        assertFalse(contains(listener.lastFrame.section(2), bits(NAN_ONE)))
        assertFalse("what .NET holds changed", before == listener.held[1].fields)

        // And its echo: nothing pending on this side, the same NaN, and again a frame the app isn't shown.
        listener.server(doc("b", 2, score = NAN_TWO))
        assertEquals("Fcc", listener.trace)
        assertEquals(0x01, carriedFlags(listener.lastFrame, "items/b"))

        // The snapshot the app is next shown carries only what changed in it, and .NET's copy of the document
        // written before is the SDK's, to the bit (which the listener here checks of every frame).
        listener.server(doc("a", 1, "changed"))
        assertEquals("FccC", listener.trace)
        assertEquals(listOf("items/a"), listener.lastCarried)
        assertEquals(listOf(0, 1, 2, 3), listener.sequences)
    }

    // The result moves from cache to server without any document changing. An app that asked for metadata changes
    // is shown it: no changes, no documents, and the decoder gives every document the frame's isFromCache.
    @Test
    fun aSyncStateChangeAloneIsAnEmptyChangesFrameForAnAppThatAskedForMetadataChanges() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES, metadata = true)
        listener.cache(doc("a", 1), doc("b", 2))
        assertTrue(listener.lastSnapshot.metadata.isFromCache)
        listener.server()
        assertFalse(listener.lastSnapshot.metadata.isFromCache)
        assertEquals(listOf(FULL, CHANGES), listener.kinds)
        assertEquals(emptyList<Change>(), listener.lastChanges)
        assertEquals(emptyList<String>(), listener.lastCarried)
        assertEquals(listOf(false, false), listener.held.map { it.fromCache })
    }

    // An app that didn't ask isn't shown it, and nothing is sent: no document was replaced, so .NET's result is
    // still the one to build on, and the next frame brings the new isFromCache with it.
    @Test
    fun aSyncStateChangeAloneSendsNothingAndKeepsTheBase() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.cache(doc("a", 1), doc("b", 2))
        listener.server()
        assertFalse(listener.lastSnapshot.metadata.isFromCache)
        assertEquals("F-", listener.trace)
        // The frame's own list said so: it was empty. The list without metadata changes wasn't needed.
        assertEquals(listOf(false, true), listener.asked)
        assertEquals(listOf(false, false), listener.probed)
        assertTrue(listener.encoder.baseValid)
        assertEquals(listOf(true, true), listener.held.map { it.fromCache })

        listener.server(doc("a", 1, "changed"))
        assertEquals("F-C", listener.trace)
        assertEquals(listOf("items/a"), listener.lastCarried)
        assertArrayEquals(byteArrayOf(0x00), listener.lastFrame.section(1))
        assertEquals(listOf(false, false), listener.held.map { it.fromCache })

        // There and back with nothing in between costs .NET nothing at all.
        listener.offline()
        listener.server()
        assertEquals("F-C--", listener.trace)
        // A document changes in the same snapshot as the result goes back to the cache: shown, without asking
        // further, because with no pending writes on either side a change of pending state alone can't be what the
        // list holds.
        listener.cache(doc("b", 2, "changed"))
        assertEquals("F-C--C", listener.trace)
        assertEquals(true, listener.asked.last())
        assertEquals(false, listener.probed.last())
        assertEquals(listOf(true, true), listener.held.map { it.fromCache })
        // A sequence is taken only by a frame.
        assertEquals(listOf(0, 1, 2), listener.sequences)
        assertEquals(3, listener.encoder.sent)
    }

    // The same while a write is pending on both sides: the list is empty, so no document was replaced.
    @Test
    fun aSyncStateChangeAloneAroundPendingWritesSendsNothingAndKeepsTheBase() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.cache(doc("a", 1), doc("b", 2))
        listener.local(doc("a", 1, "written here", pending = true))
        listener.server()
        assertTrue(listener.lastSnapshot.metadata.hasPendingWrites())
        assertFalse(listener.lastSnapshot.metadata.isFromCache)
        assertEquals("FC-", listener.trace)
        assertEquals(false, listener.probed.last())
        assertTrue(listener.encoder.baseValid)
        listener.server(doc("a", 1, "written here"))
        assertEquals("FC-c", listener.trace)
        assertEquals(listOf(false, false), listener.held.map { it.fromCache })
        assertEquals(listOf(false, false), listener.held.map { it.pending })
    }

    // A removal, an addition or a move is a change the app is told of whatever else the snapshot holds, so the list
    // the frame is made from settles it and the SDK isn't asked a second time.
    @Test
    fun aStructuralChangeIsShownWithoutAskingFurther() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        // A local write that moves its document.
        listener.local(doc("a", 9, pending = true))
        assertEquals(listOf(Change(MODIFIED, 0, 2)), listener.lastChanges)
        // A local write of a new document, and one from outside that leaves while it is pending.
        listener.local(doc("d", 4, pending = true))
        listener.server(gone("b"))
        assertEquals("FCCC", listener.trace)
        assertEquals(listOf(false, false, false, false), listener.probed)
        assertEquals(listOf("items/c", "items/d", "items/a"), listener.paths)
        assertEquals(listOf(false, true, true), listener.held.map { it.pending })
    }

    // A single write's acknowledgement is worth a frame. That of a large batch isn't: the app sees none of it, and
    // the SDK raises nothing for it to a listener registered the way the app asked. Nothing is sent, and since .NET
    // now lacks the documents the SDK replaced, the next snapshot the app is shown goes in full.
    @Test
    fun theAcknowledgementOfALargeBatchSendsNothingAndTheNextSnapshotIsFull() {
        val most = PeerlessListeners.Encoder.MIN_NOT_RAISED_CAP
        assertEquals(32, most)
        fun acknowledged(written: Int): Listener {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
            listener.server(*many(100))
            listener.local(*many(written, "written here", pending = true))
            assertEquals(written, listener.lastChanges.size)
            listener.server(*many(written, "written here"))
            return listener
        }

        val small = acknowledged(most)
        assertEquals("FCc", small.trace)
        assertEquals(most, small.lastChanges.size)
        small.server(doc("d99", 99, "changed"))
        assertEquals("FCcC", small.trace)

        val large = acknowledged(most + 1)
        assertEquals("FC-", large.trace)
        assertFalse(large.encoder.baseValid)
        // The write's own list said how long the acknowledgement's would be, so that one was never built: the SDK's
        // list without metadata changes, which is empty, settled it.
        assertEquals(listOf("", "md", "d"), large.lists)
        large.server(doc("d99", 99, "changed"))
        assertEquals("FC-F", large.trace)
        assertEquals(false, large.asked.last())
        // The full frame is a base again.
        large.server(doc("d98", 98, "changed"))
        assertEquals("FC-FC", large.trace)
        assertEquals(listOf(0, 1, 2, 3), large.sequences)
    }

    // An app that isn't shown metadata changes and writes the same documents of a thousand in one batch after another.
    // Up to a quarter of the result each acknowledgement is sent, so every write finds a base. Past it none is, and
    // none has its list built either; each write after the first is then a full frame. Whether the write's list is
    // large (more than half of the result) makes no difference to that, and nor does the back-off it starts.
    @Test
    fun repeatedBatchesAskForNoListThatWillNotBeSent() {
        val rounds = 5
        for (frames in listOf(PeerlessListeners.FRAMES_CHANGES, PeerlessListeners.FRAMES_CHANGES_ALWAYS)) {
            for (written in listOf(1, 32, 33, 250, 251, 500, 501, 1000)) {
                val label = "frames $frames, $written of 1,000"
                val listener = Listener(frames)
                listener.server(*many(1000))
                repeat(rounds) {
                    listener.local(*many(written, "round $it", pending = true))
                    listener.server(*many(written, "round $it"))
                }
                if (written <= 250) {
                    assertEquals(label, "F" + "Cc".repeat(rounds), listener.trace)
                    // The write: the frame's list, and the one that says the app is shown it. The acknowledgement:
                    // the same two, of which the second is empty.
                    assertEquals(label, listOf("") + List(2 * rounds) { "md" }, listener.lists)
                } else {
                    assertEquals(label, "FC-" + "F-".repeat(rounds - 1), listener.trace)
                    // Without a base, a write needs only the list that says the app is shown it.
                    assertEquals(label, listOf("", "md") + List(2 * rounds - 1) { "d" }, listener.lists)
                }
                // A large list starts a back-off of one snapshot: the second write, sent in full because the first
                // one's acknowledgement gave the base up. The acknowledgements after that one do the same without the
                // back-off having a part in it, and leave it as it is.
                val large = written > 500 && frames == PeerlessListeners.FRAMES_CHANGES
                assertEquals(label, if (large) 0 to 1 else 0 to 0, listener.backOff)

                // What comes next from outside: built on the last acknowledgement, or in full for want of a base.
                listener.server(doc("d999", 999, "outside"))
                assertEquals(label, if (written <= 250) 'C' else 'F', listener.trace.last())
                assertEquals(label, if (written <= 250) "m" else "", listener.lists.last())
                listener.server(doc("d998", 998, "outside"))
                assertEquals(label, 'C', listener.trace.last())
                assertEquals(label, "m", listener.lists.last())
                assertEquals(label, 0 to 0, listener.backOff)
                assertEquals(label, List(listener.kinds.size) { it }, listener.sequences)
            }
        }
    }

    // An app that asked for metadata changes is shown the acknowledgements, so each is a frame made from the list it
    // needs, however long, and the other list is never asked for.
    @Test
    fun repeatedBatchesOfAnAppThatAskedForMetadataChangesAskForTheFramesListAlone() {
        for (written in listOf(1, 33, 251, 500)) {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES, metadata = true)
            listener.server(*many(1000))
            repeat(4) {
                listener.local(*many(written, "round $it", pending = true))
                listener.server(*many(written, "round $it"))
            }
            assertEquals("$written of 1,000", "F" + "CC".repeat(4), listener.trace)
            assertEquals("$written of 1,000", listOf("") + List(8) { "m" }, listener.lists)
        }
        // More than half: the back-off, which a shown acknowledgement takes part in like any snapshot.
        val large = Listener(PeerlessListeners.FRAMES_CHANGES, metadata = true)
        large.server(*many(1000))
        repeat(5) {
            large.local(*many(501, "round $it", pending = true))
            large.server(*many(501, "round $it"))
        }
        assertEquals("F" + "CF" + "CF" + "FC" + "FF" + "FF", large.trace)
        assertEquals(listOf("", "m", "", "m", "", "", "m", "", "", "", ""), large.lists)
        assertEquals(0 to 4, large.backOff)
    }

    // The quarter is of the result the acknowledgement is for, not of the one before the write: forty documents
    // created make a result of 160 or of 159.
    @Test
    fun theLimitOnAnUnseenListIsAQuarterOfTheNewResult() {
        for ((before, sent) in listOf(120 to true, 119 to false)) {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
            listener.server(*many(before))
            listener.local(*Array(40) { doc("e$it", 1000L + it, pending = true) })
            assertEquals(List(40) { ADDED }, listener.lastChanges.map { it.type })
            listener.server(*Array(40) { doc("e$it", 1000L + it) })
            assertEquals("$before and 40 more", if (sent) "FCc" else "FC-", listener.trace)
            // Documents added are shown without asking further.
            assertEquals("$before and 40 more", listOf("", "m", if (sent) "md" else "d"), listener.lists)
        }
    }

    // What says that a list would be too long is the list of the snapshot just before, if that had pending writes, and
    // nothing older. (A result of 200: fifty documents are sent unseen, fifty-one are not.)
    @Test
    fun onlyTheSnapshotJustBeforeSaysThatAnUnseenListWouldBeTooLong() {
        fun listening() = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS).apply { server(*many(200)) }

        // A long list of a snapshot with nothing pending says nothing about the write after it, or about that
        // write's acknowledgement.
        val settled = listening()
        settled.server(*many(100, "outside"))
        settled.local(doc("d0", 0, "here", pending = true))
        settled.server(doc("d0", 0, "here"))
        assertEquals("FCCc", settled.trace)
        assertEquals(listOf("", "m", "md", "md"), settled.lists)

        // Nor does the acknowledgement of a long write, here together with sixty changes from outside: it has nothing
        // pending either, and the long write is no longer the snapshot just before. Without a base only the list
        // without metadata changes is built for the acknowledgement, which makes no difference.
        for (hasBase in listOf(true, false)) {
            val acknowledged = listening()
            acknowledged.local(*many(90, "here", pending = true))
            if (!hasBase) assertTrue(acknowledged.encoder.takeBase())
            acknowledged.server(*many(90, "here"), *Array(60) { doc("d${100 + it}", 100L + it, "outside") })
            assertFalse(acknowledged.lastSnapshot.metadata.hasPendingWrites())
            acknowledged.local(doc("d0", 0, "again", pending = true))
            acknowledged.server(doc("d0", 0, "again"))
            assertEquals("base $hasBase", if (hasBase) "FCCCc" else "FCFCc", acknowledged.trace)
            assertEquals("base $hasBase", listOf("", "md", if (hasBase) "dm" else "d", "md", "md"), acknowledged.lists)
        }

        // A snapshot that still has the long write's documents pending, but is sent in full for its size, with no list
        // built: the write before it is no longer the snapshot just before. What follows acknowledges one document,
        // which is sent.
        val shrunk = listening()
        shrunk.local(*many(90, "here", pending = true))
        shrunk.server(*Array(110) { gone("d${90 + it}") })
        assertTrue(shrunk.lastSnapshot.metadata.hasPendingWrites())
        shrunk.server(doc("d0", 0, "here"))
        assertEquals("FCFc", shrunk.trace)
        assertEquals(listOf("", "md", "", "md"), shrunk.lists)

        // A long write followed by a short one, both pending. The short one is asked about first, for all the encoder
        // knows it is the acknowledgement; the app is shown it, so the frame's list is needed after all. That list was
        // short, so the acknowledgement of both has its list built, and it is too long to send.
        val followed = listening()
        followed.local(*many(100, "here", pending = true))
        followed.local(doc("d150", 150, "here", pending = true))
        followed.server(*many(100, "here"), doc("d150", 150, "here"))
        assertEquals("FCC-", followed.trace)
        assertEquals(listOf("", "md", "dm", "md"), followed.lists)
        assertFalse(followed.encoder.baseValid)

        // The acknowledgement in two halves. The first gives the base up, so nothing is left to spare the second.
        val halves = listening()
        halves.local(*many(100, "here", pending = true))
        halves.server(*many(60, "here"))
        assertTrue(halves.lastSnapshot.metadata.hasPendingWrites())
        halves.server(*many(100, "here"))
        assertFalse(halves.lastSnapshot.metadata.hasPendingWrites())
        halves.server(doc("d150", 150, "outside"))
        assertEquals("FC--F", halves.trace)
        assertEquals(listOf("", "md", "d", "d", ""), halves.lists)

        // The frame's list is the one that counts when both were built: here 61 documents, of which the app is told of
        // one. So the rest of the acknowledgement is taken for a long one, though its forty would have been sent.
        val both = listening()
        both.local(*many(100, "here", pending = true))
        both.server(*many(60, "here"), doc("d150", 150, "outside"))
        assertEquals(61, both.lastChanges.size)
        both.server(*many(100, "here"))
        assertEquals("FCC-", both.trace)
        assertEquals(listOf("", "md", "dm", "d"), both.lists)

        // The acknowledgement together with a document added from outside: a result of another size is always shown,
        // so the frame's list is asked for at once, and it says so by itself.
        val added = listening()
        added.local(*many(100, "here", pending = true))
        added.server(*many(100, "here"), doc("e0", 1000, "outside"))
        assertEquals("FCC", added.trace)
        assertEquals(listOf("", "md", "m"), added.lists)

        // Going offline while a long write is pending: nothing was replaced, which only the frame's list would have
        // said, so the base goes with it.
        val offline = listening()
        offline.local(*many(100, "here", pending = true))
        offline.offline()
        assertEquals("FC-", offline.trace)
        assertEquals(listOf("", "md", "d"), offline.lists)
        assertFalse(offline.encoder.baseValid)
    }

    // The same when the snapshot with the pending writes had no list, or only one, built for it.
    @Test
    fun aWriteWithoutAFramesListSaysWhatItCanOfItsAcknowledgement() {
        // The listener's first snapshot, and one sent in full for its size alone: no list at all, so the
        // acknowledgement has its list built, and it is too long to send.
        val first = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        first.local(*many(200, pending = true))
        first.server(*many(200))
        assertEquals("F-", first.trace)
        assertEquals(listOf("", "md"), first.lists)
        val grown = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        grown.server(*many(10))
        grown.local(*Array(90) { doc("e$it", 1000L + it, pending = true) })
        grown.server(*Array(90) { doc("e$it", 1000L + it) })
        assertEquals("FF-", grown.trace)
        assertEquals(listOf("", "", "md"), grown.lists)

        // No base: the list that says the app is shown the write is the only one, and it is as long.
        val bare = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        bare.server(*many(200))
        assertTrue(bare.encoder.takeBase())
        bare.local(*many(100, "here", pending = true))
        bare.server(*many(100, "here"))
        assertEquals("FF-", bare.trace)
        assertEquals(listOf("", "d", "d"), bare.lists)

        // The SDK can't build the frame's list: the other one counts. It can't build that one: nothing does.
        val listless = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listless.server(*many(200))
        listless.failChanges = IllegalStateException("no list")
        listless.local(*many(100, "here", pending = true))
        listless.failChanges = null
        listless.server(*many(100, "here"))
        assertEquals("FF-", listless.trace)
        assertEquals(listOf("", "md", "d"), listless.lists)
        val unknown = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        unknown.server(*many(200))
        assertTrue(unknown.encoder.takeBase())
        unknown.failProbe = IllegalStateException("no list")
        unknown.local(*many(100, "here", pending = true))
        unknown.failProbe = null
        unknown.server(*many(100, "here"))
        assertEquals("FF-", unknown.trace)
        assertEquals(listOf("", "d", "md"), unknown.lists)

        // A long write after a long write, for which the frame's list can't be built: the other list was asked for
        // first, and counts.
        val again = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        again.server(*many(200))
        again.local(*many(100, "here", pending = true))
        again.failChanges = IllegalStateException("no list")
        again.local(*many(100, "again", pending = true))
        again.failChanges = null
        again.server(*many(100, "again"))
        assertEquals("FCF-", again.trace)
        assertEquals(listOf("", "md", "dm", "d"), again.lists)
    }

    // The snapshot after a long write need not be its acknowledgement alone. When the app is shown it, the frame's
    // list is asked for as it would have been, and everything that follows from that list is the same.
    @Test
    fun aSnapshotTheAppIsShownAfterAll() {
        fun written(): Listener {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
            listener.server(*many(200))
            listener.local(*many(100, "here", pending = true))
            assertEquals("FC", listener.trace)
            assertEquals(0 to 0, listener.backOff)
            return listener
        }
        // The acknowledgement together with a change from outside: 101 of 200 documents in one changes-only frame the
        // app is shown, and a large list.
        val mixed = written()
        mixed.server(*many(100, "here"), doc("d150", 150, "outside"))
        assertEquals("FCC", mixed.trace)
        assertEquals("dm", mixed.lists.last())
        assertEquals(101, mixed.lastChanges.size)
        assertEquals(1 to 1, mixed.backOff)

        // The SDK can't say whether the app is shown the acknowledgement, so it is, from the frame's list.
        val unsure = written()
        unsure.failProbe = IllegalStateException("no list")
        unsure.unjudged = true
        unsure.server(*many(100, "here"))
        assertEquals("FCC", unsure.trace)
        assertEquals("dm", unsure.lists.last())

        // And can't build that one either: in full, without being asked for the first list again.
        val neither = written()
        neither.failProbe = OutOfMemoryError("no list")
        neither.failChanges = OutOfMemoryError("no list")
        neither.unjudged = true
        neither.server(*many(100, "here"))
        assertEquals("FCF", neither.trace)
        assertEquals("dm", neither.lists.last())

        // While backing off neither list is asked for but the one that says whether the app is shown the snapshot.
        val backingOff = Listener(PeerlessListeners.FRAMES_CHANGES)
        backingOff.server(*many(200))
        backingOff.local(*many(150, "here", pending = true))
        assertEquals(1 to 1, backingOff.backOff)
        backingOff.server(*many(150, "here"), doc("d180", 180, "outside"))
        assertEquals("FCF", backingOff.trace)
        assertEquals("d", backingOff.lists.last())
        assertEquals(0 to 1, backingOff.backOff)
    }

    // Without a base there is no list to make a frame from, so only the question of whether the app is shown the
    // snapshot is left, and the SDK's list without metadata changes answers it.
    @Test
    fun withoutABaseTheSdkIsAskedOnlyWhetherTheAppIsShownTheSnapshot() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.cache(doc("a", 1), doc("b", 2))
        // A base that can't be used: the callback before this one sent nothing because it failed.
        assertTrue(listener.encoder.takeBase())
        listener.server()
        assertEquals("F-", listener.trace)
        assertEquals(listOf(false, false), listener.asked)
        assertEquals(listOf(false, true), listener.probed)
        // No document was replaced, but there was no base to keep.
        assertFalse(listener.encoder.baseValid)
        listener.server(doc("a", 1, "changed"))
        assertEquals("F-F", listener.trace)

        // A local write and its acknowledgement, each after a callback that left no base.
        assertTrue(listener.encoder.takeBase())
        listener.local(doc("b", 2, "written here", pending = true))
        assertEquals("F-FF", listener.trace)
        assertTrue(listener.encoder.takeBase())
        listener.server(doc("b", 2, "written here"))
        assertEquals("F-FF-", listener.trace)
        assertEquals(listOf(false, true, false, true, true), listener.probed)
        assertFalse(listener.encoder.baseValid)
        listener.server(doc("a", 1, "again"))
        assertEquals("F-FF-F", listener.trace)
        assertEquals(listOf(0, 1, 2, 3), listener.sequences)
    }

    // A snapshot sent in full for its size alone, and one in which the SDK can't build the frame's list, are still
    // snapshots the app may or may not be shown.
    @Test
    fun aResultOfAnotherSizeIsShownWithoutAskingAnything() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.cache(doc("a", 1), doc("b", 2))
        // The server's answer: the result is no longer from the cache, and has grown past twice its size. The base
        // held the documents of the snapshot before, so a result of another size gained a document, which is shown.
        listener.server(doc("c", 3), doc("d", 4), doc("e", 5))
        assertEquals("FF", listener.trace)
        assertEquals(listOf(false, false), listener.asked)
        assertEquals(listOf(false, false), listener.probed)
    }

    @Test
    fun whenTheSdkCannotBuildTheFramesListItIsStillAskedWhetherTheAppIsShownTheSnapshot() {
        val failures = listOf(IllegalStateException("no list"), OutOfMemoryError("no list"), AssertionError("no list"))
        for (failure in failures) {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
            listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
            listener.failChanges = failure
            listener.local(doc("c", 3, "written here", pending = true))
            assertEquals("$failure", "FF", listener.trace)
            listener.server(doc("c", 3, "written here"))
            assertEquals("$failure", "FF-", listener.trace)
            assertEquals(listOf(false, true, true), listener.asked)
            assertEquals(listOf(false, true, true), listener.probed)
            // Documents were replaced that .NET wasn't given.
            assertFalse(listener.encoder.baseValid)
            listener.failChanges = null
            listener.server(doc("a", 1, "changed"))
            listener.server(doc("b", 2, "changed"))
            assertEquals("$failure", "FF-FC", listener.trace)
        }
    }

    // If the SDK can build neither list, nothing says whether the app is shown the snapshot. It is shown it, in
    // full: the content is right either way, and a snapshot too many beats a change the app never hears of.
    @Test
    fun aSnapshotTheSdkCanSayNothingAboutIsShown() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.local(doc("c", 3, "written here", pending = true))
        val unreadable = Unreadable()
        listener.unjudged = true
        listener.server(doc("c", 3, "written here")) { view ->
            listener.querySnapshot(unreadable.inPlaceOfChanges(view))
        }
        assertEquals("the frame's list, then the list that says whether the app is shown it", 2, unreadable.reads)
        assertEquals("FCF", listener.trace)
        assertEquals(listOf(false, false, false), listener.held.map { it.pending })

        // The SDK's own assertion, which is an Error and no RuntimeException: a change to a document the previous
        // result never held can be given no old index, in either list.
        val asserted = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        asserted.server(doc("a", 1), doc("b", 2), doc("c", 3))
        asserted.local(doc("c", 3, "written here", pending = true))
        asserted.unjudged = true
        asserted.server(doc("c", 3, "written here")) { view ->
            val stranger = DocumentViewChange.create(DocumentViewChange.Type.MODIFIED, doc("x", 7))
            asserted.querySnapshot(withChanges(view, listOf(stranger))).also {
                assertThrows(AssertionError::class.java) { it.getDocumentChanges(MetadataChanges.EXCLUDE) }
            }
        }
        assertEquals("FCF", asserted.trace)
        assertEquals(listOf(true, true), listOf(asserted.asked.last(), asserted.probed.last()))
    }

    // The same when only the list that says whether the app is shown the snapshot can't be had, whatever the SDK
    // throws for it, running out of memory included: with the frame's list in hand the snapshot is a changes-only
    // frame the app is shown, and without one a full frame. Never an error, and never an exception out of the
    // callback, which would end the process.
    @Test
    fun whenTheSdkCannotSayWhetherTheAppIsShownASnapshotItIsShown() {
        val failures = listOf(IllegalStateException("no list"), AssertionError("no list"), OutOfMemoryError("no list"))
        for (failure in failures) {
            fun written(): Listener {
                val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
                listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
                listener.local(doc("c", 3, "written here", pending = true))
                assertEquals("FC", listener.trace)
                listener.failProbe = failure
                listener.unjudged = true
                return listener
            }
            // The acknowledgement, which the app would not have been shown.
            val listed = written()
            listed.server(doc("c", 3, "written here"))
            assertEquals("$failure", "FCC", listed.trace)
            assertEquals(listOf(Change(MODIFIED, 2, 2)), listed.lastChanges)
            assertEquals(listOf(true, true), listOf(listed.asked.last(), listed.probed.last()))

            // The same after a callback that left no base, so that no list is asked for but this one.
            val bare = written()
            assertTrue(bare.encoder.takeBase())
            bare.server(doc("c", 3, "written here"))
            assertEquals("$failure", "FCF", bare.trace)
            assertEquals(listOf(false, true), listOf(bare.asked.last(), bare.probed.last()))
            assertEquals(listOf(false, false, false), bare.held.map { it.pending })

            // And what follows is built on what was sent.
            for (listener in listOf(listed, bare)) {
                listener.failProbe = null
                listener.server(doc("a", 1, "changed"))
                assertEquals('C', listener.trace.last())
                assertEquals(listOf(0, 1, 2, 3), listener.sequences)
            }
        }
    }

    // A snapshot the app isn't shown, whose list a decoder would refuse: there is no full frame that says "not
    // shown", so nothing is sent and the base is given up.
    @Test
    fun aSnapshotTheAppIsNotShownWhoseListADecoderWouldRefuseSendsNothing() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.local(doc("c", 3, "written here", pending = true))
        val echo = doc("c", 3, "written here")
        listener.server(echo) { view ->
            val snapshot = listener.querySnapshot(view)
            replaceChanges(snapshot, listOf(change(echo, DocumentChange.Type.MODIFIED, 2, 2, fromCache = true)))
            snapshot
        }
        assertEquals("FC-", listener.trace)
        assertFalse(listener.encoder.baseValid)
        listener.server(doc("a", 1, "changed"))
        assertEquals("FC-F", listener.trace)
    }

    // Nor does such a list say whether the app is shown the snapshot: what it holds is believed in nothing, and the
    // question is settled as it is when there is no list, by the sizes and then by the SDK's own answer. (The
    // listener here holds the encoder to what the SDK raises to a listener registered the way the app asked.)
    @Test
    fun aListADecoderWouldRefuseDoesNotSayWhetherTheAppIsShownTheSnapshot() {
        // An empty list, for a result that gained a document as it went from cache to server. An empty list
        // otherwise means that nothing is sent and the base stands; this result has another size than the base, so
        // a document was added, and the app is shown it.
        val grown = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        grown.cache(doc("a", 1), doc("b", 2), doc("c", 3))
        grown.server(doc("d", 4)) { view ->
            val snapshot = grown.querySnapshot(view)
            replaceChanges(snapshot, emptyList())
            snapshot
        }
        assertEquals("FF", grown.trace)
        assertEquals(listOf(false, true), grown.asked)
        assertEquals(listOf(false, false), grown.probed)
        assertEquals(listOf("items/a", "items/b", "items/c", "items/d"), grown.paths)

        // A move to a place the result doesn't have, in the acknowledgement of a write. A move otherwise means
        // shown; the sizes say nothing here, and the SDK's answer is that the app isn't shown this one.
        val moved = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        moved.server(doc("a", 1), doc("b", 2), doc("c", 3))
        moved.local(doc("c", 3, "written here", pending = true))
        val echo = doc("c", 3, "written here")
        moved.server(echo) { view ->
            val snapshot = moved.querySnapshot(view)
            replaceChanges(snapshot, listOf(change(echo, DocumentChange.Type.MODIFIED, 2, 5)))
            snapshot
        }
        assertEquals("FC-", moved.trace)
        assertEquals(listOf(true, true), listOf(moved.asked.last(), moved.probed.last()))
        assertFalse(moved.encoder.baseValid)
        moved.server(doc("a", 1, "changed"))
        assertEquals("FC-F", moved.trace)

        // The write itself with such a list: the SDK's answer is that the app is shown it, so it is sent in full.
        val written = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        written.server(doc("a", 1), doc("b", 2), doc("c", 3))
        val write = doc("c", 3, "written here", pending = true)
        written.local(write) { view ->
            val snapshot = written.querySnapshot(view)
            replaceChanges(snapshot, listOf(change(write, DocumentChange.Type.MODIFIED, 3, 3, pending = true)))
            snapshot
        }
        assertEquals("FF", written.trace)
        assertEquals(listOf(true, true), listOf(written.asked.last(), written.probed.last()))
        assertEquals(listOf(false, false, true), written.held.map { it.pending })
    }

    // Every callback that sends nothing leaves .NET untouched: no sequence, no call, and the buffers' count toward
    // being shrunk neither moved on nor started again.
    @Test
    fun aCallbackThatSendsNothingTakesNoSequenceAndDoesNotCountTowardShrinking() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS, direct = true)
        listener.cache(doc("a", 1, "x".repeat(3_000_000)), doc("b", 2))
        val large = listener.sink.buffers.last()
        // Seven small full frames, each after a callback that left no base, with snapshots the app isn't shown
        // between them.
        listener.cache(doc("a", 1, "small"))
        var round = 0
        fun smallFullFrame() {
            assertTrue(listener.encoder.takeBase())
            listener.cache(doc("b", 2, "round ${round++}"))
            assertEquals(FULL, listener.kinds.last())
        }
        repeat(7) { smallFullFrame() }
        assertSame(large, listener.sink.buffers.last())
        repeat(3) {
            listener.server()
            listener.offline()
        }
        assertEquals("FC" + "F".repeat(7) + "------", listener.trace)
        assertSame("six callbacks that sent nothing shrank nothing", large, listener.sink.buffers.last())
        assertEquals(9, listener.encoder.sent)
        // The eighth small full frame is the one that shrinks the buffers, as if nothing had come in between.
        smallFullFrame()
        assertNotSame(large, listener.sink.buffers.last())
        assertEquals(64 * 1024, listener.sink.buffers.last().capacity())
        assertEquals(List(10) { it }, listener.sequences)
    }

    // A result that was large and has become small gives its buffers up, though nothing but its first small frame is a
    // full one: that one shows the result is small, and the changes-only frames after it are counted with it.
    @Test
    fun aResultThatHasBecomeSmallGivesItsBuffersUp() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES, direct = true)
        listener.server(*many(400, "x".repeat(8_000)))
        val large = listener.sink.buffers.last()
        assertTrue(large.capacity() > 2 * PeerlessListeners.Encoder.SHRINK_ABOVE)
        // While it stays large it keeps them, however many small frames there are.
        repeat(20) { listener.server(doc("d0", 0, "small $it")) }
        assertSame(large, listener.sink.buffers.last())

        listener.server(*Array(360) { gone("d${40 + it}") })
        assertEquals("F" + "C".repeat(20) + "F", listener.trace)
        repeat(6) { listener.server(doc("d0", 0, "after $it")) }
        assertSame("the small full frame and six after it", large, listener.sink.buffers.last())
        listener.server(doc("d0", 0, "the eighth"))
        assertEquals("F" + "C".repeat(20) + "F" + "C".repeat(7), listener.trace)
        // Cut to fit the largest of the eight, which is the full frame of the forty documents left.
        assertEquals(512 * 1024, listener.sink.buffers.last().capacity())
        assertEquals(512 * 1024, listener.encoder.writer.capacity())
        listener.server(doc("d0", 0, "from the new buffer"))
        assertEquals('C', listener.trace.last())
    }

    // A long run of everything at once, against the SDK itself: outside changes and removals, local writes of new
    // values and of the values already there, their acknowledgements, the connection going and coming back. The
    // listener checks every callback: a frame the app is shown exactly when the SDK raises the snapshot to a
    // listener registered the way the app asked, and after every frame the result .NET holds equal to the SDK's.
    // Once over a small result, a few documents at a time, and once over a larger one with batches long enough that
    // the SDK is asked first whether the app is shown the snapshot after them.
    @Test
    fun aLongRunOfWritesAcknowledgementsAndOutsideChangesNeverDiffersFromTheSdk() {
        class Run(val ids: Int, val start: Int, val most: Int, val steps: Int)
        for (run in listOf(Run(ids = 14, start = 6, most = 3, steps = 400), Run(ids = 150, start = 120, most = 90, steps = 200))) {
            for (frames in listOf(PeerlessListeners.FRAMES_CHANGES, PeerlessListeners.FRAMES_CHANGES_ALWAYS)) {
                for (metadata in listOf(false, true)) {
                    var spared = 0
                    var notSpared = 0
                    for (seed in 1L..4L) {
                        val random = Random(seed)
                        val listener = Listener(frames, metadata = metadata)
                        // What each document last held, and which have a write pending.
                        val ranks = mutableMapOf<String, Long>()
                        val texts = mutableMapOf<String, String>()
                        val pending = mutableSetOf<String>()
                        fun anyId() = "d${random.nextInt(run.ids)}"
                        fun several() =
                            1 + random.nextInt(if (run.most > 3 && random.nextInt(2) == 0) run.most else 3)
                        fun write(id: String, fresh: Boolean, local: Boolean): MutableDocument {
                            if (fresh || id !in ranks) {
                                ranks[id] = random.nextInt(8).toLong()
                                texts[id] = "t${random.nextInt(3)}"
                            }
                            if (local) pending.add(id) else pending.remove(id)
                            return doc(id, ranks.getValue(id), texts.getValue(id), pending = local)
                        }
                        listener.cache(*Array(run.start) { write("d$it", fresh = true, local = false) })
                        var steps = 0
                        repeat(run.steps) {
                            val documents = mutableListOf<MutableDocument>()
                            var current: Boolean? = true
                            when (random.nextInt(10)) {
                                // From outside: some documents change, and now and then one leaves.
                                0, 1, 2 -> repeat(1 + random.nextInt(3)) {
                                    val id = anyId()
                                    if (random.nextInt(5) == 0) {
                                        ranks.remove(id)
                                        pending.remove(id)
                                        documents.add(gone(id))
                                    } else {
                                        documents.add(write(id, fresh = true, local = false))
                                    }
                                }
                                // Written here: new values, or the values already there.
                                3, 4 -> {
                                    current = null
                                    repeat(several()) {
                                        documents.add(write(anyId(), random.nextBoolean(), local = true))
                                    }
                                }
                                // The server's echo of some or all of the pending writes.
                                5, 6, 7 -> {
                                    for (id in pending.toList()) {
                                        if (random.nextInt(3) != 0) documents.add(write(id, fresh = false, local = false))
                                    }
                                }
                                // The connection goes; the next word from the server brings the result back.
                                8 -> {
                                    if (listener.tryOffline()) steps++
                                    return@repeat
                                }
                                else -> Unit // the target is current again, with nothing new
                            }
                            // One key once: the last document given for it is the one the view gets.
                            val distinct = documents.associateBy { it.key }.values.toList()
                            if (listener.tryApply(distinct, current)) steps++
                        }
                        val label = "${run.ids} ids, frames $frames, metadata $metadata, seed $seed: ${listener.trace}"
                        assertTrue(label, steps > run.steps / 2)
                        assertEquals(label, metadata, 'c' !in listener.trace && '-' !in listener.trace)
                        assertTrue(label, 'C' in listener.trace)
                        assertEquals(label, List(listener.kinds.size) { it }, listener.sequences)
                        spared += listener.listsSpared
                        notSpared += listener.listsNotSpared
                    }
                    // The larger result must have had both: an acknowledgement whose list was never built, and a
                    // snapshot after a long write that the app was shown. The smaller one can have neither, and nor
                    // can an app that is shown every snapshot.
                    val label = "${run.ids} ids, frames $frames, metadata $metadata: spared $spared, not spared $notSpared"
                    val long = run.most > 3 && !metadata
                    assertEquals(label, long, spared > 0)
                    assertEquals(label, long, notSpared > 0)
                }
            }
        }
    }

    // ---- The back-off. ----

    // Once the SDK has built the list, nothing is gained by sending a full frame in place of the changes made from
    // it (measured for documents changed in place), however much of the result they carry: 750 of 1,000 and 1,000 of
    // 1,000 are changes frames. What a large list changes is what happens to the snapshots after it.
    @Test
    fun aLargeListIsStillSentAsChanges() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(*Array(1000) { doc("d$it", it.toLong()) })
        listener.server(*Array(750) { doc("d$it", it.toLong(), "first") })
        assertEquals(listOf(FULL, CHANGES), listener.kinds)
        assertEquals(750, listener.lastChanges.size)
        assertEquals(750, listener.lastCarried.size)
        assertEquals(1 to 1, listener.backOff)

        listener.server(doc("d0", 0, "quiet"))
        assertEquals(listOf(FULL, CHANGES, FULL), listener.kinds)
        assertEquals(0 to 1, listener.backOff)

        listener.server(*Array(1000) { doc("d$it", it.toLong(), "second") })
        assertEquals(listOf(FULL, CHANGES, FULL, CHANGES), listener.kinds)
        assertEquals(1000, listener.lastChanges.size)
        assertEquals(1000, listener.lastCarried.size)
        assertEquals(2 to 2, listener.backOff)
        assertEquals(listOf(false, true, false, true), listener.asked)
    }

    // What a listener whose result keeps changing wholesale sends: the list is asked for, then not for 1 snapshot,
    // asked for, then not for 2, and then not for 4, where it stays. Every snapshot here could have been a changes
    // frame, and the ones whose list was asked for are.
    @Test
    fun aStreamOfLargeSnapshotsAsksForTheListLessAndLess() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        val expected = mutableListOf(false) // the first snapshot has no base, so there is nothing to ask about
        val states = mutableListOf(0 to 0)
        for (quiet in listOf(1, 2, 4, 4, 4, 4, 4)) {
            expected.add(true)
            states.add(quiet to quiet)
            repeat(quiet) {
                expected.add(false)
                states.add(quiet - 1 - it to quiet)
            }
        }
        assertEquals(1 + 7 + 23, expected.size)
        for (index in 1 until expected.size) {
            listener.server(doc("a", 1, "v$index"), doc("b", 2, "v$index"), doc("c", 3, "v$index"), doc("d", 4, "v$index"))
            assertEquals("quiet and backoff after snapshot $index", states[index], listener.backOff)
        }
        assertEquals(expected, listener.asked)
        assertEquals(expected.map { if (it) CHANGES else FULL }, listener.kinds)
        assertEquals(List(expected.size) { it }, listener.sequences)
        // With nothing pending and the result from the server throughout, nothing else was ever asked of the SDK.
        assertEquals(List(expected.size) { false }, listener.probed)
    }

    // The same without relying on what the SDK keeps: a quiet snapshot whose change list can't be built is sent
    // like any other, and its changes are never read. Once the quiet snapshots are used up, the list is read again.
    @Test
    fun aQuietSnapshotIsSentWithoutItsChangeListBeingRead() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        listener.server(doc("a", 1, "x"), doc("b", 2, "x"), doc("c", 3, "x"))
        assertEquals(1 to 1, listener.backOff)

        val quiet = Unreadable()
        listener.server(doc("a", 1, "y")) { view -> listener.querySnapshot(quiet.inPlaceOfChanges(view)) }
        assertEquals("reads of a quiet snapshot's changes", 0, quiet.reads)
        assertEquals(listOf(FULL, CHANGES, FULL), listener.kinds)
        assertEquals(listOf("items/a", "items/b", "items/c", "items/d"), listener.paths)
        assertEquals(0 to 1, listener.backOff)

        val asked = Unreadable()
        listener.server(doc("a", 1, "z")) { view -> listener.querySnapshot(asked.inPlaceOfChanges(view)) }
        assertEquals("reads of the next snapshot's changes", 1, asked.reads)
        assertEquals(listOf(FULL, CHANGES, FULL, FULL), listener.kinds)
    }

    @Test
    fun aSmallListEndsTheBackOff() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        fun all(text: String) = listener.server(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text))
        all("1") // asked
        all("2")
        all("3") // asked
        all("4")
        all("5")
        all("6") // asked
        assertEquals(4 to 4, listener.backOff)
        // A quiet snapshot isn't looked at, so one that changed little is sent in full all the same and ends nothing.
        repeat(4) { listener.server(doc("a", 1, "quiet $it")) }
        assertEquals(0 to 4, listener.backOff)
        assertEquals(listOf(false, true, false, true, false, false, true, false, false, false, false), listener.asked)

        // Exactly half of the result changed in place: not large.
        listener.server(doc("a", 1, "small"), doc("b", 2, "small"))
        assertEquals(0 to 0, listener.backOff)
        assertEquals(CHANGES, listener.kinds.last())
        listener.server(doc("c", 3, "small"))
        assertEquals(CHANGES, listener.kinds.last())
        assertEquals(0 to 0, listener.backOff)

        // The next large list starts again from one, not from four.
        all("7")
        assertEquals(1 to 1, listener.backOff)
        assertEquals(CHANGES, listener.kinds.last())
        all("8")
        assertEquals(FULL, listener.kinds.last())
        all("9")
        assertEquals(2 to 2, listener.backOff)
        assertEquals(listOf(true, true, true, false, true), listener.asked.takeLast(5))
    }

    // A list with nothing in it is a list that isn't large. For an app that asked for metadata changes, the result
    // moving from cache to server without a document changing is a frame, and ends the back-off like any small
    // change the encoder asks about.
    @Test
    fun anEmptyChangeListEndsTheBackOff() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES, metadata = true)
        listener.cache(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        fun all(text: String) = listener.cache(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text))
        all("1") // asked
        all("2")
        all("3") // asked
        all("4")
        all("5")
        assertEquals(0 to 2, listener.backOff)
        assertTrue(listener.lastSnapshot.metadata.isFromCache)

        listener.server()
        assertFalse(listener.lastSnapshot.metadata.isFromCache)
        assertEquals(true, listener.asked.last())
        assertEquals(CHANGES, listener.kinds.last())
        assertEquals(emptyList<Change>(), listener.lastChanges)
        assertEquals(0 to 0, listener.backOff)

        // The next large list starts again from one, not from four.
        listener.server(doc("a", 1, "6"), doc("b", 2, "6"), doc("c", 3, "6"))
        assertEquals(CHANGES, listener.kinds.last())
        assertEquals(1 to 1, listener.backOff)
    }

    // For an app that didn't ask, the same snapshot is one it isn't shown. Whether nothing is sent for it or a frame
    // it isn't shown, the back-off is as it was: it neither ends one nor uses up a quiet snapshot.
    @Test
    fun aSnapshotTheAppIsNotShownLeavesTheBackOffAlone() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.cache(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        fun all(text: String) = listener.cache(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text))
        all("1") // asked
        all("2")
        all("3") // asked
        all("4")
        all("5")
        assertEquals(0 to 2, listener.backOff)

        // Asked about, with a list that isn't large, and still it ends nothing: nothing is sent.
        listener.server()
        assertEquals('-', listener.trace.last())
        assertEquals(true, listener.asked.last())
        assertEquals(0 to 2, listener.backOff)
        // Nor does a frame the app isn't shown: a local write of what is there, and its acknowledgement.
        listener.local(doc("a", 1, "5", pending = true))
        listener.server(doc("a", 1, "5"))
        assertEquals("cc", listener.trace.takeLast(2))
        assertEquals(listOf(true, true), listener.asked.takeLast(2))
        assertEquals(0 to 2, listener.backOff)
        // So the next large list doubles what the last one asked for.
        listener.server(doc("a", 1, "6"), doc("b", 2, "6"), doc("c", 3, "6"))
        assertEquals('C', listener.trace.last())
        assertEquals(4 to 4, listener.backOff)

        // While backing off, a snapshot the app may not be shown is asked about only to settle that, with the list
        // that costs nothing for what it leaves out. Not shown, it uses up no quiet snapshot. The result going back
        // to the cache replaced no document, so the base stands...
        listener.offline()
        assertEquals('-', listener.trace.last())
        assertEquals(false, listener.asked.last())
        assertEquals(true, listener.probed.last())
        assertEquals(4 to 4, listener.backOff)
        assertTrue(listener.encoder.baseValid)
        // ...and the next snapshot is the first of the four quiet ones.
        all("7")
        assertEquals('F', listener.trace.last())
        assertEquals(3 to 4, listener.backOff)
    }

    // While backing off, a local write is a snapshot like any other the app is shown: sent in full without the
    // frame's list being asked for, and one quiet snapshot fewer. Its acknowledgement is not shown and replaced a
    // document, so nothing is sent for it and the base is given up; the back-off is as it was. The full frame that
    // follows for want of a base is the back-off's doing, and is one of the quiet snapshots.
    @Test
    fun whileBackingOffALocalWriteIsSentInFullAndItsAcknowledgementNotAtAll() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        fun all(text: String) = listener.server(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text))
        all("1") // asked
        all("2")
        all("3") // asked
        assertEquals(2 to 2, listener.backOff)

        listener.local(doc("c", 3, "written here", pending = true))
        assertEquals('F', listener.trace.last())
        assertEquals(false, listener.asked.last())
        assertEquals(true, listener.probed.last())
        assertEquals(1 to 2, listener.backOff)

        listener.server(doc("c", 3, "written here"))
        assertEquals('-', listener.trace.last())
        assertEquals(false, listener.asked.last())
        assertEquals(true, listener.probed.last())
        assertEquals(1 to 2, listener.backOff)
        assertFalse(listener.encoder.baseValid)

        // No base, because the acknowledgement's list wasn't asked for: in full, and the second of the two quiet
        // snapshots. (A base lost any other way costs a full frame that isn't one of them: see
        // snapshotsThatCouldNotBeChangesFramesLeaveTheBackOffAlone.)
        all("4")
        assertEquals('F', listener.trace.last())
        assertEquals(false, listener.asked.last())
        assertEquals(0 to 2, listener.backOff)
        all("5")
        assertEquals('C', listener.trace.last())
        assertEquals(4 to 4, listener.backOff)
        all("6")
        assertEquals(3 to 4, listener.backOff)
        // That held for the one full frame. A base lost later for another reason costs one that isn't quiet.
        assertTrue(listener.encoder.takeBase())
        all("7")
        assertEquals(3 to 4, listener.backOff)
        // And so does an acknowledgement that found no base to lose: the back-off took nothing from it.
        listener.local(doc("c", 3, "written again", pending = true))
        assertEquals(2 to 4, listener.backOff)
        assertTrue(listener.encoder.takeBase())
        listener.server(doc("c", 3, "written again"))
        all("8")
        assertEquals(2 to 4, listener.backOff)
        assertEquals("FCFCF-FCFFF-F", listener.trace)
    }

    // An app that is the only writer sends the listener nothing but its writes and their acknowledgements. Each
    // acknowledgement that arrives while backing off costs the base, so each write after one is a full frame; those
    // have to use the quiet snapshots up, or the listener would send every write in full for as long as it lives.
    @Test
    fun aBackOffRunsOutOverTheAppsOwnWritesAndTheirAcknowledgements() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        fun all(text: String) = listener.server(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text))
        all("1") // asked
        all("2")
        all("3") // asked
        assertEquals(2 to 2, listener.backOff)
        var round = 0
        fun write() = listener.local(doc("c", 3, "written ${++round}", pending = true))
        fun acknowledge() = listener.server(doc("c", 3, "written $round"))

        write()
        assertEquals(1 to 2, listener.backOff)
        acknowledge()
        assertEquals(1 to 2, listener.backOff)
        assertFalse(listener.encoder.baseValid)
        write()
        assertEquals(0 to 2, listener.backOff)
        // No longer backing off: the acknowledgement is asked about, and is a frame the app isn't shown.
        acknowledge()
        assertEquals(0 to 2, listener.backOff)
        // And the next write is asked about, isn't large, and ends the back-off.
        write()
        assertEquals(0 to 0, listener.backOff)
        acknowledge()
        write()
        acknowledge()
        assertEquals("FCFC" + "F-" + "Fc" + "Cc" + "Cc", listener.trace)
        assertEquals(listOf(false, false, false, true, true, true, true, true), listener.asked.takeLast(8))
        assertEquals(List(listener.kinds.size) { it }, listener.sequences)

        // A result of one document, where the write itself is the large list. Its acknowledgement costs the base,
        // and the result then grows a write at a time: one full frame, and changes-only frames from there on.
        val one = Listener(PeerlessListeners.FRAMES_CHANGES)
        one.server(doc("a", 1))
        one.local(doc("a", 1, "written here", pending = true))
        assertEquals(1 to 1, one.backOff)
        one.server(doc("a", 1, "written here"))
        assertEquals(1 to 1, one.backOff)
        for (id in listOf("b", "c", "d", "e")) {
            one.local(doc(id, 2, pending = true))
            one.server(doc(id, 2))
        }
        assertEquals("FC-" + "Fc" + "Cc" + "Cc" + "Cc", one.trace)
        assertEquals(0 to 0, one.backOff)

        // Only a frame uses a quiet snapshot up: acknowledgements one after another, and snapshots the app isn't
        // shown for other reasons, leave the back-off where it was until the full frame is sent.
        val several = Listener(PeerlessListeners.FRAMES_CHANGES)
        several.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        several.local(
            doc("a", 1, "written", pending = true), doc("b", 2, "written", pending = true),
            doc("c", 3, "written", pending = true),
        )
        assertEquals(1 to 1, several.backOff)
        several.server(doc("a", 1, "written"))
        several.server(doc("b", 2, "written"))
        several.offline()
        several.server(doc("c", 3, "written"))
        assertEquals("FC----", several.trace)
        assertEquals(1 to 1, several.backOff)
        several.server(doc("d", 4, "changed"))
        assertEquals(0 to 1, several.backOff)
        several.server(doc("d", 4, "again"))
        assertEquals("FC----FC", several.trace)
        assertEquals(0 to 0, several.backOff)
    }

    // A timed listener, which is what the benchmark registers, hands its frames to the sink's other method. The
    // back-off is the same there: started, used up, doubled and ended.
    @Test
    fun aTimedListenerBacksOffTheSame() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES, timed = true)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        fun all(text: String) = listener.server(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text))
        val states = mutableListOf(listener.backOff)
        repeat(6) {
            all("${it + 1}")
            states.add(listener.backOff)
        }
        listener.server(doc("a", 1, "quiet")) // the last of the four quiet snapshots is still to come
        states.add(listener.backOff)
        assertEquals(listOf(0 to 0, 1 to 1, 0 to 1, 2 to 2, 1 to 2, 0 to 2, 4 to 4, 3 to 4), states)
        assertEquals(listOf(FULL, CHANGES, FULL, CHANGES, FULL, FULL, CHANGES, FULL), listener.kinds)
        assertEquals(listOf(false, true, false, true, false, false, true, false), listener.asked)
        repeat(3) { all("more $it") }
        assertEquals(0 to 4, listener.backOff)
        listener.server(doc("a", 1, "small"))
        assertEquals(CHANGES, listener.kinds.last())
        assertEquals(0 to 0, listener.backOff)
        assertEquals(List(12) { it }, listener.sequences)
    }

    // .NET's callback for a frame can bring the listener's next snapshot through the encoder before the sink
    // returns. What the frame being handed over decided has to stand by then, or that snapshot would be asked about
    // when it should be sent in full, or sent in full once more than the back-off asked for.
    @Test
    fun theBackOffStandsBeforeTheFrameIsHandedToTheSink() {
        for (timed in listOf(false, true)) {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES, timed = timed)
            listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
            fun all(text: String) = listener.server(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text))
            var inside: Pair<Int, Int>? = null
            var sentInside = -1

            // Asked, and large: the snapshot that arrives inside the sink is the quiet one.
            listener.sink.duringNextFrame = {
                inside = listener.backOff
                sentInside = listener.encoder.sent
            }
            all("1")
            assertEquals(CHANGES, listener.kinds.last())
            assertEquals("timed $timed: while a large list's frame is handed over", 1 to 1, inside)
            assertEquals(2, sentInside)

            // The quiet one: used up before its frame is handed over, so the snapshot inside it is asked about.
            listener.sink.duringNextFrame = { inside = listener.backOff }
            all("2")
            assertEquals(FULL, listener.kinds.last())
            assertEquals("timed $timed: while a quiet snapshot's frame is handed over", 0 to 1, inside)

            // And a small list that ends the back-off has ended it by then.
            all("3")
            all("4")
            all("5")
            assertEquals(0 to 2, listener.backOff)
            listener.sink.duringNextFrame = { inside = listener.backOff }
            listener.server(doc("a", 1, "small"))
            assertEquals(CHANGES, listener.kinds.last())
            assertEquals("timed $timed: while a small list's frame is handed over", 0 to 0, inside)
        }
    }

    // The same goes for what the encoder keeps of the snapshot it was last given, by which the next is judged, and
    // for the base. Here the snapshot that arrives inside the sink is one the app isn't shown.
    @Test
    fun aSnapshotThatArrivesInsideTheSinkIsJudgedAgainstTheOneBeingHandedOver() {
        // Sequence, flags and base count of a changes-only frame.
        fun head(frame: Frame) = Reader(frame.section(3)).let { listOf(it.int(), it.byte(), it.varint()) }
        for (timed in listOf(false, true)) {
            for (direct in listOf(false, true)) {
                val label = "timed $timed, direct $direct"
                // A local write, whose acknowledgement arrives while .NET is handed the write's frame. It is
                // judged against the write (pending writes before, none now), so it is a frame the app isn't
                // shown, built on the write's frame.
                val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS, direct = direct, timed = timed)
                listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
                val write = listener.unsent(doc("c", 3, "written here", pending = true), current = null)
                val echo = listener.unsent(doc("c", 3, "written here"), current = true)
                var sentInside = -1
                listener.sink.duringNextFrame = {
                    sentInside = listener.encoder.sent
                    listener.encoder.onQueryEvent(echo, null)
                }
                listener.encoder.onQueryEvent(write, null)
                assertEquals(label, 2, sentInside)
                val frames = listener.sink.frames.map { Frame(it) }
                assertEquals(label, listOf(FULL, CHANGES, CHANGES), frames.map { it.kind })
                assertEquals(label, listOf(1, 0, 3), head(frames[1]))
                assertArrayEquals(label, byteArrayOf(0x02), frames[1].section(1))
                assertEquals(label, listOf(2, 1, 3), head(frames[2]))
                assertArrayEquals(label, byteArrayOf(0x00), frames[2].section(1))
                assertTrue(label, listener.encoder.baseValid)
                assertEquals(label, 3, listener.encoder.sent)
                assertEquals(label, 3, listener.encoder.baseCount)

                // The listener's first snapshot, from the cache, and the server's answer with nothing new while
                // .NET is handed that frame: it is no first snapshot and isFromCache changed, so the app isn't
                // shown it. Nothing is sent, and the base it gives back is the frame being handed over.
                val synced = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS, direct = direct, timed = timed)
                val first = synced.unsent(doc("a", 1), doc("b", 2), current = false)
                assertTrue(first.metadata.isFromCache)
                val answer = synced.unsent(current = true)
                assertFalse(answer.metadata.isFromCache)
                var callsInside = -1
                var baseInside = false
                synced.sink.duringNextFrame = {
                    callsInside = synced.sink.calls
                    synced.encoder.onQueryEvent(answer, null)
                    baseInside = synced.encoder.baseValid
                }
                synced.encoder.onQueryEvent(first, null)
                assertEquals(label, 1, synced.sink.frames.size)
                assertEquals(label, callsInside, synced.sink.calls)
                assertTrue(label, baseInside)
                assertTrue(label, synced.encoder.baseValid)
                assertEquals(label, 1, synced.encoder.sent)
                assertEquals(label, 2, synced.encoder.baseCount)
                // The next frame is built on it, and brings the isFromCache that wasn't sent.
                synced.encoder.onQueryEvent(synced.unsent(doc("a", 1, "changed"), current = true), null)
                val next = Frame(synced.sink.frames.last())
                assertEquals(label, CHANGES, next.kind)
                assertEquals(label, listOf(1, 0, 2), head(next))
                assertArrayEquals(label, byteArrayOf(0x00), next.section(1))
            }
        }
    }

    // Three of four changed in place is large (one more than half), and so is a list with more entries than the
    // result it leaves has documents.
    @Test
    fun largeIsMoreThanHalfChangedInPlaceOrAListLongerThanWhatItLeaves() {
        val half = Listener(PeerlessListeners.FRAMES_CHANGES)
        half.server(*Array(8) { doc("d$it", it.toLong()) })
        half.server(*Array(4) { doc("d$it", it.toLong(), "changed") })
        assertEquals(0 to 0, half.backOff)
        half.server(*Array(5) { doc("d$it", it.toLong(), "again") })
        assertEquals(1 to 1, half.backOff)
        assertEquals(listOf(FULL, CHANGES, CHANGES), half.kinds)

        // Removals carry no documents, but the SDK still built the list. Half of the result leaving is a list as
        // long as what it leaves: not large. (More than half leaving isn't asked about at all: see the sizes below.)
        val removed = Listener(PeerlessListeners.FRAMES_CHANGES)
        removed.server(*Array(8) { doc("d$it", it.toLong()) })
        removed.server(*Array(4) { gone("d$it") })
        assertEquals(listOf(FULL, CHANGES), removed.kinds)
        assertEquals(List(4) { REMOVED }, removed.lastChanges.map { it.type })
        assertEquals(emptyList<String>(), removed.lastCarried)
        assertEquals("four removals from a result that keeps four", 0 to 0, removed.backOff)
        // Two leave and one of the two that stay changes: three entries and one carried, for a result of two.
        removed.server(gone("d4"), gone("d5"), doc("d6", 6, "changed"))
        assertEquals(listOf(FULL, CHANGES, CHANGES), removed.kinds)
        assertEquals(listOf(REMOVED, REMOVED, MODIFIED), removed.lastChanges.map { it.type })
        assertEquals(listOf("items/d6", "items/d7"), removed.paths)
        assertEquals("two removals and a change in a result that keeps two", 1 to 1, removed.backOff)

        // A full limit query lists two changes (one out, one in) for every document it carries.
        val limited = Listener(PeerlessListeners.FRAMES_CHANGES, limit = 4)
        limited.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        limited.server(doc("z", 0))
        assertEquals(listOf(REMOVED, ADDED), limited.lastChanges.map { it.type })
        assertEquals("two entries carrying one of four", 0 to 0, limited.backOff)
        limited.server(doc("x", -2), doc("y", -1))
        assertEquals(listOf(FULL, CHANGES, CHANGES), limited.kinds)
        assertEquals(listOf(REMOVED, REMOVED, ADDED, ADDED), limited.lastChanges.map { it.type })
        assertEquals(listOf("items/x", "items/y"), limited.lastCarried)
        assertEquals(listOf("items/x", "items/y", "items/z", "items/a"), limited.paths)
        assertEquals("four entries carrying two of four", 1 to 1, limited.backOff)
    }

    // ---- Sizes that say "in full" before the SDK is asked anything. ----

    // An emptied result, one less than half or more than twice the size of the one before, and one whose size
    // differs by more changes than a decoder accepts: each is sent in full without the SDK being asked for a list
    // that would cost more than the frame, or that could never be sent. One document less extreme is asked about.
    @Test
    fun aResultMuchSmallerOrMuchLargerThanTheLastIsSentInFullWithoutAsking() {
        fun kindOf(before: Int, after: Int): Pair<Int, Boolean> {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
            listener.server(*Array(before) { doc("d$it", it.toLong()) })
            if (after < before) listener.server(*Array(before - after) { gone("d$it") })
            else listener.server(*Array(after - before) { doc("e$it", (before + it).toLong()) })
            assertEquals(after, listener.paths.size)
            assertEquals(false, listener.probed.last())
            return listener.kinds.last() to listener.asked.last()
        }
        val inFull = FULL to false
        val asChanges = CHANGES to true
        assertEquals("emptied", inFull, kindOf(1, 0))
        assertEquals("emptied", inFull, kindOf(5, 0))
        assertEquals("less than half", inFull, kindOf(5, 2))
        assertEquals("exactly half", asChanges, kindOf(4, 2))
        assertEquals("less than half", inFull, kindOf(101, 50))
        assertEquals("exactly half", asChanges, kindOf(100, 50))
        assertEquals("more than twice", inFull, kindOf(2, 5))
        assertEquals("exactly twice", asChanges, kindOf(2, 4))
        assertEquals("more than twice", inFull, kindOf(50, 101))
        assertEquals("exactly twice", asChanges, kindOf(50, 100))
        val most = FrameWriter.MAX_STRUCTURAL_CHANGES
        assertEquals("more additions than a decoder accepts", inFull, kindOf(2000, 2000 + most + 1))
        assertEquals("as many additions as a decoder accepts", asChanges, kindOf(2000, 2000 + most))
        assertEquals("more removals than a decoder accepts", inFull, kindOf(3000, 3000 - most - 1))
        assertEquals("as many removals as a decoder accepts", asChanges, kindOf(3000, 3000 - most))
    }

    // Such a snapshot wasn't looked at, so it says nothing about how much the result is changing: it neither uses up
    // a quiet snapshot nor starts, lengthens or ends a back-off.
    @Test
    fun aSnapshotSentInFullForItsSizeLeavesTheBackOffAlone() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(*Array(80) { doc("d$it", it.toLong()) })
        listener.server(*Array(80) { doc("d$it", it.toLong(), "all") })
        assertEquals(1 to 1, listener.backOff)

        // Less than half: 39 of 80 stay.
        listener.server(*Array(41) { gone("d$it") })
        assertEquals(1 to 1, listener.backOff)
        // More than twice: 79 from 39.
        listener.server(*Array(40) { doc("e$it", (100 + it).toLong()) })
        assertEquals(1 to 1, listener.backOff)
        assertEquals(listOf(false, true, false, false), listener.asked)
        assertEquals("FCFF", listener.trace)

        // The quiet snapshot is still to come, and only then is the list asked for again.
        listener.server(doc("e0", 100, "changed"))
        assertEquals(0 to 1, listener.backOff)
        listener.server(doc("e1", 101, "changed"))
        assertEquals(0 to 0, listener.backOff)
        assertEquals("FCFFFC", listener.trace)

        // Emptied, with the back-off at rest: nothing starts.
        listener.server(*Array(39) { gone("d${41 + it}") }, *Array(40) { gone("e$it") })
        assertEquals(emptyList<String>(), listener.paths)
        assertEquals(0 to 0, listener.backOff)
        assertEquals("FCFFFCF", listener.trace)

        // Further apart than a decoder accepts changes, in a result that is neither halved nor doubled.
        val apart = Listener(PeerlessListeners.FRAMES_CHANGES)
        apart.server(*Array(2100) { doc("d$it", it.toLong()) })
        apart.server(*Array(2100) { doc("d$it", it.toLong(), "all") })
        assertEquals(1 to 1, apart.backOff)
        apart.server(*Array(FrameWriter.MAX_STRUCTURAL_CHANGES + 1) { doc("e$it", (5000 + it).toLong()) })
        assertEquals("FCF", apart.trace)
        assertEquals(false, apart.asked.last())
        assertEquals(1 to 1, apart.backOff)
    }

    // Over a handful of documents nearly every change is a large one, and the full frames that follow cost next to
    // nothing. When such a result then more than doubles, the back-off it earned is forgotten, so the larger result
    // doesn't pay for full frames. From 33 documents on it is kept.
    @Test
    fun aBackOffEarnedOverASmallResultIsForgottenWhenTheResultMoreThanDoubles() {
        assertEquals(32, PeerlessListeners.Encoder.SMALL_BASE)
        fun grown(before: Int, added: Int): Listener {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
            listener.server(*Array(before) { doc("d$it", it.toLong()) })
            listener.server(*Array(before) { doc("d$it", it.toLong(), "all") })
            assertEquals(1 to 1, listener.backOff)
            listener.server(*Array(added) { doc("e$it", (1000 + it).toLong()) })
            assertEquals(false, listener.asked.last())
            assertEquals(FULL, listener.kinds.last())
            return listener
        }

        val small = grown(32, 33)
        assertEquals(0 to 0, small.backOff)
        small.server(doc("d0", 0, "one"))
        assertEquals("FCFC", small.trace)

        val larger = grown(33, 34)
        assertEquals(1 to 1, larger.backOff)
        larger.server(doc("d0", 0, "one"))
        assertEquals("FCFF", larger.trace)
        assertEquals(0 to 1, larger.backOff)

        // Not more than doubled: an ordinary quiet snapshot, which uses one up and forgets nothing.
        val doubled = grown(32, 32)
        assertEquals(0 to 1, doubled.backOff)

        // A result of one document, as a query for one thing gives, which is where a back-off climbs highest.
        val one = Listener(PeerlessListeners.FRAMES_CHANGES)
        one.server(doc("a", 1))
        repeat(6) { one.server(doc("a", 1, "v$it")) }
        assertEquals("FCFCFFC", one.trace)
        assertEquals(4 to 4, one.backOff)
        one.server(doc("b", 2), doc("c", 3))
        assertEquals(0 to 0, one.backOff)
        one.server(doc("c", 3, "changed"))
        assertEquals("FCFCFFCFC", one.trace)

        // An emptied result leaves the back-off alone; filled again, it has more than doubled from nothing.
        val refilled = Listener(PeerlessListeners.FRAMES_CHANGES)
        refilled.server(doc("a", 1), doc("b", 2))
        refilled.server(doc("a", 1, "all"), doc("b", 2, "all"))
        assertEquals(1 to 1, refilled.backOff)
        refilled.server(gone("a"), gone("b"))
        assertEquals(1 to 1, refilled.backOff)
        refilled.server(doc("c", 3), doc("d", 4), doc("e", 5))
        assertEquals(0 to 0, refilled.backOff)
        refilled.server(doc("c", 3, "changed"))
        assertEquals("FCFFC", refilled.trace)
        assertEquals(listOf(false, true, false, false, true), refilled.asked)
    }

    // ---- The limit on changes that shift the decoder's list. ----

    // A document replaced where it is costs a decoder one array slot, so any number of them is one changes-only
    // frame. Removals, additions and moves each shift the list, and a decoder accepts 1,024 of those.
    @Test
    fun anyNumberOfDocumentsChangedInPlaceButOnlySoManyThatMove() {
        val most = FrameWriter.MAX_STRUCTURAL_CHANGES
        assertEquals(1024, most)
        val count = 2 * most + 100
        val inPlace = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        inPlace.server(*Array(count) { doc("d$it", it.toLong()) })
        inPlace.server(*Array(most + 1) { doc("d$it", it.toLong(), "changed") })
        assertEquals(listOf(FULL, CHANGES), inPlace.kinds)
        assertEquals(most + 1, inPlace.lastChanges.size)
        assertTrue(inPlace.lastChanges.all { it.type == MODIFIED && it.oldIndex == it.newIndex })
        inPlace.server(*Array(count) { doc("d$it", it.toLong(), "all") })
        assertEquals(listOf(FULL, CHANGES, CHANGES), inPlace.kinds)
        assertEquals(count, inPlace.lastChanges.size)

        // Each of these goes to the end of the result, so each is taken out of the list and put back.
        val moved = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        moved.server(*Array(count) { doc("d$it", it.toLong()) })
        moved.server(*Array(most) { doc("d$it", (count + it).toLong()) })
        assertEquals(listOf(FULL, CHANGES), moved.kinds)
        assertEquals(most, moved.lastChanges.count { it.oldIndex != it.newIndex })
        moved.server(*Array(most + 1) { doc("d${most + it}", (2 * count + it).toLong()) })
        assertEquals(listOf(FULL, CHANGES, FULL), moved.kinds)
        assertEquals(true, moved.asked.last())
        // As many as a decoder accepts that move, and as many again that don't.
        moved.server(
            *Array(most) { doc("d$it", (3 * count + it).toLong()) },
            *Array(most) { doc("d${most + it}", (2 * count + it).toLong(), "changed") },
        )
        assertEquals(listOf(FULL, CHANGES, FULL, CHANGES), moved.kinds)
        assertEquals(2 * most, moved.lastChanges.size)
    }

    // A list with more such changes than a decoder accepts is paid for and then sent in full. Over a result many
    // times its length that is no reason to stop asking: a full frame there costs far more than the list. It is
    // large as well when those changes are more than a quarter of the result.
    @Test
    fun aListWithTooManyStructuralChangesIsLargeWhenTheyAreMoreThanAQuarterOfTheResult() {
        val tooMany = FrameWriter.MAX_STRUCTURAL_CHANGES + 1
        val count = 4 * tooMany
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(*Array(count) { doc("d$it", it.toLong()) })
        var round = 0
        fun move(from: Int) {
            round++
            listener.server(*Array(tooMany) { doc("d${from + it}", (round * 10L * count + it)) })
        }
        // Exactly a quarter of the result: too many to send, not large.
        move(0)
        assertEquals(listOf(FULL, FULL), listener.kinds)
        assertEquals(0 to 0, listener.backOff)
        listener.server(doc("d0", -1, "one"))
        assertEquals(listOf(FULL, FULL, CHANGES), listener.kinds)
        assertEquals(listOf(false, true, true), listener.asked)
        // One document fewer, and the same list is more than a quarter: too many to send and large.
        listener.server(gone("d0"))
        assertEquals(0 to 0, listener.backOff)
        move(tooMany)
        assertEquals(listOf(FULL, FULL, CHANGES, CHANGES, FULL), listener.kinds)
        assertEquals(1 to 1, listener.backOff)
        listener.server(doc("d1", -1, "two"))
        assertEquals(listOf(FULL, FULL, CHANGES, CHANGES, FULL, FULL), listener.kinds)
        assertEquals(listOf(false, true, true, true, true, false), listener.asked)
    }

    // Snapshots that could not have been changes-only frames anyway (no usable base, an empty base) are sent in full
    // as ever. They neither use up a quiet snapshot nor change how long the next back-off is.
    @Test
    fun snapshotsThatCouldNotBeChangesFramesLeaveTheBackOffAlone() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(*Array(40) { doc("d$it", it.toLong()) })
        fun all(text: String) = listener.server(*Array(40) { doc("d$it", it.toLong(), text) })
        all("1") // asked
        all("2")
        all("3") // asked
        assertEquals(2 to 2, listener.backOff)

        // A base that can't be used: the callback before this one sent nothing.
        assertTrue(listener.encoder.takeBase())
        all("4")
        assertEquals(2 to 2, listener.backOff)
        assertEquals(FULL, listener.kinds.last())
        assertEquals(false, listener.asked.last())

        // The two quiet snapshots are still to come, and only then is the list asked for again.
        all("5")
        assertEquals(1 to 2, listener.backOff)
        all("6")
        assertEquals(0 to 2, listener.backOff)
        assertEquals(listOf(false, false), listener.asked.takeLast(2))

        // With no quiet snapshots left, the same still leaves the back-off's length as it was...
        assertTrue(listener.encoder.takeBase())
        all("7")
        assertEquals(0 to 2, listener.backOff)
        assertEquals(false, listener.asked.last())
        // ...so the next large list doubles it.
        all("8")
        assertEquals(4 to 4, listener.backOff)
        assertEquals(true, listener.asked.last())
        assertEquals(CHANGES, listener.kinds.last())

        // An emptied result, and the result that follows it against the empty base. (Forty documents weren't a
        // small result, but an empty one is, so what follows it starts afresh: see the test above.)
        listener.server(*Array(40) { gone("d$it") })
        assertEquals(4 to 4, listener.backOff)
        assertEquals(listOf(FULL, false), listOf(listener.kinds.last(), listener.asked.last()))
    }

    // An SDK error, a snapshot the writer refuses and a buffer that can't be allocated send no frame, and what sends
    // no frame leaves the back-off as it was, whether or not the snapshot was a quiet one.
    @Test
    fun aCallbackThatSendsNoFrameLeavesTheBackOffAlone() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES, direct = true)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        fun all(text: String) = listener.server(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text))
        all("1") // asked
        all("2")
        all("3") // asked
        assertEquals(2 to 2, listener.backOff)
        listener.sink.expectErrors = true

        val denied = FirebaseFirestoreException("denied", FirebaseFirestoreException.Code.PERMISSION_DENIED)
        listener.encoder.onQueryEvent(null, denied)
        assertEquals(2 to 2, listener.backOff)
        all("4") // no base
        assertEquals(2 to 2, listener.backOff)

        // A quiet snapshot that the writer refuses.
        listener.server(tooDeep("c", 3))
        assertEquals(PeerlessListeners.ERROR_ENCODING_FAILED, listener.sink.errors.last())
        assertEquals(2 to 2, listener.backOff)
        all("5") // no base
        assertEquals(2 to 2, listener.backOff)

        // A quiet snapshot that encodes, into a frame too big for the buffer .NET has, when no other can be had.
        listener.failDirect = true
        all("6".repeat(40_000))
        listener.failDirect = false
        assertEquals(3, listener.sink.errors.size)
        assertEquals(2 to 2, listener.backOff)
        all("7") // no base
        assertEquals(2 to 2, listener.backOff)
        assertEquals(7, listener.sink.frames.size)

        all("8")
        all("9")
        assertEquals(0 to 2, listener.backOff)
        assertEquals(List(2) { false }, listener.asked.takeLast(2))

        // Asked, large, and refused by the writer as a changes frame: still nothing sent, so nothing changed.
        listener.server(tooDeep("a", 1), doc("b", 2, "10"), doc("c", 3, "10"), doc("d", 4, "10"))
        assertEquals(true, listener.asked.last())
        assertEquals(4, listener.sink.errors.size)
        assertEquals(0 to 2, listener.backOff)
        all("11") // no base
        assertEquals(0 to 2, listener.backOff)
        all("12")
        assertEquals(true, listener.asked.last())
        assertEquals(4 to 4, listener.backOff)
    }

    // The SDK failing to build the list says nothing about how much changed: the snapshot is sent in full, and the
    // back-off is neither started, lengthened nor ended by it.
    @Test
    fun aChangeListTheSdkFailsToBuildLeavesTheBackOffAlone() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        fun all(text: String) = listener.server(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text))
        fun unreadable(text: String): Unreadable {
            val changes = Unreadable()
            listener.server(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text)) { view ->
                listener.querySnapshot(changes.inPlaceOfChanges(view))
            }
            assertEquals(FULL, listener.kinds.last())
            return changes
        }
        // Before any back-off.
        assertEquals(1, unreadable("0").reads)
        assertEquals(0 to 0, listener.backOff)

        all("1") // asked
        all("2")
        all("3") // asked
        all("4")
        all("5")
        assertEquals(0 to 2, listener.backOff)
        assertEquals(1, unreadable("6").reads)
        assertEquals(0 to 2, listener.backOff)
        assertEquals(1, unreadable("7").reads)
        assertEquals(0 to 2, listener.backOff)
        // The next list that can be read is large, and doubles what the last one asked for.
        all("8")
        assertEquals(CHANGES, listener.kinds.last())
        assertEquals(4 to 4, listener.backOff)
    }

    // The list is counted to its end even when it contradicts its snapshot, so one bad entry doesn't make a short
    // list of removals look like most of the result. Read from SDK 27.3.0 such a list can't happen.
    @Test
    fun aChangeListThatContradictsItsSnapshotIsStillMeasuredWhole() {
        fun backOffWith(removals: Int): Pair<Int, Int> {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
            listener.server(*Array(8) { doc("d$it", it.toLong()) })
            listener.server(doc("d0", 0, "changed")) { view ->
                val snapshot = listener.querySnapshot(view)
                val nowhere = change(doc("x", 0), DocumentChange.Type.MODIFIED, -1, -1)
                val removed = List(removals) { change(doc("d7", 7), DocumentChange.Type.REMOVED, 7 - it, -1) }
                replaceChanges(snapshot, listOf(nowhere) + removed)
                snapshot
            }
            assertEquals(listOf(FULL, FULL), listener.kinds)
            return listener.backOff
        }
        // Six entries, five of them removals, over a result of eight: 6 + 1 is not more than 8.
        assertEquals(0 to 0, backOffWith(removals = 5))
        // Eight entries carrying one: 8 + 1 is.
        assertEquals(1 to 1, backOffWith(removals = 7))
    }

    // ChangesAlways asks on every snapshot that could be a changes frame, however long the result has been changing
    // wholesale, and keeps no count.
    @Test
    fun changesAlwaysNeverGoesQuiet() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        repeat(40) {
            listener.server(doc("a", 1, "v$it"), doc("b", 2, "v$it"), doc("c", 3, "v$it"), doc("d", 4, "v$it"))
            assertEquals(0 to 0, listener.backOff)
        }
        assertEquals(listOf(FULL) + List(40) { CHANGES }, listener.kinds)
        assertEquals(listOf(false) + List(40) { true }, listener.asked)
    }

    // One listener over 1,000 documents, as the benchmark's bulk phase drives it: 20 snapshots that change 250 in
    // place, then 20 that change 750, then 20 that change them all. The back-off carries over from case to case.
    @Test
    fun aQuarterThenThreeQuartersThenAllOfAThousand() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(*Array(1000) { doc("d$it", it.toLong()) })
        var round = 0
        fun run(changed: Int): String {
            val from = listener.kinds.size
            repeat(20) {
                round++
                listener.server(*Array(changed) { doc("d$it", it.toLong(), "round $round") })
            }
            assertEquals(
                "a changes frame for exactly the snapshots whose list was asked for",
                listener.asked.drop(from).map { if (it) CHANGES else FULL }, listener.kinds.drop(from),
            )
            return listener.kinds.drop(from).joinToString("") { if (it == CHANGES) "C" else "F" }
        }
        assertEquals("CCCCCCCCCCCCCCCCCCCC", run(250))
        assertEquals(0 to 0, listener.backOff)
        assertEquals("CFCFFCFFFFCFFFFCFFFF", run(750))
        assertEquals(0 to 4, listener.backOff)
        assertEquals("CFFFFCFFFFCFFFFCFFFF", run(1000))
        assertEquals(0 to 4, listener.backOff)
    }

    // The encoder's own count of the result has to follow a changes frame that shrinks or grows it. If it didn't,
    // the next snapshot's counts would stop adding up and it would quietly be sent in full, every time.
    @Test
    fun aChangesFrameThatResizesTheResultIsBuiltOnByTheNext() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(gone("b"))
        assertEquals(2, listener.encoder.baseCount)
        listener.server(doc("a", 1, "changed"))
        assertEquals(listOf(FULL, CHANGES, CHANGES), listener.kinds)

        listener.server(doc("e", 5), doc("f", 6))
        assertEquals(4, listener.encoder.baseCount)
        listener.server(doc("f", 6, "changed"))
        assertEquals(listOf(FULL, CHANGES, CHANGES, CHANGES, CHANGES), listener.kinds)
        assertEquals(listOf("items/a", "items/c", "items/e", "items/f"), listener.paths)
        assertEquals(listOf(0, 1, 2, 3, 4), listener.sequences)
    }

    // An SDK error, a snapshot that failed to encode or a buffer that couldn't be allocated: the callback took the
    // base and sent nothing, so .NET may not hold what the next changes would build on.
    @Test
    fun aCallbackThatSentNothingMakesTheNextFrameFull() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2))
        listener.server(doc("a", 1, "changed"))
        assertTrue(listener.encoder.takeBase())
        listener.server(doc("b", 2, "changed"))
        listener.server(doc("a", 1, "again"))
        assertEquals(listOf(FULL, CHANGES, FULL, CHANGES), listener.kinds)
        assertEquals(listOf(0, 1, 2, 3), listener.sequences)
    }

    // The same through the callback's own ways out: Firestore reporting an error in place of a snapshot, and a
    // snapshot the writer refuses. Each tells .NET, which stops the listener; if anything did follow, it could not be
    // built on a frame from before.
    @Test
    fun anErrorOrASnapshotThatFailsToEncodeLeavesNoBase() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(doc("a", 1, "changed"))
        listener.sink.expectErrors = true

        val denied = FirebaseFirestoreException("denied", FirebaseFirestoreException.Code.PERMISSION_DENIED)
        listener.encoder.onQueryEvent(null, denied)
        assertEquals(listOf(FirebaseFirestoreException.Code.PERMISSION_DENIED.value()), listener.sink.errors)
        listener.server(doc("b", 2, "changed"))
        assertEquals(listOf(FULL, CHANGES, FULL), listener.kinds)

        listener.server(doc("c", 3, "changed"))
        assertEquals(listOf(FULL, CHANGES, FULL, CHANGES), listener.kinds)
        // As a changes frame or in full, the snapshot holds a document that can't be written.
        listener.server(tooDeep("c", 3))
        assertEquals(PeerlessListeners.ERROR_ENCODING_FAILED, listener.sink.errors.last())
        assertEquals(2, listener.sink.errors.size)
        assertEquals(4, listener.sink.frames.size)
        listener.server(doc("c", 3, "shallow again"))
        assertEquals(listOf(FULL, CHANGES, FULL, CHANGES, FULL), listener.kinds)
        listener.server(doc("a", 1, "again"))
        assertEquals(listOf(FULL, CHANGES, FULL, CHANGES, FULL, CHANGES), listener.kinds)
        // Only frames that were sent took a sequence.
        assertEquals(listOf(0, 1, 2, 3, 4, 5), listener.sequences)
    }

    // ---- Lists the encoder won't make a changes-only frame of. ----

    // The SDK asserts its own invariants while it builds the list. The snapshot's documents don't depend on it.
    @Test
    fun aChangeListTheSdkFailsToBuildIsSentInFull() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(doc("b", 2, "changed")) { view ->
            // A change to a document the previous result never held, which the SDK can't give an old index.
            val stranger = DocumentViewChange.create(DocumentViewChange.Type.MODIFIED, doc("x", 7))
            listener.querySnapshot(withChanges(view, listOf(stranger))).also {
                assertThrows(AssertionError::class.java) { it.getDocumentChanges(MetadataChanges.INCLUDE) }
            }
        }
        assertEquals(listOf(FULL, FULL), listener.kinds)
        assertEquals(listOf("items/a", "items/b", "items/c"), listener.paths)
        // The full frame is as good a base as any.
        listener.server(doc("a", 1, "changed"))
        assertEquals(listOf(FULL, FULL, CHANGES), listener.kinds)

        // Not only its assertions: whatever the SDK throws while building the list is no reason to lose the snapshot.
        val other = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        other.server(doc("a", 1), doc("b", 2), doc("c", 3))
        other.server(doc("b", 2, "changed")) { view ->
            val unreadable = object : AbstractList<DocumentViewChange>() {
                override val size: Int get() = throw IllegalStateException("the view's changes can't be read")

                override fun get(index: Int): DocumentViewChange = throw IllegalStateException("no change $index")
            }
            other.querySnapshot(withChanges(view, unreadable)).also {
                assertThrows(IllegalStateException::class.java) { it.getDocumentChanges(MetadataChanges.INCLUDE) }
            }
        }
        assertEquals(listOf(FULL, FULL), other.kinds)
        assertEquals(listOf("items/a", "items/b", "items/c"), other.paths)
        other.server(doc("c", 3, "changed"))
        assertEquals(listOf(FULL, FULL, CHANGES), other.kinds)

        // Running out of memory for the list, which grows with the change, is no reason either: the full frame may
        // well still fit.
        val exhausted = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        exhausted.server(doc("a", 1), doc("b", 2), doc("c", 3))
        exhausted.failChanges = OutOfMemoryError("the list")
        exhausted.server(doc("b", 2, "changed"))
        exhausted.failChanges = null
        assertEquals(listOf(FULL, FULL), exhausted.kinds)
        assertEquals(listOf(false, true), exhausted.asked)
        exhausted.server(doc("c", 3, "changed"))
        assertEquals(listOf(FULL, FULL, CHANGES), exhausted.kinds)

        // A snapshot made for a listener registered without metadata changes refuses to give the list with them.
        // PeerlessListeners never registers a changes-mode listener that way.
        val excluded = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        excluded.server(doc("a", 1), doc("b", 2), doc("c", 3))
        excluded.server(doc("b", 2, "changed")) { view ->
            val without = ViewSnapshot(
                view.query, view.documents, view.oldDocuments, view.changes, view.isFromCache, view.mutatedKeys,
                view.didSyncStateChange(), true, view.hasCachedResults(),
            )
            excluded.querySnapshot(without).also {
                assertThrows(IllegalArgumentException::class.java) { it.getDocumentChanges(MetadataChanges.INCLUDE) }
            }
        }
        assertEquals(listOf(FULL, FULL), excluded.kinds)
    }

    // Read from SDK 27.3.0 none of these can happen, so the lists are put in place of the SDK's own. An app may run
    // another version, and a frame built from such a list would be refused by the decoder, failing the listener.
    // Each is what one of the decoder's rules refuses (docs/wire-format.md).
    @Test
    fun aChangeListThatContradictsItsSnapshotIsSentInFull() {
        val changed = doc("b", 2, "changed")
        fun kindsWith(changes: (QuerySnapshot) -> List<DocumentChange>?): List<Int> {
            val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
            listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
            listener.server(changed) { view ->
                val snapshot = listener.querySnapshot(view)
                changes(snapshot)?.let { replaceChanges(snapshot, it) }
                snapshot
            }
            assertEquals(listOf(false, true), listener.asked)
            return listener.kinds
        }
        fun own(snapshot: QuerySnapshot) = snapshot.getDocumentChanges(MetadataChanges.INCLUDE)
        // Left alone, and with an equal list put in its place, the snapshot is a changes frame.
        assertEquals(listOf(FULL, CHANGES), kindsWith { null })
        assertEquals(
            listOf(FULL, CHANGES),
            kindsWith { listOf(change(changed, DocumentChange.Type.MODIFIED, 1, 1)) },
        )
        // A carried document that is pending in a snapshot that has no pending writes, or from the cache in one
        // that isn't.
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { listOf(change(changed, DocumentChange.Type.MODIFIED, 1, 1, pending = true)) },
        )
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { listOf(change(changed, DocumentChange.Type.MODIFIED, 1, 1, fromCache = true)) },
        )
        // An old index past the end of the list: of a document replaced where it is, of one that moves, and of one
        // removed (with an addition, so that the counts still add up).
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { listOf(change(changed, DocumentChange.Type.MODIFIED, 3, 3)) },
        )
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { listOf(change(changed, DocumentChange.Type.MODIFIED, 3, 1)) },
        )
        assertEquals(
            listOf(FULL, FULL),
            kindsWith {
                listOf(
                    change(doc("c", 3), DocumentChange.Type.REMOVED, 3, -1),
                    change(doc("x", 0), DocumentChange.Type.ADDED, -1, 0),
                )
            },
        )
        // A new index past the end of the list once the document has been taken out: three documents, one out,
        // which leaves places 0 to 2.
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { listOf(change(changed, DocumentChange.Type.MODIFIED, 1, 3)) },
        )
        // Changes that don't add up to the result's size: three documents, one more added, still three.
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { own(it) + change(doc("x", 0), DocumentChange.Type.ADDED, -1, 0) },
        )
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { own(it) + change(doc("c", 3), DocumentChange.Type.REMOVED, 2, -1) },
        )
        // A change that comes from nowhere and goes nowhere, in a list whose counts would otherwise add up.
        assertEquals(
            listOf(FULL, FULL),
            kindsWith {
                own(it) + change(doc("x", 0), DocumentChange.Type.MODIFIED, -1, -1) +
                    change(doc("c", 3), DocumentChange.Type.REMOVED, 2, -1)
            },
        )
    }

    // The SDK lists removals, then additions, then modifications, so the list a decoder works on never outgrows the
    // larger of the two results, and a decoder refuses one that would. A list in another order is the same changes
    // and, applied in its own order, the same result, but it isn't sent: here a full limit query trades its last
    // document for a new one, with the addition listed first.
    @Test
    fun aChangeListInAnotherOrderThanTheSdksIsSentInFull() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS, limit = 3)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(doc("z", 0)) { view ->
            assertEquals(
                listOf(DocumentViewChange.Type.REMOVED, DocumentViewChange.Type.ADDED), view.changes.map { it.type },
            )
            // The SDK's own list, built by the SDK from the view's changes the other way round.
            val reordered = listener.querySnapshot(withChanges(view, view.changes.reversed()))
            val changes = reordered.getDocumentChanges(MetadataChanges.INCLUDE)
            assertEquals(listOf(-1 to 0, 3 to -1), changes.map { it.oldIndex to it.newIndex })
            reordered
        }
        assertEquals(listOf(FULL, FULL), listener.kinds)
        assertEquals(listOf(false, true), listener.asked)
        assertEquals(listOf("items/z", "items/a", "items/b"), listener.paths)
        // In the SDK's order it is a changes-only frame.
        listener.server(doc("y", -1))
        assertEquals(listOf(FULL, FULL, CHANGES), listener.kinds)
        assertEquals(listOf(Change(REMOVED, 2, -1), Change(ADDED, -1, 0)), listener.lastChanges)
    }

    // ---- Full frames only. ----

    // A listener that sends full frames is registered the way the app asked, so the SDK hands it only the snapshots
    // the app is shown, and each is today's frame.
    @Test
    fun fullFramesModeIsTodaysBytesWhateverHappens() {
        for (metadata in listOf(false, true)) {
            val listener = Listener(PeerlessListeners.FRAMES_FULL, metadata = metadata)
            listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
            listener.server(doc("b", 2, "changed"))
            listener.local(doc("c", 3, "written here", pending = true))
            // The acknowledgement, which only a listener with metadata changes is raised.
            listener.server(doc("c", 3, "written here"))
            listener.server(gone("a"))
            // Most of the result at once, again and again: nothing is asked of the SDK and nothing is counted.
            repeat(4) { listener.server(doc("b", 2, "all $it"), doc("c", 3, "all $it")) }
            val sent = if (metadata) 9 else 8
            assertEquals(sent, listener.sink.frames.size)
            assertEquals("F".repeat(sent), listener.trace)
            assertEquals(0, listener.encoder.sent)
            assertEquals(0 to 0, listener.backOff)
            assertFalse(listener.encoder.baseValid)
            assertEquals(List(sent) { false }, listener.asked)
            assertEquals(List(sent) { false }, listener.probed)
            assertEquals(listOf("items/b", "items/c"), listener.paths)
            for (frame in listener.sink.frames) {
                assertEquals("50 4C 53 46 01 00 01 00", frame.take(8).joinToString(" ") { "%02X".format(it) })
            }
        }
    }

    // ---- How PeerlessListeners registers, through its public methods. ----

    @Test
    fun aFullFramesListenerIsRegisteredTheWayTheAppAsked() {
        for (metadata in listOf(false, true)) {
            val expected = if (metadata) MetadataChanges.INCLUDE else MetadataChanges.EXCLUDE
            assertEquals(expected, PeerlessListeners.registration(metadata, PeerlessListeners.FRAMES_FULL))

            // Without a frames argument, and with FRAMES_FULL for one.
            val plain = recordingQuery()
            PeerlessListeners.listen(plain, ArraySink(), PeerlessListeners.DELIVERY_BYTE_ARRAY, false, metadata)
            assertEquals(listOf(expected), plain.registered)
            assertEquals(listOf(null), plain.executors)

            val query = recordingQuery()
            val sink = ArraySink()
            PeerlessListeners.listen(
                query, sink, PeerlessListeners.DELIVERY_BYTE_ARRAY, false, metadata, PeerlessListeners.FRAMES_FULL,
            )
            assertEquals(listOf(expected), query.registered)

            // And what it sends is format 1.0, the bytes a snapshot has always been sent as: the header, the
            // snapshot's metadata, each document. Here, a snapshot from the cache with a write pending.
            val views = Listener(PeerlessListeners.FRAMES_FULL, metadata = metadata)
            views.local(doc("a", 1, pending = true), doc("b", 2))
            query.raise(views.lastView)
            assertEquals(1, sink.frames.size)
            assertArrayEquals(views.sink.frames.single(), sink.frames.single())
            val frame = sink.frames.single()
            assertEquals(
                "50 4C 53 46 01 00 01 00 01 01 00 00 00 03 02", frame.take(15).joinToString(" ") { "%02X".format(it) },
            )
            assertEquals(listOf(1, 2), Frame(frame).sections.map { it.first })
        }
    }

    // In a changes mode the listener is registered with metadata changes whatever the app asked, and what the app
    // asked is kept to decide which snapshots it is shown.
    @Test
    fun aChangesModeListenerIsRegisteredWithMetadataChangesWhateverTheAppAsked() {
        for (frames in listOf(PeerlessListeners.FRAMES_CHANGES, PeerlessListeners.FRAMES_CHANGES_ALWAYS)) {
            for (metadata in listOf(false, true)) {
                assertEquals(MetadataChanges.INCLUDE, PeerlessListeners.registration(metadata, frames))
                val query = recordingQuery()
                val sink = ArraySink()
                PeerlessListeners.listen(query, sink, PeerlessListeners.DELIVERY_BYTE_ARRAY, false, metadata, frames)
                assertEquals(listOf(MetadataChanges.INCLUDE), query.registered)

                // The first snapshot, then the result moving from cache to server with no document changed: a frame
                // only for an app that asked for metadata changes.
                val views = Listener(frames, metadata = true)
                views.cache(doc("a", 1), doc("b", 2))
                query.raise(views.lastView)
                views.server()
                query.raise(views.lastView)
                views.server(doc("a", 1, "changed"))
                query.raise(views.lastView)
                assertEquals(if (metadata) 3 else 2, sink.frames.size)
                assertEquals(List(sink.frames.size) { it }, sink.frames.map { Reader(Frame(it).section(3)).int() })
                assertEquals(
                    listOf(FULL) + List(sink.frames.size - 1) { CHANGES }, sink.frames.map { Frame(it).kind },
                )
            }
        }
        // An unknown frames value is refused before anything is registered.
        val query = recordingQuery()
        assertThrows(IllegalArgumentException::class.java) {
            PeerlessListeners.listen(query, ArraySink(), PeerlessListeners.DELIVERY_BYTE_ARRAY, false, false, 3)
        }
        assertEquals(emptyList<MetadataChanges>(), query.registered)
    }

    // ---- The golden frames, from the SDK's own objects. ----

    // GoldenFixtureTest writes both changes-only fixtures with the writer's building blocks. Here writeQueryChanges
    // makes them of a QuerySnapshot and its change list, which is the way a listener's frames are made.
    @Test
    fun theWriterMakesBothChangesFixturesOfTheSdksSnapshots() {
        val fixtures = File(
            System.getProperty("peerless.fixtures") ?: error("The peerless.fixtures system property is not set."),
        )
        fun found(id: String, fields: Map<String, Any>, pending: Boolean = false): MutableDocument {
            val document = MutableDocument.newFoundDocument(
                DocumentKey.fromPathString("items/$id"), SnapshotVersion(Timestamp(++version, 0)),
                READER.parseSetData(fields).data,
            )
            return if (pending) document.setHasLocalMutations() else document
        }
        val query = CoreQuery.atPath(ResourcePath.fromString("items"))
        fun snapshot(vararg documents: MutableDocument): QuerySnapshot {
            var set = DocumentSet.emptySet(query.comparator())
            var mutated = DocumentKey.emptyKeySet()
            for (document in documents) {
                set = set.add(document)
                if (document.hasLocalMutations()) mutated = mutated.insert(document.key)
            }
            val view = ViewSnapshot(SdkViews.wrap(query), set, set, emptyList(), false, mutated, false, false, false)
            return QUERY_SNAPSHOT.newInstance(PUBLIC_QUERY.newInstance(query, FIRESTORE), view, FIRESTORE)
        }
        // items/a is the document of query-nested.bin that has pending writes. Neither frame carries it, so only
        // its being in the result, and pending, matters here.
        val a = found("a", mapOf("tags" to listOf("x", "y")), pending = true)
        val b = found("b", mapOf("count" to 128L))
        val writer = FrameWriter()

        // query-changes.bin: items/b leaves and items/c {n: 1} arrives in front of items/a.
        val c = found("c", mapOf("n" to 1L))
        val first = snapshot(c, a)
        assertTrue(first.metadata.hasPendingWrites())
        val arrived = listOf(
            change(b, DocumentChange.Type.REMOVED, 1, -1), change(c, DocumentChange.Type.ADDED, -1, 0),
        )
        writer.writeQueryChanges(first, arrived, 1, 1, 2, false)
        assertEquals(60, writer.length())
        assertArrayEquals(File(fixtures, "query-changes.bin").readBytes(), writer.toByteArray())

        // query-changes-not-raised.bin: the app writes n: 1.0 to items/c, which the app isn't shown.
        val written = found("c", mapOf("n" to 1.0), pending = true)
        val second = snapshot(written, a)
        val replaced = listOf(change(written, DocumentChange.Type.MODIFIED, 0, 0, pending = true))
        writer.writeQueryChanges(second, replaced, 1, 2, 2, true)
        assertEquals(57, writer.length())
        assertArrayEquals(File(fixtures, "query-changes-not-raised.bin").readBytes(), writer.toByteArray())
    }

    // The flags byte of the document a changes-only frame carries for this path.
    private fun carriedFlags(frame: Frame, path: String): Int {
        val section = frame.section(2)
        val name = path.toByteArray()
        val at = (0..section.size - name.size).first { start -> name.indices.all { section[start + it] == name[it] } }
        return section[at + name.size].toInt()
    }

    private fun bits(value: Double) =
        ByteBuffer.allocate(8).order(ByteOrder.LITTLE_ENDIAN).putLong(value.toRawBits()).array()

    private fun contains(bytes: ByteArray, part: ByteArray) =
        (0..bytes.size - part.size).any { start -> part.indices.all { bytes[start + it] == part[it] } }

    private fun recordingQuery() = RecordingQuery(CoreQuery.atPath(ResourcePath.fromString("items")), FIRESTORE)

    // ---- The SDK side. ----

    private var version = 0L

    // The first documents of a result, d0 with rank 0 and so on.
    private fun many(count: Int, text: String = "v", pending: Boolean = false) =
        Array(count) { doc("d$it", it.toLong(), text, pending) }

    // The fields go through the SDK's own conversion of what an app writes, as a set() would. A score, when given,
    // is a double the query doesn't order by.
    private fun doc(
        id: String, rank: Long, text: String = "v", pending: Boolean = false, score: Double? = null,
    ): MutableDocument {
        val values = if (score == null) mapOf("rank" to rank, "text" to text)
        else mapOf("rank" to rank, "text" to text, "score" to score)
        val document = MutableDocument.newFoundDocument(
            DocumentKey.fromPathString("items/$id"), SnapshotVersion(Timestamp(++version, 0)),
            READER.parseSetData(values).data,
        )
        return if (pending) document.setHasLocalMutations() else document
    }

    // A document the writer refuses: its innermost map is nested one level deeper than the format allows.
    private fun tooDeep(id: String, rank: Long): MutableDocument {
        var deep: Any = "leaf"
        repeat(FrameWriter.MAX_DEPTH) { deep = mapOf("m" to deep) }
        val fields = READER.parseSetData(mapOf("rank" to rank, "deep" to deep)).data
        return MutableDocument.newFoundDocument(
            DocumentKey.fromPathString("items/$id"), SnapshotVersion(Timestamp(++version, 0)), fields,
        )
    }

    private fun change(
        document: Document, type: DocumentChange.Type, oldIndex: Int, newIndex: Int,
        fromCache: Boolean = false, pending: Boolean = false,
    ): DocumentChange {
        val snapshot = FROM_DOCUMENT.invoke(null, FIRESTORE, document, fromCache, pending)
        return DOCUMENT_CHANGE.newInstance(snapshot, type, oldIndex, newIndex)
    }

    // getDocumentChanges(MetadataChanges.INCLUDE) keeps the list it built; this puts another where it keeps it. The
    // list without metadata changes is still the SDK's own, built from the view's snapshot when it is asked for.
    private fun replaceChanges(snapshot: QuerySnapshot, changes: List<DocumentChange>) {
        CACHED_CHANGES.set(snapshot, changes)
        CACHED_CHANGES_STATE.set(snapshot, MetadataChanges.INCLUDE)
        assertEquals(changes, snapshot.getDocumentChanges(MetadataChanges.INCLUDE))
    }

    private fun gone(id: String): MutableDocument =
        MutableDocument.newNoDocument(DocumentKey.fromPathString("items/$id"), SnapshotVersion(Timestamp(++version, 0)))

    // A view's snapshot with other changes in place of its own, and everything else as it was.
    private fun withChanges(view: ViewSnapshot, changes: List<DocumentViewChange>) = ViewSnapshot(
        view.query, view.documents, view.oldDocuments, changes, view.isFromCache, view.mutatedKeys,
        view.didSyncStateChange(), view.excludesMetadataChanges(), view.hasCachedResults(),
    )

    /**
     * In place of a view's changes, so the SDK can't build either of the snapshot's change lists, and counting how
     * often it tried: getDocumentChanges() walks the view's changes each time it is called until it succeeds.
     */
    private inner class Unreadable : AbstractList<DocumentViewChange>() {
        var reads = 0

        override val size: Int
            get() {
                reads++
                throw IllegalStateException("the view's changes can't be read")
            }

        override fun get(index: Int): DocumentViewChange = throw IllegalStateException("no change $index")

        fun inPlaceOfChanges(view: ViewSnapshot) = withChanges(view, this)
    }

    /** A document as .NET holds it: its path, its own metadata, and its fields as the bytes a frame carries. */
    private data class Held(val path: String, val fromCache: Boolean, val pending: Boolean, val fields: String)

    /**
     * One query listener: the SDK's view on one side, the encoder and what .NET would hold on the other. With
     * [direct], frames arrive in the encoder's direct buffer, whose replacement a test can make fail. With [timed],
     * it is the listener the benchmark registers, whose frames come with their timings. [metadata] is whether the
     * app asked for metadata changes.
     *
     * Each snapshot of the view goes through two of the SDK's own QueryListeners, as its event manager would send
     * it. One is registered the way PeerlessListeners registers (with metadata changes in a changes mode, the app's
     * way otherwise), and what it raises is what the encoder is called with. The other is registered the way the
     * app asked and is only watched: the app must be shown a snapshot exactly when that one is raised.
     */
    private class Listener(
        private val frames: Int, limit: Long? = null, direct: Boolean = false, timed: Boolean = false,
        metadata: Boolean = false,
    ) {
        val sink = ArraySink(direct, timed)
        var failDirect = false

        /** What the SDK throws, when set, in place of building the list with metadata changes. */
        var failChanges: Throwable? = null

        /** The same for the list without them, which only says whether the app is shown the snapshot. */
        var failProbe: Throwable? = null
        private val listsAsked = StringBuilder()
        private var given: List<DocumentChange>? = null

        val encoder = object : PeerlessListeners.Encoder(
            sink, if (direct) PeerlessListeners.DELIVERY_DIRECT_BUFFER else PeerlessListeners.DELIVERY_BYTE_ARRAY,
            timed, frames, metadata,
        ) {
            override fun allocateDirect(capacity: Int): ByteBuffer {
                if (failDirect) throw OutOfMemoryError("direct")
                return super.allocateDirect(capacity)
            }

            override fun changesWithMetadata(snapshot: QuerySnapshot): List<DocumentChange> {
                listsAsked.append('m')
                failChanges?.let { throw it }
                return super.changesWithMetadata(snapshot).also { given = it }
            }

            override fun changesWithoutMetadata(snapshot: QuerySnapshot): List<DocumentChange> {
                listsAsked.append('d')
                failProbe?.let { throw it }
                return super.changesWithoutMetadata(snapshot)
            }
        }

        /** The encoder's quiet snapshots still to come, and how many the last large list asked for. */
        val backOff get() = encoder.quiet to encoder.backoff

        /**
         * For each callback, whether the encoder asked the SDK for the snapshot's change list with metadata changes,
         * which is the list a changes-only frame is made from, and whether it asked for the one without, which only
         * says whether the app is shown the snapshot.
         */
        val asked get() = lists.map { 'm' in it }
        val probed get() = lists.map { 'd' in it }

        /**
         * The same with their order: for each callback a letter for each list asked for, m for the one with metadata
         * changes and d (documents only) for the one without, or nothing. Neither is ever asked for twice.
         */
        val lists = mutableListOf<String>()

        /**
         * How often the encoder could have asked for the frame's list and asked for the one without metadata changes
         * first, for fear of a long list that would not be sent: how often that spared it the frame's list, and how
         * often the app was shown the snapshot after all.
         */
        var listsSpared = 0
            private set
        var listsNotSpared = 0
            private set

        /**
         * What each callback did: F sent a full frame, C a changes-only frame the app is shown, c one it isn't
         * shown, - sent nothing, ! reported an error.
         */
        val trace get() = outcomes.joinToString("")
        private val outcomes = mutableListOf<Char>()

        /** Kind, sequence, changes and carried paths of each frame sent. */
        val kinds = mutableListOf<Int>()
        val sequences = mutableListOf<Int>()
        var lastChanges = emptyList<Change>()
        var lastCarried = emptyList<String>()
        lateinit var lastFrame: Frame
        lateinit var lastSnapshot: QuerySnapshot

        /** The view's snapshot as the SDK raised it to the listener the encoder is called by. */
        lateinit var lastView: ViewSnapshot

        /**
         * Say that the app's own listener can't be the judge of the next snapshot: the test has taken from the SDK
         * what it needs to say whether the app is shown it.
         */
        var unjudged = false

        /** The result as a decoder that applied every frame so far holds it. */
        var held = listOf<Held>()
            private set
        val paths get() = held.map { it.path }

        private val query = CoreQuery.atPath(ResourcePath.fromString("items"))
            .orderBy(OrderBy.getInstance(OrderBy.Direction.ASCENDING, FieldPath.fromSingleSegment("rank")))
            .let { if (limit == null) it else it.limitToFirst(limit) }
        private val view = SdkViews.of(query)
        private var synced = DocumentKey.emptyKeySet()

        private var toEncoder: ViewSnapshot? = null
        private var toApp: ViewSnapshot? = null
        private val native = QueryListener(
            SdkViews.wrap(query), options(metadata || frames != PeerlessListeners.FRAMES_FULL),
        ) { snapshot, _ -> toEncoder = snapshot }
        private val app = QueryListener(SdkViews.wrap(query), options(metadata)) { snapshot, _ -> toApp = snapshot }

        // Both of the SDK's options that a registration's MetadataChanges sets, as Query.addSnapshotListener sets
        // them.
        private fun options(metadata: Boolean) = EventManager.ListenOptions().apply {
            includeDocumentMetadataChanges = metadata
            includeQueryMetadataChanges = metadata
            waitForSyncWhenOnline = false
        }

        /** Documents as the server reports them, on a target that is current: the snapshot is from the server. */
        fun server(vararg documents: MutableDocument) = apply(documents, current = true)

        /** As [server], with the test making the QuerySnapshot the listener is called with. */
        fun server(vararg documents: MutableDocument, snapshot: (ViewSnapshot) -> QuerySnapshot) =
            apply(documents, current = true, snapshot)

        /** Documents read from the cache before the server has answered. */
        fun cache(vararg documents: MutableDocument) = apply(documents, current = false)

        /** A write made on this device: no word from the server. */
        fun local(vararg documents: MutableDocument) = apply(documents, current = null)

        /** As [local], with the test making the QuerySnapshot the listener is called with. */
        fun local(vararg documents: MutableDocument, snapshot: (ViewSnapshot) -> QuerySnapshot) =
            apply(documents, current = null, snapshot)

        /** The connection is lost: nothing changes but where the result is from. */
        fun offline() = raise(view.applyOnlineStateChange(OnlineState.OFFLINE).snapshot, ::querySnapshot)

        /** As [offline], answering false, and calling nobody, when the result was from the cache already. */
        fun tryOffline(): Boolean {
            val snapshot = view.applyOnlineStateChange(OnlineState.OFFLINE).snapshot ?: return false
            raise(snapshot, ::querySnapshot)
            return true
        }

        /**
         * As [server], [cache] and [local], for a change that may be none at all: answers false, and calls nobody,
         * when the view makes no snapshot of it.
         */
        fun tryApply(documents: List<MutableDocument>, current: Boolean?): Boolean {
            val snapshot = changed(documents.toTypedArray(), current) ?: return false
            raise(snapshot, ::querySnapshot)
            return true
        }

        /**
         * The view's next snapshot as the encoder's listener is raised it, without the encoder being called: for a
         * test that calls the encoder itself, from inside the sink for one. [current] is as in [server] (true),
         * [cache] (false) and [local] (null). Nothing this listener keeps of what was sent follows such a snapshot.
         */
        fun unsent(vararg documents: MutableDocument, current: Boolean?): QuerySnapshot {
            val snapshot = changed(documents, current)
            assertNotNull("the view raised no snapshot", snapshot)
            toEncoder = null
            app.onViewSnapshot(snapshot!!)
            native.onViewSnapshot(snapshot)
            return querySnapshot(checkNotNull(toEncoder))
        }

        private fun apply(
            documents: Array<out MutableDocument>, current: Boolean?,
            querySnapshot: (ViewSnapshot) -> QuerySnapshot = ::querySnapshot,
        ) = raise(changed(documents, current), querySnapshot)

        private fun changed(documents: Array<out MutableDocument>, current: Boolean?): ViewSnapshot? {
            var changed = DocumentCollections.emptyDocumentMap()
            for (document in documents) changed = changed.insert(document.key, document)
            val target = if (current == null) null else targetChange(documents, current)
            return view.applyChanges(view.computeDocChanges(changed), target).snapshot
        }

        // What the watch stream tells the view alongside the documents: which of them the server has, and whether
        // the target has caught up. Without it the view would hold every document as unconfirmed.
        private fun targetChange(documents: Array<out MutableDocument>, current: Boolean): TargetChange {
            var added = DocumentKey.emptyKeySet()
            var removed = DocumentKey.emptyKeySet()
            for (document in documents) {
                if (document.isFoundDocument && !synced.contains(document.key)) added = added.insert(document.key)
                if (!document.isFoundDocument && synced.contains(document.key)) removed = removed.insert(document.key)
            }
            for (key in added) synced = synced.insert(key)
            for (key in removed) synced = synced.remove(key)
            return TARGET_CHANGE.newInstance(NO_RESUME_TOKEN, current, added, DocumentKey.emptyKeySet(), removed)
        }

        // The view's snapshot goes to both listeners, and what the first raises goes to the encoder.
        private fun raise(snapshot: ViewSnapshot?, querySnapshot: (ViewSnapshot) -> QuerySnapshot) {
            assertNotNull("the view raised no snapshot", snapshot)
            toEncoder = null
            toApp = null
            app.onViewSnapshot(snapshot!!)
            native.onViewSnapshot(snapshot)
            val raised = toEncoder
            if (raised == null) {
                // Only a listener registered the app's way is ever passed over, and then the app's is too.
                assertEquals("frames", PeerlessListeners.FRAMES_FULL, frames)
                assertNull(toApp)
                return
            }
            toApp?.let {
                // What the design rests on: the snapshot the app's own listener would get has the same documents,
                // the same pending writes and the same isFromCache as the one the encoder is given.
                assertEquals(raised.documents, it.documents)
                assertEquals(raised.mutatedKeys, it.mutatedKeys)
                assertEquals(raised.isFromCache, it.isFromCache)
            }
            lastView = raised
            val judged = !unjudged
            unjudged = false
            onEvent(querySnapshot(raised), if (judged) toApp != null else null)
        }

        // The query listener's callback: the encoder's own, which is all that PeerlessListeners' listener calls.
        // [shown] is whether the SDK raises the snapshot to a listener registered the way the app asked, or null
        // when the test has made that impossible to say.
        private fun onEvent(snapshot: QuerySnapshot, shown: Boolean?) {
            val base = held
            val framesBefore = sink.frames.size
            val errorsBefore = sink.errors.size
            val callsBefore = sink.calls
            // Nothing in the way of asking for the frame's list: a base, sizes that don't say full, no back-off.
            val asking = frames != PeerlessListeners.FRAMES_FULL && encoder.baseValid && encoder.quiet == 0
                && !PeerlessListeners.Encoder.sizesSayFull(encoder.baseCount, snapshot.size())
            listsAsked.setLength(0)
            given = null
            encoder.onQueryEvent(snapshot, null)
            lists.add(listsAsked.toString())
            assertTrue("a list asked for twice: ${lists.last()}", lists.last() in listOf("", "m", "d", "md", "dm"))
            if (asking && lists.last() == "d") listsSpared++
            if (asking && lists.last() == "dm") listsNotSpared++
            lastSnapshot = snapshot
            val fromCache = snapshot.metadata.isFromCache
            val pending = snapshot.metadata.hasPendingWrites()

            if (sink.errors.size > errorsBefore) {
                // The snapshot failed to encode: .NET was told, and holds what it held.
                assertEquals("errors from one callback", errorsBefore + 1, sink.errors.size)
                assertEquals("frames from a callback that reported an error", framesBefore, sink.frames.size)
                outcomes.add('!')
                return
            }
            if (sink.frames.size == framesBefore) {
                // Nothing was sent, which only a snapshot the app isn't shown allows, and .NET heard nothing at all.
                assertTrue("a listener that sends full frames sent nothing", frames != PeerlessListeners.FRAMES_FULL)
                if (shown != null) assertFalse("nothing was sent for a snapshot the SDK shows the app", shown)
                assertEquals("calls to the sink from a callback that sent nothing", callsBefore, sink.calls)
                // When the encoder still counts on what .NET holds, that must be this snapshot's documents, with
                // their own pending writes. Only isFromCache may differ, which the next frame brings.
                if (encoder.baseValid) {
                    assertEquals(
                        result(snapshot).map { it.copy(fromCache = false) }, held.map { it.copy(fromCache = false) },
                    )
                }
                outcomes.add('-')
                return
            }
            assertEquals("frames sent by one callback", framesBefore + 1, sink.frames.size)

            val frame = Frame(sink.frames.last())
            lastFrame = frame
            val result = result(snapshot)

            if (frames == PeerlessListeners.FRAMES_FULL) {
                assertArrayEquals(fullFrame(snapshot, sequence = null), frame.bytes)
                held = result
                outcomes.add('F')
                return
            }

            val sequence = kinds.size
            assertEquals("minor version", FrameWriter.MINOR_CHANGES.toInt(), frame.minor)
            kinds.add(frame.kind)
            if (frame.kind == FULL) {
                // Today's frame but for the minor version, then the sequence. A full frame can't say that the app
                // isn't shown its snapshot.
                assertArrayEquals(fullFrame(snapshot, sequence), frame.bytes)
                if (shown != null) assertTrue("a full frame for a snapshot the SDK doesn't show the app", shown)
                sequences.add(sequence)
                lastChanges = emptyList()
                lastCarried = emptyList()
                held = result
                outcomes.add('F')
                return
            }

            assertEquals("kind", CHANGES, frame.kind)
            assertEquals(listOf(1, 2, 3), frame.sections.map { it.first })
            // The snapshot's own metadata, pending writes included.
            assertArrayEquals(
                byteArrayOf(((if (fromCache) 1 else 0) or (if (pending) 2 else 0)).toByte()), frame.section(1),
            )

            // Section 3, applied to what the frames before left.
            val reader = Reader(frame.section(3))
            sequences.add(reader.int())
            assertEquals("sequence", sequence, sequences.last())
            val flags = reader.byte()
            assertTrue("flags $flags", flags == 0 || flags == 1)
            val notRaised = flags == 1
            if (shown != null) {
                assertEquals(
                    "the frame says the app isn't shown a snapshot the SDK would show it, or the reverse",
                    !shown, notRaised,
                )
            }
            assertEquals("base count", base.size, reader.varint())
            val newCount = reader.varint()
            assertEquals("new count", result.size, newCount)
            val changes = List(reader.varint()) { Change(reader.byte(), reader.varint() - 1, reader.varint() - 1) }
            assertTrue("bytes after the last change", reader.atEnd())
            // Only the changes that make a decoder shift its list are limited.
            assertTrue(changes.count { it.oldIndex != it.newIndex } <= FrameWriter.MAX_STRUCTURAL_CHANGES)
            if (notRaised) assertTrue(changes.size <= maxOf(32, newCount / 4))

            // The documents the frame carries, in change order: the SDK's for that change, each with its own
            // pending writes and the snapshot's isFromCache.
            val carried = given!!.filter { it.newIndex >= 0 }.map { it.document }
            val documents = FrameWriter()
            documents.writeVarint(carried.size)
            for (document in carried) {
                assertEquals(fromCache, document.metadata.isFromCache)
                documents.writeDocument(
                    document.reference.path, true, fromCache, document.metadata.hasPendingWrites(), document.data,
                )
            }
            assertArrayEquals(documents.toByteArray(), frame.section(2))

            val capacity = maxOf(base.size, newCount)
            val work = base.toMutableList()
            var next = 0
            for (change in changes) {
                assertEquals(change.type == ADDED, change.oldIndex < 0)
                assertEquals(change.type == REMOVED, change.newIndex < 0)
                val taken = if (change.oldIndex < 0) null else {
                    assertTrue("old index in range", change.oldIndex < work.size)
                    work.removeAt(change.oldIndex)
                }
                if (change.newIndex >= 0) {
                    assertTrue("new index in range", change.newIndex <= work.size)
                    assertTrue("the working list outgrew both results", work.size < capacity)
                    val document = holding(carried[next++])
                    if (taken != null) assertEquals("a modified document's path", taken.path, document.path)
                    work.add(change.newIndex, document)
                }
            }
            assertEquals("carried documents consumed", carried.size, next)
            // A document the frame doesn't carry is the one the base held, pending writes and all, and takes the
            // frame's isFromCache. Together they must be what the SDK says the result is, to the bit.
            val applied = work.map { if (it.fromCache == fromCache) it else it.copy(fromCache = fromCache) }
            assertEquals(result, applied)
            // What the decoder checks of its own count: the snapshot has pending writes when a document does.
            assertEquals(pending, applied.any { it.pending })
            lastChanges = changes
            lastCarried = carried.map { it.reference.path }
            held = applied
            outcomes.add(if (notRaised) 'c' else 'C')
        }

        private val scratch = FrameWriter()

        // Fields compared as the bytes a frame carries them in, so two NaNs with different payloads differ here as
        // they do in .NET, where Java's own comparison of doubles calls them equal.
        private fun holding(document: DocumentSnapshot): Held {
            scratch.reset()
            scratch.writeMapBody(document.data!!)
            return Held(
                document.reference.path, document.metadata.isFromCache, document.metadata.hasPendingWrites(),
                String(scratch.buffer(), 0, scratch.length(), Charsets.ISO_8859_1),
            )
        }

        private fun result(snapshot: QuerySnapshot) = snapshot.documents.map { holding(it) }

        // A full frame put together from the writer's building blocks, which the golden fixtures pin, so that what
        // the writer makes of a whole QuerySnapshot is compared with something other than itself: the header, the
        // snapshot's metadata, every document in query order with its own flags and, in changes mode, the sequence.
        private fun fullFrame(snapshot: QuerySnapshot, sequence: Int?): ByteArray {
            val writer = FrameWriter()
            if (sequence == null) writer.writeHeader(FrameWriter.KIND_QUERY)
            else writer.writeHeader(FrameWriter.KIND_QUERY, FrameWriter.MINOR_CHANGES)
            writer.writeMetadataSection(snapshot.metadata.isFromCache, snapshot.metadata.hasPendingWrites())
            writer.beginSection(FrameWriter.SECTION_DOCUMENTS)
            writer.writeVarint(snapshot.size())
            for (document in snapshot.documents) {
                writer.writeDocument(
                    document.reference.path, true, document.metadata.isFromCache,
                    document.metadata.hasPendingWrites(), document.data,
                )
            }
            writer.endSection()
            if (sequence != null) writer.writeSequenceSection(sequence)
            return writer.toByteArray()
        }

        fun querySnapshot(snapshot: ViewSnapshot): QuerySnapshot = QUERY_SNAPSHOT.newInstance(
            PUBLIC_QUERY.newInstance(query, FIRESTORE), snapshot, FIRESTORE,
        )
    }

    private data class Change(val type: Int, val oldIndex: Int, val newIndex: Int)

    private class Frame(val bytes: ByteArray) {
        val minor = bytes[5].toInt()
        val kind = bytes[6].toInt()
        val sections = mutableListOf<Pair<Int, ByteArray>>()

        init {
            assertEquals("PLSF", String(bytes, 0, 4, Charsets.US_ASCII))
            var position = 8
            while (position < bytes.size) {
                val length = ByteBuffer.wrap(bytes, position + 1, 4).order(ByteOrder.LITTLE_ENDIAN).int
                sections.add(bytes[position].toInt() to bytes.copyOfRange(position + 5, position + 5 + length))
                position += 5 + length
            }
            assertEquals(bytes.size, position)
        }

        fun section(id: Int) = sections.single { it.first == id }.second
    }

    private class Reader(private val bytes: ByteArray) {
        private var position = 0

        fun byte() = bytes[position++].toInt() and 0xFF

        fun int(): Int = byte() or (byte() shl 8) or (byte() shl 16) or (byte() shl 24)

        fun varint(): Int {
            var value = 0
            var shift = 0
            while (true) {
                val next = byte()
                value = value or ((next and 0x7F) shl shift)
                if (next < 0x80) return value
                shift += 7
            }
        }

        fun atEnd() = position == bytes.size
    }

    // Each frame as its own array, however it was delivered. A timed listener's frames must come through
    // onTimedFrame and an untimed one's through onFrame.
    private class ArraySink(private val direct: Boolean = false, private val timed: Boolean = false) : FrameSink {
        val frames = mutableListOf<ByteArray>()
        val buffers = mutableListOf<ByteBuffer>()

        /** Every call .NET has had, of any method. */
        var calls = 0
            private set

        /** Run once the next frame has been read, where .NET's callback for it would run. */
        var duringNextFrame: (() -> Unit)? = null

        override fun onBuffer(buffer: ByteBuffer) {
            calls++
            if (!direct) throw AssertionError("byte-array delivery handed over a buffer")
            buffers.add(buffer)
        }

        override fun onFrame(frame: Any?, length: Int) {
            calls++
            if (timed) throw AssertionError("a timed listener sent an untimed frame")
            received(frame, length)
        }

        override fun onTimedFrame(
            frame: Any?, length: Int, startNanos: Long, startCpuNanos: Long, encodeNanos: Long, encodeCpuNanos: Long,
        ) {
            calls++
            if (!timed) throw AssertionError("an untimed listener sent a timed frame")
            received(frame, length)
        }

        private fun received(frame: Any?, length: Int) {
            if (direct) {
                assertEquals("direct delivery passes no array", null, frame)
                frames.add(ByteArray(length).also { buffers.last().duplicate().apply { clear() }.get(it) })
            } else {
                frames.add((frame as ByteArray).copyOf(length))
            }
            duringNextFrame?.also { duringNextFrame = null }?.invoke()
        }

        /** Error codes reported, once a test has said it expects some. */
        val errors = mutableListOf<Int>()
        var expectErrors = false

        override fun onError(code: Int, message: String, cause: Throwable?, causeType: String?, codeName: String?) {
            calls++
            if (!expectErrors) throw AssertionError("unexpected error $code: $message", cause)
            errors.add(code)
        }
    }

    private companion object {
        const val FULL = 1
        const val CHANGES = 3

        const val ADDED = 0
        const val MODIFIED = 1
        const val REMOVED = 2

        // Two NaNs the SDK calls equal and .NET doesn't: the bits a frame carries differ.
        val NAN_ONE: Double = Double.fromBits(0x7FF8000000000001L)
        val NAN_TWO: Double = Double.fromBits(0x7FF8000000000002L)

        // An instance without running a constructor: building a real one needs an Android context and a Firebase
        // app, and nothing read here (paths, metadata, integer, double and string fields) asks the instance anything.
        val FIRESTORE: FirebaseFirestore = run {
            val unsafeClass = Class.forName("sun.misc.Unsafe")
            val unsafe = unsafeClass.getDeclaredField("theUnsafe").apply { isAccessible = true }.get(null)
            unsafeClass.getMethod("allocateInstance", Class::class.java)
                .invoke(unsafe, FirebaseFirestore::class.java) as FirebaseFirestore
        }

        val READER = UserDataReader(DatabaseId.forProject("peerless-tests"))

        // Protobuf is on the tests' runtime classpath only, so its ByteString can't be named here.
        val NO_RESUME_TOKEN: Any =
            checkNotNull(Class.forName("com.google.protobuf.ByteString").getField("EMPTY").get(null))

        @Suppress("UNCHECKED_CAST")
        val TARGET_CHANGE = TargetChange::class.java.constructors.single() as Constructor<TargetChange>

        val PUBLIC_QUERY = PublicQuery::class.java
            .getDeclaredConstructor(CoreQuery::class.java, FirebaseFirestore::class.java)
            .apply { isAccessible = true }

        val QUERY_SNAPSHOT = QuerySnapshot::class.java
            .getDeclaredConstructor(PublicQuery::class.java, ViewSnapshot::class.java, FirebaseFirestore::class.java)
            .apply { isAccessible = true }

        val FROM_DOCUMENT = QueryDocumentSnapshot::class.java.getDeclaredMethod(
            "fromDocument", FirebaseFirestore::class.java, Document::class.java,
            Boolean::class.javaPrimitiveType, Boolean::class.javaPrimitiveType,
        ).apply { isAccessible = true }

        val DOCUMENT_CHANGE = DocumentChange::class.java.getDeclaredConstructor(
            QueryDocumentSnapshot::class.java, DocumentChange.Type::class.java,
            Int::class.javaPrimitiveType, Int::class.javaPrimitiveType,
        ).apply { isAccessible = true }

        val CACHED_CHANGES = QuerySnapshot::class.java.getDeclaredField("cachedChanges").apply { isAccessible = true }

        val CACHED_CHANGES_STATE =
            QuerySnapshot::class.java.getDeclaredField("cachedChangesMetadataState").apply { isAccessible = true }
    }
}

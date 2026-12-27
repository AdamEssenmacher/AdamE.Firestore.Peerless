package com.adame.firestore.peerless

import com.google.firebase.Timestamp
import com.google.firebase.firestore.DocumentChange
import com.google.firebase.firestore.FirebaseFirestore
import com.google.firebase.firestore.FirebaseFirestoreException
import com.google.firebase.firestore.MetadataChanges
import com.google.firebase.firestore.QueryDocumentSnapshot
import com.google.firebase.firestore.QuerySnapshot
import com.google.firebase.firestore.UserDataReader
import com.google.firebase.firestore.core.DocumentViewChange
import com.google.firebase.firestore.core.OrderBy
import com.google.firebase.firestore.core.View
import com.google.firebase.firestore.core.ViewSnapshot
import com.google.firebase.firestore.model.DatabaseId
import com.google.firebase.firestore.model.Document
import com.google.firebase.firestore.model.DocumentCollections
import com.google.firebase.firestore.model.DocumentKey
import com.google.firebase.firestore.model.FieldPath
import com.google.firebase.firestore.model.MutableDocument
import com.google.firebase.firestore.model.ResourcePath
import com.google.firebase.firestore.model.SnapshotVersion
import com.google.firebase.firestore.remote.TargetChange
import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test
import java.lang.reflect.Constructor
import java.nio.ByteBuffer
import java.nio.ByteOrder
import com.google.firebase.firestore.Query as PublicQuery
import com.google.firebase.firestore.core.Query as CoreQuery

/**
 * Which frame the encoder chooses for a snapshot, and what a changes frame holds, against the SDK's own snapshots:
 * each one comes from the SDK's View of a query, fed documents the way its sync engine feeds it, so the change lists
 * and their order are Firestore's and not this test's idea of them. Every changes frame is applied here, by the rule
 * in docs/wire-format.md, to the result the frames before it left, and must give the snapshot's own result.
 *
 * Nothing here needs a device, but it does reach into the SDK: a QuerySnapshot has no public constructor and needs a
 * FirebaseFirestore, which the documents used here never consult. The shim's tests pin SDK 26.0.2.
 */
class EncodeQueryTest {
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

    @Test
    fun aResultEmptiedByRemovalsIsAChangesFrameAndWhatFollowsItIsFull() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2))
        listener.server(gone("a"), gone("b"))
        assertEquals(listOf(FULL, CHANGES), listener.kinds)
        assertEquals(emptyList<String>(), listener.lastCarried)
        assertEquals(emptyList<String>(), listener.paths)
        // Against an empty base the SDK lists every document as added; that is sent as the full frame it amounts to,
        // in every mode.
        listener.server(doc("c", 3))
        assertEquals(listOf(FULL, CHANGES, FULL), listener.kinds)
    }

    // A local write makes two full frames: its own snapshot, and the next one, whose base had pending writes.
    @Test
    fun pendingWritesOnEitherSideAreSentInFull() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(doc("a", 1, "changed"))
        listener.local(doc("c", 3, "written here", pending = true))
        assertEquals(listOf(FULL, CHANGES, FULL), listener.kinds)
        // The server's echo of the write changes only that document's pending state, which the SDK's change list
        // leaves out: sent as changes it would be an empty list over a base that says the document is pending.
        listener.server(doc("c", 3, "written here"))
        assertEquals(listOf(FULL, CHANGES, FULL, FULL), listener.kinds)
        listener.server(doc("b", 2, "changed"))
        assertEquals(listOf(FULL, CHANGES, FULL, FULL, CHANGES), listener.kinds)
        assertEquals(listOf(0, 1, 2, 3, 4), listener.sequences)
    }

    // The snapshot has pending writes, yet the SDK's change list is empty: it leaves out a document whose data is
    // the same and only its pending state changed. Sent as changes, the frame would say nothing is pending.
    @Test
    fun aLocalWriteThatChangesNoDataIsStillSentInFull() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.local(doc("c", 3, pending = true))
        assertTrue(listener.lastSnapshot.metadata.hasPendingWrites())
        assertEquals(emptyList<Any>(), listener.lastSnapshot.documentChanges)
        assertEquals(listOf(FULL, FULL), listener.kinds)
        // And its echo: nothing pending on this side, but the base said that document was.
        listener.server(doc("c", 3))
        assertFalse(listener.lastSnapshot.metadata.hasPendingWrites())
        assertEquals(emptyList<Any>(), listener.lastSnapshot.documentChanges)
        assertEquals(listOf(FULL, FULL, FULL), listener.kinds)
        listener.server(doc("a", 1, "changed"))
        assertEquals(listOf(FULL, FULL, FULL, CHANGES), listener.kinds)
    }

    // The result moves from cache to server without any document changing: no changes, no documents, and the
    // decoder gives every document the frame's metadata.
    @Test
    fun aSyncStateChangeAloneIsAnEmptyChangesFrame() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.cache(doc("a", 1), doc("b", 2))
        assertTrue(listener.lastSnapshot.metadata.isFromCache)
        listener.server()
        assertFalse(listener.lastSnapshot.metadata.isFromCache)
        assertEquals(listOf(FULL, CHANGES), listener.kinds)
        assertEquals(emptyList<Change>(), listener.lastChanges)
        assertEquals(emptyList<String>(), listener.lastCarried)
    }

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
    // asked for, then not for 2, and so on through 16, where it stays. Every snapshot here could have been a changes
    // frame, and the ones whose list was asked for are.
    @Test
    fun aStreamOfLargeSnapshotsAsksForTheListLessAndLess() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        val expected = mutableListOf(false) // the first snapshot has no base, so there is nothing to ask about
        val states = mutableListOf(0 to 0)
        for (quiet in listOf(1, 2, 4, 8, 16, 16, 16)) {
            expected.add(true)
            states.add(quiet to quiet)
            repeat(quiet) {
                expected.add(false)
                states.add(quiet - 1 - it to quiet)
            }
        }
        assertEquals(1 + 7 + 63, expected.size)
        for (index in 1 until expected.size) {
            listener.server(doc("a", 1, "v$index"), doc("b", 2, "v$index"), doc("c", 3, "v$index"), doc("d", 4, "v$index"))
            assertEquals("quiet and backoff after snapshot $index", states[index], listener.backOff)
        }
        assertEquals(expected, listener.asked)
        assertEquals(expected.map { if (it) CHANGES else FULL }, listener.kinds)
        assertEquals(List(expected.size) { it }, listener.sequences)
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

        // The next large list starts again from one, not from eight.
        all("7")
        assertEquals(1 to 1, listener.backOff)
        assertEquals(CHANGES, listener.kinds.last())
        all("8")
        assertEquals(FULL, listener.kinds.last())
        all("9")
        assertEquals(2 to 2, listener.backOff)
        assertEquals(listOf(true, true, true, false, true), listener.asked.takeLast(5))
    }

    // A list with nothing in it is a list that isn't large. The result moving from cache to server without a
    // document changing ends the back-off like any small change the encoder asks about.
    @Test
    fun anEmptyChangeListEndsTheBackOff() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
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

    // Three of four changed in place is large (one more than half), and so is a list that carries nothing.
    @Test
    fun largeIsMoreThanHalfChangedInPlaceOrAListLongerThanWhatItLeaves() {
        val half = Listener(PeerlessListeners.FRAMES_CHANGES)
        half.server(*Array(8) { doc("d$it", it.toLong()) })
        half.server(*Array(4) { doc("d$it", it.toLong(), "changed") })
        assertEquals(0 to 0, half.backOff)
        half.server(*Array(5) { doc("d$it", it.toLong(), "again") })
        assertEquals(1 to 1, half.backOff)
        assertEquals(listOf(FULL, CHANGES, CHANGES), half.kinds)

        // Removals carry no documents, but the SDK still built the list: seven entries for a result of one.
        val removed = Listener(PeerlessListeners.FRAMES_CHANGES)
        removed.server(*Array(8) { doc("d$it", it.toLong()) })
        removed.server(*Array(4) { gone("d$it") })
        assertEquals(listOf(FULL, CHANGES), removed.kinds)
        assertEquals("four removals from a result that keeps four", 0 to 0, removed.backOff)
        removed.server(*Array(3) { gone("d${it + 4}") })
        assertEquals(listOf(FULL, CHANGES, CHANGES), removed.kinds)
        assertEquals(List(3) { REMOVED }, removed.lastChanges.map { it.type })
        assertEquals(emptyList<String>(), removed.lastCarried)
        assertEquals(listOf("items/d7"), removed.paths)
        assertEquals("three removals from a result that keeps one", 1 to 1, removed.backOff)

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

    // More changes than a decoder accepts can't be a changes frame, so the snapshot is sent in full. Whether the
    // list was large is still a matter of the result it is a part of: over a result more than twice its length the
    // next snapshot is asked about as usual, since a full frame there costs far more than the list.
    @Test
    fun aListTooLongToSendIsLargeOnlyByItsShareOfTheResult() {
        val tooLong = FrameWriter.MAX_CHANGES + 1
        val count = 2 * tooLong
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(*Array(count) { doc("d$it", it.toLong()) })
        listener.server(*Array(FrameWriter.MAX_CHANGES) { doc("d$it", it.toLong(), "changed") })
        assertEquals(listOf(FULL, CHANGES), listener.kinds)
        assertEquals(0 to 0, listener.backOff)
        // Exactly half of the result, in place: too long to send, not large.
        listener.server(*Array(tooLong) { doc("d$it", it.toLong(), "again") })
        assertEquals(listOf(FULL, CHANGES, FULL), listener.kinds)
        assertEquals(0 to 0, listener.backOff)
        listener.server(doc("d0", 0, "one"))
        assertEquals(listOf(FULL, CHANGES, FULL, CHANGES), listener.kinds)
        assertEquals(listOf(false, true, true, true), listener.asked)
        // One more than half: too long to send and large.
        listener.server(*Array(tooLong + 1) { doc("d$it", it.toLong(), "more") })
        assertEquals(listOf(FULL, CHANGES, FULL, CHANGES, FULL), listener.kinds)
        assertEquals(1 to 1, listener.backOff)
        listener.server(doc("d0", 0, "two"))
        assertEquals(listOf(FULL, CHANGES, FULL, CHANGES, FULL, FULL), listener.kinds)
        assertEquals(listOf(false, true, true, true, true, false), listener.asked)
    }

    // Snapshots that could not have been changes frames anyway (a write pending on either side, no usable base, an
    // empty base) are sent in full as ever. They neither use up a quiet snapshot nor change how long the next
    // back-off is.
    @Test
    fun snapshotsThatCouldNotBeChangesFramesLeaveTheBackOffAlone() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3), doc("d", 4))
        fun all(text: String) = listener.server(doc("a", 1, text), doc("b", 2, text), doc("c", 3, text), doc("d", 4, text))
        all("1") // asked
        all("2")
        all("3") // asked
        assertEquals(2 to 2, listener.backOff)

        // A local write, and the server's echo of it, whose base had the write pending.
        listener.local(doc("c", 3, "written here", pending = true))
        assertEquals(2 to 2, listener.backOff)
        listener.server(doc("c", 3, "written here"))
        assertEquals(2 to 2, listener.backOff)
        // A base that can't be used: the callback before this one sent nothing.
        assertTrue(listener.encoder.takeBase())
        all("4")
        assertEquals(2 to 2, listener.backOff)
        assertEquals(List(3) { FULL }, listener.kinds.takeLast(3))
        assertEquals(List(3) { false }, listener.asked.takeLast(3))

        // The two quiet snapshots are still to come, and only then is the list asked for again.
        all("5")
        assertEquals(1 to 2, listener.backOff)
        all("6")
        assertEquals(0 to 2, listener.backOff)
        assertEquals(listOf(false, false), listener.asked.takeLast(2))

        // With no quiet snapshots left, the same three still leave the back-off's length as it was...
        listener.local(doc("c", 3, "written again", pending = true))
        listener.server(doc("c", 3, "written again"))
        assertTrue(listener.encoder.takeBase())
        all("7")
        assertEquals(0 to 2, listener.backOff)
        assertEquals(List(3) { false }, listener.asked.takeLast(3))
        // ...so the next large list doubles it.
        all("8")
        assertEquals(4 to 4, listener.backOff)
        assertEquals(true, listener.asked.last())
        assertEquals(CHANGES, listener.kinds.last())
    }

    @Test
    fun anEmptyBaseLeavesTheBackOffAlone() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES)
        listener.server(doc("a", 1), doc("b", 2))
        // Two removals that leave nothing: a changes frame, and a large list.
        listener.server(gone("a"), gone("b"))
        assertEquals(listOf(FULL, CHANGES), listener.kinds)
        assertEquals(1 to 1, listener.backOff)
        // Against the empty base the SDK would list every document as added, so it isn't asked.
        listener.server(doc("c", 3), doc("d", 4), doc("e", 5))
        assertEquals(listOf(FULL, CHANGES, FULL), listener.kinds)
        assertEquals(1 to 1, listener.backOff)
        // The quiet snapshot is the next one that could have been a changes frame.
        listener.server(doc("c", 3, "changed"))
        assertEquals(listOf(FULL, CHANGES, FULL, FULL), listener.kinds)
        assertEquals(0 to 1, listener.backOff)
        listener.server(doc("d", 4, "changed"))
        assertEquals(listOf(FULL, CHANGES, FULL, FULL, CHANGES), listener.kinds)
        assertEquals(0 to 0, listener.backOff)
        assertEquals(listOf(false, true, false, false, true), listener.asked)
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
    // list of removals look like most of the result. Read from SDK 26.0.2 such a list can't happen.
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
        assertEquals("CFCFFCFFFFCFFFFFFFFC", run(750))
        assertEquals(16 to 16, listener.backOff)
        assertEquals("FFFFFFFFFFFFFFFFCFFF", run(1000))
        assertEquals(13 to 16, listener.backOff)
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

    @Test
    fun moreChangesThanADecoderAcceptsAreSentInFull() {
        val count = FrameWriter.MAX_CHANGES + 200
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(*Array(count) { doc("d$it", it.toLong()) })
        listener.server(*Array(FrameWriter.MAX_CHANGES) { doc("d$it", it.toLong(), "changed") })
        assertEquals(listOf(FULL, CHANGES), listener.kinds)
        assertEquals(FrameWriter.MAX_CHANGES, listener.lastChanges.size)
        listener.server(*Array(FrameWriter.MAX_CHANGES + 1) { doc("d$it", it.toLong(), "again") })
        assertEquals(listOf(FULL, CHANGES, FULL), listener.kinds)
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

    // The SDK asserts its own invariants while it builds the list. The snapshot's documents don't depend on it.
    @Test
    fun aChangeListTheSdkFailsToBuildIsSentInFull() {
        val listener = Listener(PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(doc("b", 2, "changed")) { view ->
            // A change to a document the previous result never held, which the SDK can't give an old index.
            val stranger = DocumentViewChange.create(DocumentViewChange.Type.MODIFIED, doc("x", 7))
            val broken = ViewSnapshot(
                view.query, view.documents, view.oldDocuments, listOf(stranger), view.isFromCache, view.mutatedKeys,
                view.didSyncStateChange(), view.excludesMetadataChanges(), view.hasCachedResults(),
            )
            listener.querySnapshot(broken).also { assertThrows(AssertionError::class.java) { it.documentChanges } }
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
            val broken = ViewSnapshot(
                view.query, view.documents, view.oldDocuments, unreadable, view.isFromCache, view.mutatedKeys,
                view.didSyncStateChange(), view.excludesMetadataChanges(), view.hasCachedResults(),
            )
            other.querySnapshot(broken).also { assertThrows(IllegalStateException::class.java) { it.documentChanges } }
        }
        assertEquals(listOf(FULL, FULL), other.kinds)
        assertEquals(listOf("items/a", "items/b", "items/c"), other.paths)
        other.server(doc("c", 3, "changed"))
        assertEquals(listOf(FULL, FULL, CHANGES), other.kinds)
    }

    // Read from SDK 26.0.2 none of these can happen, so the lists are put in place of the SDK's own. An app may run
    // another version, and a frame built from such a list would be refused by the decoder, failing the listener.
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
            return listener.kinds
        }
        // Left alone, and with an equal list put in its place, the snapshot is a changes frame.
        assertEquals(listOf(FULL, CHANGES), kindsWith { null })
        assertEquals(
            listOf(FULL, CHANGES),
            kindsWith { listOf(change(changed, DocumentChange.Type.MODIFIED, 1, 1)) },
        )
        // A carried document that is pending, or from the cache, in a snapshot that is neither.
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { listOf(change(changed, DocumentChange.Type.MODIFIED, 1, 1, pending = true)) },
        )
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { listOf(change(changed, DocumentChange.Type.MODIFIED, 1, 1, fromCache = true)) },
        )
        // Changes that don't add up to the result's size: three documents, one more added, still three.
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { it.documentChanges + change(doc("x", 0), DocumentChange.Type.ADDED, -1, 0) },
        )
        assertEquals(
            listOf(FULL, FULL),
            kindsWith { it.documentChanges + change(doc("c", 3), DocumentChange.Type.REMOVED, 2, -1) },
        )
        // A change that comes from nowhere and goes nowhere, in a list whose counts would otherwise add up.
        assertEquals(
            listOf(FULL, FULL),
            kindsWith {
                it.documentChanges + change(doc("x", 0), DocumentChange.Type.MODIFIED, -1, -1) +
                    change(doc("c", 3), DocumentChange.Type.REMOVED, 2, -1)
            },
        )
    }

    @Test
    fun fullFramesModeIsTodaysBytesWhateverHappens() {
        val listener = Listener(PeerlessListeners.FRAMES_FULL)
        listener.server(doc("a", 1), doc("b", 2), doc("c", 3))
        listener.server(doc("b", 2, "changed"))
        listener.local(doc("c", 3, "written here", pending = true))
        listener.server(gone("a"))
        // Most of the result at once, again and again: nothing is asked of the SDK and nothing is counted.
        repeat(4) { listener.server(doc("b", 2, "all $it"), doc("c", 3, "all $it")) }
        assertEquals(8, listener.sink.frames.size)
        assertEquals(0, listener.encoder.sent)
        assertEquals(0 to 0, listener.backOff)
        assertEquals(List(8) { false }, listener.asked)
        assertEquals(listOf("items/b", "items/c"), listener.paths)
        for (frame in listener.sink.frames) {
            assertEquals("50 4C 53 46 01 00 01 00", frame.take(8).joinToString(" ") { "%02X".format(it) })
        }
    }

    // ---- The SDK side. ----

    private var version = 0L

    // The fields go through the SDK's own conversion of what an app writes, as a set() would.
    private fun doc(id: String, rank: Long, text: String = "v", pending: Boolean = false): MutableDocument {
        val fields = READER.parseSetData(mapOf("rank" to rank, "text" to text)).data
        val document = MutableDocument.newFoundDocument(
            DocumentKey.fromPathString("items/$id"), SnapshotVersion(Timestamp(++version, 0)), fields,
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

    // getDocumentChanges() keeps the list it built; this puts another where it keeps it.
    private fun replaceChanges(snapshot: QuerySnapshot, changes: List<DocumentChange>) {
        CACHED_CHANGES.set(snapshot, changes)
        CACHED_CHANGES_STATE.set(snapshot, MetadataChanges.EXCLUDE)
        assertEquals(changes, snapshot.documentChanges)
    }

    private fun gone(id: String): MutableDocument =
        MutableDocument.newNoDocument(DocumentKey.fromPathString("items/$id"), SnapshotVersion(Timestamp(++version, 0)))

    /**
     * In place of a view's changes, so the SDK can't build the snapshot's change list, and counting how often it tried:
     * getDocumentChanges() walks the view's changes each time it is called until it succeeds.
     */
    private class Unreadable : AbstractList<DocumentViewChange>() {
        var reads = 0

        override val size: Int
            get() {
                reads++
                throw IllegalStateException("the view's changes can't be read")
            }

        override fun get(index: Int): DocumentViewChange = throw IllegalStateException("no change $index")

        fun inPlaceOfChanges(view: ViewSnapshot) = ViewSnapshot(
            view.query, view.documents, view.oldDocuments, this, view.isFromCache, view.mutatedKeys,
            view.didSyncStateChange(), view.excludesMetadataChanges(), view.hasCachedResults(),
        )
    }

    /**
     * One query listener: the SDK's view on one side, the encoder and what .NET would hold on the other. With
     * [direct], frames arrive in the encoder's direct buffer, whose replacement a test can make fail. With [timed],
     * it is the listener the benchmark registers, whose frames come with their timings.
     */
    private class Listener(
        private val frames: Int, limit: Long? = null, direct: Boolean = false, timed: Boolean = false,
    ) {
        val sink = ArraySink(direct, timed)
        var failDirect = false
        val encoder = object : PeerlessListeners.Encoder(
            sink, if (direct) PeerlessListeners.DELIVERY_DIRECT_BUFFER else PeerlessListeners.DELIVERY_BYTE_ARRAY,
            timed, frames,
        ) {
            override fun allocateDirect(capacity: Int): ByteBuffer {
                if (failDirect) throw OutOfMemoryError("direct")
                return super.allocateDirect(capacity)
            }
        }

        /** The encoder's quiet snapshots still to come, and how many the last large list asked for. */
        val backOff get() = encoder.quiet to encoder.backoff

        /**
         * For each callback, whether the encoder asked the SDK for the snapshot's change list, which a QuerySnapshot
         * keeps once it has built it. Read before anything here asks for the list itself. It can't tell for a list
         * the SDK failed to build, or one a test put there beforehand.
         */
        val asked = mutableListOf<Boolean>()

        /** Kind, sequence, changes and carried paths of each frame sent. */
        val kinds = mutableListOf<Int>()
        val sequences = mutableListOf<Int>()
        var lastChanges = emptyList<Change>()
        var lastCarried = emptyList<String>()
        lateinit var lastSnapshot: QuerySnapshot

        /** The result as a decoder that applied every frame so far holds it: each document's path and fields. */
        private var held = listOf<Pair<String, Map<String, Any>>>()
        val paths get() = held.map { it.first }

        private val query = CoreQuery.atPath(ResourcePath.fromString("items"))
            .orderBy(OrderBy.getInstance(OrderBy.Direction.ASCENDING, FieldPath.fromSingleSegment("rank")))
            .let { if (limit == null) it else it.limitToFirst(limit) }
        private val view = View(query, DocumentKey.emptyKeySet())
        private var synced = DocumentKey.emptyKeySet()

        /** Documents as the server reports them, on a target that is current: the snapshot is from the server. */
        fun server(vararg documents: MutableDocument) = apply(documents, current = true)

        /** As [server], with the test making the QuerySnapshot the listener is called with. */
        fun server(vararg documents: MutableDocument, snapshot: (ViewSnapshot) -> QuerySnapshot) =
            apply(documents, current = true, snapshot)

        /** Documents read from the cache before the server has answered. */
        fun cache(vararg documents: MutableDocument) = apply(documents, current = false)

        /** A write made on this device: no word from the server. */
        fun local(vararg documents: MutableDocument) = apply(documents, current = null)

        private fun apply(
            documents: Array<out MutableDocument>, current: Boolean?,
            querySnapshot: (ViewSnapshot) -> QuerySnapshot = ::querySnapshot,
        ) {
            var changed = DocumentCollections.emptyDocumentMap()
            for (document in documents) changed = changed.insert(document.key, document)
            val target = if (current == null) null else targetChange(documents, current)
            val snapshot = view.applyChanges(view.computeDocChanges(changed), target).snapshot
            assertNotNull("the view raised no snapshot", snapshot)
            onEvent(querySnapshot(snapshot!!))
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

        // The query listener's callback: the encoder's own, which is all that PeerlessListeners' listener calls.
        private fun onEvent(snapshot: QuerySnapshot) {
            val base = held
            val framesBefore = sink.frames.size
            val errorsBefore = sink.errors.size
            encoder.onQueryEvent(snapshot, null)
            asked.add(CACHED_CHANGES.get(snapshot) != null)
            lastSnapshot = snapshot
            if (sink.frames.size == framesBefore) {
                // The snapshot failed to encode: .NET was told, and holds what it held.
                assertEquals("a callback that sent no frame reports one error", errorsBefore + 1, sink.errors.size)
                return
            }
            assertEquals("frames sent by one callback", framesBefore + 1, sink.frames.size)
            assertEquals("errors from a callback that sent its frame", errorsBefore, sink.errors.size)

            val frame = Frame(sink.frames.last())
            val fromCache = snapshot.metadata.isFromCache
            val result = snapshot.documents.map { it.reference.path to it.data!! }

            if (frames == PeerlessListeners.FRAMES_FULL) {
                assertArrayEquals(fullFrame(snapshot, sequence = null), frame.bytes)
                held = result
                return
            }

            val sequence = kinds.size
            assertEquals("minor version", FrameWriter.MINOR_CHANGES.toInt(), frame.minor)
            kinds.add(frame.kind)
            if (frame.kind == FULL) {
                // Today's frame but for the minor version, then the sequence.
                assertArrayEquals(fullFrame(snapshot, sequence), frame.bytes)
                sequences.add(sequence)
                lastChanges = emptyList()
                lastCarried = emptyList()
                held = result
                return
            }

            assertEquals("kind", CHANGES, frame.kind)
            assertEquals(listOf(1, 2, 3), frame.sections.map { it.first })
            assertFalse("a changes frame over pending writes", snapshot.metadata.hasPendingWrites())
            assertArrayEquals(byteArrayOf(if (fromCache) 1 else 0), frame.section(1))

            // Section 3, applied to what the frames before left.
            val reader = Reader(frame.section(3))
            sequences.add(reader.int())
            assertEquals("sequence", sequence, sequences.last())
            assertEquals("base count", base.size, reader.varint())
            val newCount = reader.varint()
            assertEquals("new count", result.size, newCount)
            val changes = List(reader.varint()) { Change(reader.byte(), reader.varint() - 1, reader.varint() - 1) }
            assertTrue("bytes after the last change", reader.atEnd())
            assertTrue(changes.size <= FrameWriter.MAX_CHANGES)

            // The documents the frame carries, in change order. Their content is the SDK's for that change.
            val carried = snapshot.documentChanges.filter { it.newIndex >= 0 }.map { it.document }
            val documents = FrameWriter()
            documents.writeVarint(carried.size)
            for (document in carried) {
                documents.writeDocument(document.reference.path, true, fromCache, false, document.data)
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
                    val document = carried[next++]
                    if (taken != null) assertEquals("a modified document's path", taken.first, document.reference.path)
                    work.add(change.newIndex, document.reference.path to document.data)
                }
            }
            assertEquals("carried documents consumed", carried.size, next)
            // Kept documents are the ones the base held; they must still be what the SDK says the result is.
            assertEquals(result, work)
            // And the frame's one metadata stands for every document of the result.
            for (document in snapshot.documents) {
                assertFalse(document.metadata.hasPendingWrites())
                assertEquals(fromCache, document.metadata.isFromCache)
            }
            lastChanges = changes
            lastCarried = carried.map { it.reference.path }
            held = work
        }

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
        private var buffer: ByteBuffer? = null

        /** Run once the next frame has been read, where .NET's callback for it would run. */
        var duringNextFrame: (() -> Unit)? = null

        override fun onBuffer(buffer: ByteBuffer) {
            if (!direct) throw AssertionError("byte-array delivery handed over a buffer")
            this.buffer = buffer
        }

        override fun onFrame(frame: Any?, length: Int) {
            if (timed) throw AssertionError("a timed listener sent an untimed frame")
            received(frame, length)
        }

        override fun onTimedFrame(
            frame: Any?, length: Int, startNanos: Long, startCpuNanos: Long, encodeNanos: Long, encodeCpuNanos: Long,
        ) {
            if (!timed) throw AssertionError("an untimed listener sent a timed frame")
            received(frame, length)
        }

        private fun received(frame: Any?, length: Int) {
            if (direct) {
                assertEquals("direct delivery passes no array", null, frame)
                frames.add(ByteArray(length).also { buffer!!.duplicate().apply { clear() }.get(it) })
            } else {
                frames.add((frame as ByteArray).copyOf(length))
            }
            duringNextFrame?.also { duringNextFrame = null }?.invoke()
        }

        /** Error codes reported, once a test has said it expects some. */
        val errors = mutableListOf<Int>()
        var expectErrors = false

        override fun onError(code: Int, message: String, cause: Throwable?, causeType: String?, codeName: String?) {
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

        // An instance without running a constructor: building a real one needs an Android context and a Firebase
        // app, and nothing read here (paths, metadata, integer and string fields) asks the instance anything.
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

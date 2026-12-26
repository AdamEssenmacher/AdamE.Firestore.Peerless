package com.adame.firestore.peerless

import com.google.firebase.Timestamp
import com.google.firebase.firestore.FirebaseFirestore
import com.google.firebase.firestore.RecordingDocument
import com.google.firebase.firestore.RecordingQuery
import com.google.firebase.firestore.UserDataReader
import com.google.firebase.firestore.core.View
import com.google.firebase.firestore.model.DatabaseId
import com.google.firebase.firestore.model.DocumentCollections
import com.google.firebase.firestore.model.DocumentKey
import com.google.firebase.firestore.model.FieldPath
import com.google.firebase.firestore.model.MutableDocument
import com.google.firebase.firestore.model.ObjectValue
import com.google.firebase.firestore.model.ResourcePath
import com.google.firebase.firestore.model.SnapshotVersion
import com.google.firebase.firestore.model.Values
import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertSame
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test
import java.nio.ByteBuffer
import com.google.firebase.firestore.core.Query as CoreQuery

/**
 * The SDK asserts its own invariants while a snapshot is read, and reports a broken one as an AssertionError: an
 * Error, not a RuntimeException. Out of a listener's callback it would end the app, so it has to reach .NET as any
 * other encoding failure does. The assertion here is the SDK's own, from getData() on a value it can't convert.
 */
class SdkAssertionTest {
    @Test
    fun aDocumentListenerReportsAnAssertionOfTheSdk() {
        val document = RecordingDocument(DocumentKey.fromPathString("items/a"), FIRESTORE)
        val sink = Sink()
        PeerlessListeners.listen(document, sink, PeerlessListeners.DELIVERY_BYTE_ARRAY, false, false)

        document.raise(unreadable("a"))
        sink.assertOneAssertionReported()
        assertEquals(0, sink.frames.size)

        // .NET has stopped the listener by now. If a snapshot did follow, nothing of the failed one would be in it.
        document.raise(doc("a", "readable"))
        val fresh = FrameWriter().apply {
            writeHeader(FrameWriter.KIND_DOCUMENT)
            writeMetadataSection(false, false)
            beginSection(FrameWriter.SECTION_DOCUMENTS)
            writeVarint(1)
            writeDocument("items/a", true, false, false, mapOf("text" to "readable"))
            endSection()
        }
        assertArrayEquals(fresh.toByteArray(), sink.frames.single())
        assertEquals(1, sink.errors.size)
    }

    @Test
    fun aQueryListenerReportsAnAssertionOfTheSdkInEveryFramesMode() {
        val modes = listOf(
            PeerlessListeners.FRAMES_FULL, PeerlessListeners.FRAMES_CHANGES, PeerlessListeners.FRAMES_CHANGES_ALWAYS,
        )
        for (frames in modes) {
            val core = CoreQuery.atPath(ResourcePath.fromString("items"))
            val query = RecordingQuery(core, FIRESTORE)
            val view = View(core, DocumentKey.emptyKeySet())
            val sink = Sink()
            PeerlessListeners.listen(query, sink, PeerlessListeners.DELIVERY_BYTE_ARRAY, false, false, frames)
            fun raise(vararg documents: MutableDocument) {
                var changed = DocumentCollections.emptyDocumentMap()
                for (document in documents) changed = changed.insert(document.key, document)
                query.raise(checkNotNull(view.applyChanges(view.computeDocChanges(changed)).snapshot))
            }
            fun kinds() = sink.frames.map { it[6] }

            raise(doc("a", "one"), doc("b", "two"), doc("c", "three"))
            assertEquals("frames $frames", listOf(FrameWriter.KIND_QUERY), kinds())

            // One document of three: in a changes mode this is the encoding of a changes-only frame, whose list the
            // SDK builds without looking at the fields, so the full frame isn't what fails.
            raise(unreadable("b"))
            sink.assertOneAssertionReported()
            assertEquals("frames $frames", 1, sink.frames.size)

            // As after any snapshot that failed to encode, the next one is sent in full.
            raise(doc("b", "readable"))
            assertEquals("frames $frames", listOf(FrameWriter.KIND_QUERY, FrameWriter.KIND_QUERY), kinds())
            assertEquals(1, sink.errors.size)
        }
    }

    // Only reading and encoding a snapshot are guarded. What .NET's callback throws is the app's own and must not be
    // taken for an encoding failure.
    @Test
    fun anAssertionErrorOutOfTheSinkIsNotCaught() {
        val thrown = AssertionError("the app's own")
        val document = RecordingDocument(DocumentKey.fromPathString("items/a"), FIRESTORE)
        val documentSink = Sink(thrown)
        PeerlessListeners.listen(document, documentSink, PeerlessListeners.DELIVERY_BYTE_ARRAY, false, false)
        assertSame(thrown, assertThrows(AssertionError::class.java) { document.raise(doc("a", "readable")) })
        assertEquals(0, documentSink.errors.size)

        val core = CoreQuery.atPath(ResourcePath.fromString("items"))
        val query = RecordingQuery(core, FIRESTORE)
        val querySink = Sink(thrown)
        PeerlessListeners.listen(query, querySink, PeerlessListeners.DELIVERY_BYTE_ARRAY, false, false)
        val view = View(core, DocumentKey.emptyKeySet())
        val a = doc("a", "readable")
        val changes = view.computeDocChanges(DocumentCollections.emptyDocumentMap().insert(a.key, a))
        val snapshot = checkNotNull(view.applyChanges(changes).snapshot)
        assertSame(thrown, assertThrows(AssertionError::class.java) { query.raise(snapshot) })
        assertEquals(0, querySink.errors.size)
    }

    private class Failure(val code: Int, val message: String, val cause: Throwable?, val type: String?, val name: String?)

    private class Sink(private val thrownForAFrame: Throwable? = null) : FrameSink {
        val frames = mutableListOf<ByteArray>()
        val errors = mutableListOf<Failure>()

        override fun onBuffer(buffer: ByteBuffer) = throw IllegalStateException("byte-array delivery handed over a buffer")

        override fun onFrame(frame: Any?, length: Int) {
            thrownForAFrame?.let { throw it }
            frames.add((frame as ByteArray).copyOf(length))
        }

        override fun onTimedFrame(
            frame: Any?, length: Int, startNanos: Long, startCpuNanos: Long, encodeNanos: Long, encodeCpuNanos: Long,
        ) = throw IllegalStateException("an untimed listener sent a timed frame")

        override fun onError(code: Int, message: String, cause: Throwable?, causeType: String?, codeName: String?) {
            errors.add(Failure(code, message, cause, causeType, codeName))
        }

        fun assertOneAssertionReported() {
            val failure = errors.single()
            assertEquals(PeerlessListeners.ERROR_ENCODING_FAILED, failure.code)
            assertTrue("the cause is ${failure.cause}", failure.cause is AssertionError)
            // The SDK's own, thrown where it converts a value, and not one of this test's.
            assertTrue(failure.cause!!.stackTrace.any { it.className.endsWith(".UserDataWriter") })
            assertEquals("AssertionError: ${failure.cause.message}", failure.message)
            assertEquals("java.lang.AssertionError", failure.type)
            assertEquals(null, failure.name)
        }
    }

    private companion object {
        // An instance without running a constructor, as in EncodeQueryTest: nothing read here asks it anything.
        val FIRESTORE: FirebaseFirestore = run {
            val unsafeClass = Class.forName("sun.misc.Unsafe")
            val unsafe = unsafeClass.getDeclaredField("theUnsafe").apply { isAccessible = true }.get(null)
            unsafeClass.getMethod("allocateInstance", Class::class.java)
                .invoke(unsafe, FirebaseFirestore::class.java) as FirebaseFirestore
        }

        val READER = UserDataReader(DatabaseId.forProject("peerless-tests"))

        var version = 0L

        fun doc(id: String, text: String): MutableDocument = found(id, READER.parseSetData(mapOf("text" to text)).data)

        // A document with a value the SDK has no Java type for: the marker it sorts after every other value. Its sync
        // engine takes it like any other, and getData() asserts that there is no such value. Firestore doesn't store
        // this one; it stands for what a server might send that this SDK version doesn't know. Protobuf is on the
        // tests' runtime classpath only, so its classes can't be named here.
        fun unreadable(id: String): MutableDocument {
            val fields = READER.parseSetData(mapOf("text" to "v")).data
            val value = Values::class.java.getField("MAX_VALUE").get(null)
            ObjectValue::class.java
                .getMethod("set", FieldPath::class.java, Class.forName("com.google.firestore.v1.Value"))
                .invoke(fields, FieldPath.fromSingleSegment("unknown"), value)
            return found(id, fields)
        }

        private fun found(id: String, fields: ObjectValue): MutableDocument = MutableDocument.newFoundDocument(
            DocumentKey.fromPathString("items/$id"), SnapshotVersion(Timestamp(++version, 0)), fields,
        )
    }
}

package com.adame.firestore.peerless

import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotSame
import org.junit.Assert.assertNull
import org.junit.Assert.assertSame
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test
import java.nio.ByteBuffer

/** The direct buffer's life across frames, seen as .NET sees it: through the last buffer passed to onBuffer. */
class EncoderTest {
    private class Sink : FrameSink {
        val buffers = mutableListOf<ByteBuffer>()
        val frames = mutableListOf<ByteArray>()
        val errors = mutableListOf<Pair<Int, Throwable?>>()

        /** Run once the next frame has been read, where .NET's callback for it would run. */
        var duringNextFrame: (() -> Unit)? = null

        override fun onBuffer(buffer: ByteBuffer) {
            assertTrue("not a direct buffer", buffer.isDirect)
            buffers.add(buffer)
        }

        override fun onFrame(frame: Any?, length: Int) {
            assertNull("direct delivery passes no array", frame)
            // .NET reads from the buffer's address, whatever its position and limit.
            val view = buffers.last().duplicate().apply { clear() }
            frames.add(ByteArray(length).also { view.get(it) })
            duringNextFrame?.also { duringNextFrame = null }?.invoke()
        }

        override fun onTimedFrame(
            frame: Any?, length: Int, startNanos: Long, startCpuNanos: Long, encodeNanos: Long, encodeCpuNanos: Long,
        ) = throw AssertionError("an untimed listener sent a timed frame")

        override fun onError(code: Int, message: String, cause: Throwable?, causeType: String?, codeName: String?) {
            errors.add(code to cause)
        }
    }

    private class FailingEncoder(val sink: Sink, frames: Int = PeerlessListeners.FRAMES_FULL) :
        PeerlessListeners.Encoder(sink, PeerlessListeners.DELIVERY_DIRECT_BUFFER, false, frames, false) {
        var failWriter = false
        var failDirect = false

        override fun shrinkWriter(capacity: Int) {
            if (failWriter) throw OutOfMemoryError("writer")
            super.shrinkWriter(capacity)
        }

        override fun allocateDirect(capacity: Int): ByteBuffer {
            if (failDirect) throw OutOfMemoryError("direct")
            return super.allocateDirect(capacity)
        }
    }

    private val sink = Sink()
    private val encoder = FailingEncoder(sink)
    private var sent = 0

    // Each frame has its own content, so a frame read from a stale buffer can't pass for the current one.
    private fun send(size: Int) = send(size, encoder)

    private fun send(size: Int, encoder: FailingEncoder) {
        val sink = encoder.sink
        encoder.writer.reset()
        encoder.writer.writeString(('a' + sent++ % 26).toString().repeat(size))
        val expected = encoder.writer.toByteArray()
        val before = sink.frames.size
        encoder.deliver(0, 0)
        assertEquals("frames delivered", before + 1, sink.frames.size)
        assertArrayEquals(expected, sink.frames.last())
    }

    private fun sendSmall(count: Int) = repeat(count) { send(500) }

    // ---- Changes mode. A QuerySnapshot can't be built here, so the tests stand in for encodeQuery: they fill the
    // writer themselves and say what the frame is through noteEncoded, as encodeQuery does. ----

    private val changes = FailingEncoder(Sink(), PeerlessListeners.FRAMES_CHANGES)

    // A frame of `size` bytes or so whose result has `count` documents.
    private fun sendFull(size: Int, count: Int = 3, encoder: FailingEncoder = changes) {
        encoder.noteEncoded(count, false)
        send(size, encoder)
    }

    private fun sendChanges(size: Int, count: Int = 3, encoder: FailingEncoder = changes) {
        encoder.noteEncoded(count, true)
        send(size, encoder)
    }

    @Test
    fun framesThatFitShareOneBuffer() {
        send(500)
        send(60_000)
        send(1)
        assertEquals(1, sink.buffers.size)
        assertEquals(64 * 1024, sink.buffers[0].capacity())
    }

    @Test
    fun aLargerFrameArrivesInALargerBuffer() {
        send(500)
        send(100_000)
        assertEquals(listOf(64 * 1024, 128 * 1024), sink.buffers.map { it.capacity() })
        send(3_000_000)
        assertEquals(4 * 1024 * 1024, sink.buffers.last().capacity())
        send(500)
        assertEquals(3, sink.buffers.size)
    }

    @Test
    fun bothBuffersShrinkAfterEightSmallFrames() {
        send(3_000_000)
        val large = sink.buffers.last()
        sendSmall(7)
        assertSame(large, sink.buffers.last())
        sendSmall(1)
        assertNotSame(large, sink.buffers.last())
        assertEquals(64 * 1024, sink.buffers.last().capacity())
        assertEquals(64 * 1024, encoder.writer.capacity())
        sendSmall(1) // from the replacement
        assertEquals(2, sink.buffers.size)
    }

    @Test
    fun aLargeFrameRestartsTheCount() {
        send(3_000_000)
        sendSmall(7)
        send(3_000_000)
        sendSmall(7)
        assertEquals(1, sink.buffers.size)
        sendSmall(1)
        assertEquals(2, sink.buffers.size)
    }

    @Test
    fun runningOutOfMemoryWhileShrinkingTheWriterKeepsTheListenerGoing() = shrinkFails { encoder.failWriter = it }

    @Test
    fun runningOutOfMemoryWhileShrinkingTheDirectBufferKeepsTheListenerGoing() = shrinkFails { encoder.failDirect = it }

    private fun shrinkFails(fail: (Boolean) -> Unit) {
        send(3_000_000)
        val large = sink.buffers.last()
        fail(true)
        sendSmall(8) // the eighth tries to shrink; its frame has already arrived
        // Even a large frame still fits: nothing usable was given up for a buffer that couldn't be allocated.
        send(3_000_000)
        assertSame(large, sink.buffers.last())
        assertEquals(emptyList<Any>(), sink.errors)

        fail(false)
        sendSmall(8)
        assertEquals(64 * 1024, sink.buffers.last().capacity())
        assertEquals(64 * 1024, encoder.writer.capacity())
        sendSmall(1)
    }

    @Test
    fun runningOutOfMemoryForALargerFrameReportsAnEncodingFailure() {
        send(500)
        encoder.failDirect = true
        encoder.writer.reset()
        encoder.writer.writeString("x".repeat(100_000))
        encoder.deliver(0, 0)
        assertEquals(1, sink.frames.size)
        assertEquals(PeerlessListeners.ERROR_ENCODING_FAILED, sink.errors.single().first)
        assertTrue(sink.errors.single().second is OutOfMemoryError)
    }

    @Test
    fun aSnapshotCanOnlyBuildOnAFrameThatWasSent() {
        assertFalse("before any frame", changes.takeBase())
        sendFull(500)
        assertTrue("after a frame", changes.takeBase())
        // Taking it clears it: a callback that then sends nothing leaves the next one without a base.
        assertFalse("after a callback that sent nothing", changes.takeBase())

        sendChanges(500)
        assertTrue("after a changes frame", changes.takeBase())
        changes.encodingFailed(IllegalStateException("the snapshot didn't encode"))
        assertFalse("after a snapshot that failed to encode", changes.takeBase())

        sendFull(500)
        assertTrue(changes.takeBase())
        changes.failDirect = true
        changes.writer.reset()
        changes.writer.writeString("x".repeat(100_000))
        changes.noteEncoded(3, false)
        changes.deliver(0, 0)
        assertEquals(3, changes.sink.frames.size)
        assertEquals(2, changes.sink.errors.size)
        assertFalse("after a buffer that couldn't be allocated", changes.takeBase())

        changes.failDirect = false
        sendFull(100_000)
        assertTrue("after the next frame that is sent", changes.takeBase())
    }

    @Test
    fun byteArrayDeliveryCountsItsFramesAndKeepsABaseToo() {
        val arrays = ArraySink()
        val encoder = PeerlessListeners.Encoder(
            arrays, PeerlessListeners.DELIVERY_BYTE_ARRAY, false, PeerlessListeners.FRAMES_CHANGES, false,
        )
        encoder.writer.writeString("abc")
        encoder.noteEncoded(1, false)
        encoder.deliver(0, 0)
        assertEquals(1, arrays.frames.size)
        assertTrue(encoder.takeBase())
        assertEquals(1, encoder.sent)
    }

    @Test
    fun everyDeliveredFrameIsCountedAndOnlyThose() {
        assertEquals(0, changes.sent)
        sendFull(500)
        assertEquals(1, changes.sent)
        sendChanges(500)
        sendChanges(500)
        sendFull(500)
        assertEquals(4, changes.sent)

        changes.encodingFailed(IllegalStateException("the snapshot didn't encode"))
        changes.failDirect = true
        changes.writer.reset()
        changes.writer.writeString("x".repeat(100_000))
        changes.noteEncoded(3, false)
        changes.deliver(0, 0)
        assertEquals("a frame that wasn't delivered has no sequence", 4, changes.sent)

        changes.failDirect = false
        sendFull(500)
        assertEquals(5, changes.sent)
    }

    @Test
    fun theBaseIsTheFrameLastSentNotTheOneLastEncoded() {
        sendFull(500, count = 5)
        assertEquals(5, changes.baseCount)

        sendFull(500, count = 7)
        assertEquals(7, changes.baseCount)

        sendChanges(500, count = 6)
        assertEquals(6, changes.baseCount)

        // Encoded but never delivered: .NET still holds the six-document result.
        changes.noteEncoded(9, false)
        assertEquals(6, changes.baseCount)
        changes.encodingFailed(IllegalStateException("the snapshot didn't encode"))
        assertEquals(6, changes.baseCount)

        sendFull(500, count = 0)
        assertEquals(0, changes.baseCount)
    }

    @Test
    fun aFullFramesEncoderKeepsNoBaseAndNoCount() {
        send(500)
        send(500)
        assertFalse(encoder.takeBase())
        assertEquals(0, encoder.sent)
        assertEquals(0, encoder.baseCount)

        // The three-argument constructor is full frames too.
        val plain = PeerlessListeners.Encoder(Sink(), PeerlessListeners.DELIVERY_DIRECT_BUFFER, false)
        plain.writer.writeString("abc")
        plain.deliver(0, 0)
        assertFalse(plain.takeBase())
        assertEquals(0, plain.sent)
    }

    // .NET's callback for a frame can bring the next snapshot through the same encoder before the sink returns. By
    // then the frame being delivered must already be the base, with its sequence taken, and what the outer delivery
    // does once the sink returns must be about its own frame, not the one that went through in between.
    @Test
    fun aSnapshotDeliveredFromInsideTheSinkBuildsOnTheFrameBeingDelivered() {
        sendFull(3_000_000)
        repeat(7) { sendFull(500) }
        val large = changes.sink.buffers.last()
        var usableInside: Boolean? = null
        var sentInside = -1
        var baseInside = -1
        changes.sink.duringNextFrame = {
            usableInside = changes.takeBase()
            sentInside = changes.sent
            baseInside = changes.baseCount
            changes.writer.reset()
            changes.writer.writeString("n".repeat(300))
            changes.noteEncoded(6, true)
            changes.deliver(0, 0)
        }
        // The eighth small full frame in a row, so it is the one that shrinks the buffers.
        changes.writer.reset()
        changes.writer.writeString("o".repeat(500))
        val outer = changes.writer.toByteArray()
        changes.noteEncoded(5, false)
        changes.deliver(0, 0)

        assertEquals("the frame being delivered is a base", true, usableInside)
        assertEquals("its sequence is taken", 9, sentInside)
        assertEquals(5, baseInside)
        assertEquals(10, changes.sent)
        assertEquals("the base is the frame sent last", 6, changes.baseCount)
        assertTrue(changes.takeBase())
        assertEquals(10, changes.sink.frames.size)
        assertArrayEquals(outer, changes.sink.frames[8])
        assertEquals(302, changes.sink.frames[9].size)
        // The outer frame was full and small, whatever the frame inside it was.
        assertNotSame(large, changes.sink.buffers.last())
        assertEquals(64 * 1024, changes.sink.buffers.last().capacity())
        assertEquals(64 * 1024, changes.writer.capacity())
    }

    // The other way round: a changes frame doesn't start counting toward the shrink because a full frame went
    // through while it was being delivered.
    @Test
    fun aFullFrameDeliveredFromInsideAChangesFramesSinkIsCountedOnce() {
        sendFull(3_000_000)
        repeat(6) { sendFull(500) }
        changes.sink.duringNextFrame = {
            assertTrue(changes.takeBase())
            changes.writer.reset()
            changes.writer.writeString("n".repeat(500))
            changes.noteEncoded(3, false)
            changes.deliver(0, 0) // the seventh small full frame
        }
        changes.writer.reset()
        changes.writer.writeString("o".repeat(300))
        changes.noteEncoded(3, true)
        changes.deliver(0, 0)
        assertEquals(9, changes.sent)
        assertEquals("seven small full frames don't shrink the buffers", 1, changes.sink.buffers.size)
        sendFull(500)
        assertEquals("the eighth does", 2, changes.sink.buffers.size)
    }

    // A change list was costly enough to stop asking for a while when its entries and the documents it carries
    // together outnumber the result: for documents changed in place, when more than half of the result changed.
    @Test
    fun aChangeListIsLargeWhenItsEntriesAndCarriedDocumentsOutnumberTheResult() {
        class Row(val changes: Int, val carried: Int, val size: Int, val large: Boolean)
        val max = FrameWriter.MAX_STRUCTURAL_CHANGES
        val rows = listOf(
            Row(0, 0, 0, false), // nothing changed but where the result came from
            Row(0, 0, 1000, false),
            Row(1, 1, 1000, false),
            // Changed in place: exactly half is not large, one more is.
            Row(500, 500, 1000, false),
            Row(501, 501, 1000, true),
            Row(500, 500, 999, true),
            Row(1, 1, 2, false),
            Row(1, 1, 1, true),
            Row(2, 2, 4, false),
            Row(3, 3, 4, true),
            Row(750, 750, 1000, true),
            Row(1000, 1000, 1000, true),
            // Removals carry nothing, but the list itself was the cost: as many as the result keeps is not large.
            Row(3, 0, 5, false),
            Row(5, 0, 5, false),
            Row(6, 0, 5, true),
            Row(7, 0, 1, true),
            Row(1, 0, 1, false),
            Row(1, 0, 0, true), // a result emptied by removals
            Row(2, 0, 0, true),
            // A full limit query lists two changes (one out, one in) for every document it carries.
            Row(2, 1, 4, false),
            Row(2, 1, 3, false),
            Row(2, 1, 2, true),
            Row(4, 2, 6, false),
            Row(4, 2, 5, true),
            // A list this long is judged like any other, by the result it is a part of, as long as its entries are
            // of documents changed in place (the rows after this test's are for those that aren't).
            Row(max, 0, Int.MAX_VALUE, false),
            Row(max, max, Int.MAX_VALUE, false),
            Row(max + 1, 0, Int.MAX_VALUE, false),
            Row(max + 1, max + 1, Int.MAX_VALUE, false),
            Row(max + 1, max + 1, 2 * max + 2, false),
            Row(max + 1, max + 1, 2 * max + 1, true),
            Row(max + 1, 0, max + 1, false),
            Row(max + 1, 0, max, true),
            Row(max, max, 2 * max, false),
            Row(max, max, 2 * max - 1, true),
            // Counts near the top of an int don't overflow into the wrong answer.
            Row(max, Int.MAX_VALUE, Int.MAX_VALUE, true),
            Row(1, Int.MAX_VALUE, Int.MAX_VALUE, true),
            Row(1, Int.MAX_VALUE - 1, Int.MAX_VALUE, false),
            Row(Int.MAX_VALUE, Int.MAX_VALUE, Int.MAX_VALUE, true),
        )
        for (row in rows) {
            assertEquals(
                "${row.changes} changes carrying ${row.carried} of ${row.size}",
                row.large, PeerlessListeners.Encoder.large(row.changes, row.carried, row.size),
            )
        }
    }

    // A list with more removals, additions and moves than a decoder accepts was paid for and then not sent. It is
    // large by the rule above, and also when those changes are more than a quarter of the result: a full frame of a
    // result many times the list's length costs far more than asking again.
    @Test
    fun aListWithTooManyStructuralChangesIsAlsoLargeByItsShareOfTheResult() {
        class Row(val changes: Int, val carried: Int, val structural: Int, val size: Int, val large: Boolean)
        val max = FrameWriter.MAX_STRUCTURAL_CHANGES
        val rows = listOf(
            // As many as a decoder accepts: only the first rule counts, however small the result.
            Row(max, 0, max, 2 * max, false),
            Row(max, max, max, 2 * max, false),
            Row(max, max, max, 2 * max - 1, true),
            Row(max, 0, max, max + 1, false),
            // One more: a quarter of the result is not large, more than a quarter is.
            Row(max + 1, 0, max + 1, 4 * (max + 1), false),
            Row(max + 1, 0, max + 1, 4 * (max + 1) - 1, true),
            Row(max + 1, max + 1, max + 1, 4 * (max + 1), false),
            Row(max + 1, max + 1, max + 1, 4 * (max + 1) - 1, true),
            Row(max + 1, 0, max + 1, Int.MAX_VALUE, false),
            // Documents changed in place beside them still count by the first rule.
            Row(3 * max, 3 * max, max + 1, 6 * max, false),
            Row(3 * max, 3 * max, max + 1, 6 * max - 1, true),
            // Any number changed in place is no reason by itself.
            Row(4 * max, 4 * max, 0, 8 * max, false),
            // Counts near the top of an int don't overflow into the wrong answer.
            Row(Int.MAX_VALUE, 0, Int.MAX_VALUE, Int.MAX_VALUE, true),
            Row(Int.MAX_VALUE / 2, 0, Int.MAX_VALUE / 2, Int.MAX_VALUE, true),
            Row(Int.MAX_VALUE / 4, 0, Int.MAX_VALUE / 4, Int.MAX_VALUE, false),
        )
        for (row in rows) {
            assertEquals(
                "${row.changes} changes, ${row.structural} of them structural, carrying ${row.carried} of ${row.size}",
                row.large, PeerlessListeners.Encoder.large(row.changes, row.carried, row.structural, row.size),
            )
        }
    }

    // What the two sizes say before the SDK is asked for anything: a base or a result with nothing in it, a result
    // less than half or more than twice the size of the base, and one further from it than a decoder accepts changes.
    @Test
    fun theSizesOfTheBaseAndTheResultSayWhenToSendInFullWithoutAsking() {
        class Row(val base: Int, val size: Int, val full: Boolean)
        val max = FrameWriter.MAX_STRUCTURAL_CHANGES
        val rows = listOf(
            Row(0, 0, true),
            Row(0, 1, true),
            Row(1, 0, true),
            Row(1000, 0, true),
            Row(1, 1, false),
            Row(1, 2, false),
            Row(1, 3, true),
            Row(2, 1, false),
            Row(3, 1, true),
            Row(3, 2, false),
            Row(4, 2, false),
            Row(5, 2, true),
            Row(2, 4, false),
            Row(2, 5, true),
            Row(100, 50, false),
            Row(101, 50, true),
            Row(100, 49, true),
            Row(50, 100, false),
            Row(50, 101, true),
            // Neither halved nor doubled, but further apart than the structural changes a decoder accepts.
            Row(2000, 2000 + max, false),
            Row(2000, 2000 + max + 1, true),
            Row(3000, 3000 - max, false),
            Row(3000, 3000 - max - 1, true),
            Row(Int.MAX_VALUE, Int.MAX_VALUE, false),
            Row(Int.MAX_VALUE, Int.MAX_VALUE - max, false),
            Row(Int.MAX_VALUE - max - 1, Int.MAX_VALUE, true),
            // Sizes near the top of an int don't overflow into the wrong answer.
            Row(Int.MAX_VALUE / 2 + 1, Int.MAX_VALUE, true),
            Row(Int.MAX_VALUE, Int.MAX_VALUE / 2, true),
            Row(1, Int.MAX_VALUE, true),
            Row(Int.MAX_VALUE, 1, true),
        )
        for (row in rows) {
            assertEquals(
                "a result of ${row.size} after one of ${row.base}",
                row.full, PeerlessListeners.Encoder.sizesSayFull(row.base, row.size),
            )
        }
    }

    // After one more large list: 1, 2, 4, 8, 16, and 16 from then on.
    @Test
    fun theBackOffDoublesFromOneAndStopsAtSixteen() {
        assertEquals(16, PeerlessListeners.Encoder.MAX_BACKOFF)
        var backoff = 0
        val steps = List(8) { PeerlessListeners.Encoder.nextBackoff(backoff).also { backoff = it } }
        assertEquals(listOf(1, 2, 4, 8, 16, 16, 16, 16), steps)
        // Whatever it is given, it never answers more than the cap, and never less than one.
        for (given in 0..2 * PeerlessListeners.Encoder.MAX_BACKOFF) {
            val next = PeerlessListeners.Encoder.nextBackoff(given)
            assertTrue("after $given: $next", next in 1..PeerlessListeners.Encoder.MAX_BACKOFF)
        }
        assertEquals(16, PeerlessListeners.Encoder.nextBackoff(9))
    }

    // A changes frame is usually much smaller than its result's full frame, so a run of small ones doesn't show that
    // full frames have become small: the buffers stay sized for the full frame the listener may next need.
    @Test
    fun smallChangesFramesDoNotShrinkTheBuffers() {
        sendFull(3_000_000)
        val large = changes.sink.buffers.last()
        val capacity = changes.writer.capacity()
        repeat(3 * PeerlessListeners.Encoder.SHRINK_AFTER_FRAMES) { sendChanges(500) }
        assertSame(large, changes.sink.buffers.last())
        assertEquals(1, changes.sink.buffers.size)
        assertEquals(capacity, changes.writer.capacity())
        sendFull(3_000_000) // still fits
        assertEquals(1, changes.sink.buffers.size)
    }

    @Test
    fun smallFullFramesStillShrinkTheBuffersInChangesMode() {
        sendFull(3_000_000)
        val large = changes.sink.buffers.last()
        repeat(7) { sendFull(500) }
        assertSame(large, changes.sink.buffers.last())
        sendFull(500)
        assertNotSame(large, changes.sink.buffers.last())
        assertEquals(64 * 1024, changes.sink.buffers.last().capacity())
        assertEquals(64 * 1024, changes.writer.capacity())
        sendChanges(500) // from the replacement
        sendFull(500)
        assertEquals(2, changes.sink.buffers.size)
    }

    // Changes frames are left out of the count altogether: they neither add to a run of small full frames nor end it.
    @Test
    fun changesFramesBetweenSmallFullFramesNeitherCountNorRestartTheCount() {
        sendFull(3_000_000)
        repeat(4) { sendFull(500) }
        repeat(20) { sendChanges(500) }
        repeat(3) { sendFull(500) }
        assertEquals(1, changes.sink.buffers.size)
        sendChanges(500)
        assertEquals(1, changes.sink.buffers.size)
        sendFull(500) // the eighth small full frame
        assertEquals(2, changes.sink.buffers.size)
        assertEquals(64 * 1024, changes.writer.capacity())
    }

    @Test
    fun byteArrayDeliverySkipsTheShrinkForChangesFramesToo() {
        val arrays = ArraySink()
        val encoder = PeerlessListeners.Encoder(
            arrays, PeerlessListeners.DELIVERY_BYTE_ARRAY, false, PeerlessListeners.FRAMES_CHANGES, false,
        )
        fun deliver(size: Int, changes: Boolean) {
            encoder.writer.reset()
            encoder.writer.writeString("x".repeat(size))
            encoder.noteEncoded(3, changes)
            val expected = encoder.writer.toByteArray() // a shrink empties the writer
            encoder.deliver(0, 0)
            assertArrayEquals(expected, arrays.frames.last())
        }
        deliver(3_000_000, false)
        val capacity = encoder.writer.capacity()
        repeat(2 * PeerlessListeners.Encoder.SHRINK_AFTER_FRAMES) { deliver(500, true) }
        assertEquals(capacity, encoder.writer.capacity())
        repeat(PeerlessListeners.Encoder.SHRINK_AFTER_FRAMES) { deliver(500, false) }
        assertEquals(64 * 1024, encoder.writer.capacity())
        assertEquals(1 + 3 * PeerlessListeners.Encoder.SHRINK_AFTER_FRAMES, encoder.sent)
    }

    @Test
    fun byteArrayDeliveryKeepsTheOuterFramesKindAcrossANestedDeliveryToo() {
        val arrays = ArraySink()
        val encoder = PeerlessListeners.Encoder(
            arrays, PeerlessListeners.DELIVERY_BYTE_ARRAY, false, PeerlessListeners.FRAMES_CHANGES, false,
        )
        fun deliver(size: Int, changes: Boolean) {
            encoder.writer.reset()
            encoder.writer.writeString("x".repeat(size))
            encoder.noteEncoded(3, changes)
            encoder.deliver(0, 0)
        }
        deliver(3_000_000, false)
        val capacity = encoder.writer.capacity()
        repeat(PeerlessListeners.Encoder.SHRINK_AFTER_FRAMES - 1) { deliver(500, false) }
        assertEquals(capacity, encoder.writer.capacity())
        // The eighth small full frame, with a changes frame going through while .NET handles it.
        arrays.duringNextFrame = {
            assertTrue(encoder.takeBase())
            deliver(300, true)
        }
        deliver(500, false)
        assertEquals(10, arrays.frames.size)
        assertEquals(10, encoder.sent)
        assertEquals(64 * 1024, encoder.writer.capacity())
    }

    @Test
    fun anUnknownFramesValueIsRefusedBeforeAnythingIsRegistered() {
        for (frames in listOf(-1, 3, Int.MAX_VALUE)) {
            val refused = assertThrows(IllegalArgumentException::class.java) {
                PeerlessListeners.Encoder(Sink(), PeerlessListeners.DELIVERY_DIRECT_BUFFER, false, frames, false)
            }
            assertTrue(refused.message!!.contains(frames.toString()))
        }
        for (frames in listOf(
            PeerlessListeners.FRAMES_FULL, PeerlessListeners.FRAMES_CHANGES, PeerlessListeners.FRAMES_CHANGES_ALWAYS,
        )) {
            for (metadata in listOf(false, true)) {
                PeerlessListeners.Encoder(Sink(), PeerlessListeners.DELIVERY_DIRECT_BUFFER, false, frames, metadata)
            }
        }
        // The values .NET passes as ints.
        assertEquals(0, PeerlessListeners.FRAMES_FULL)
        assertEquals(1, PeerlessListeners.FRAMES_CHANGES)
        assertEquals(2, PeerlessListeners.FRAMES_CHANGES_ALWAYS)
        // Delivery is still checked as before.
        assertThrows(IllegalArgumentException::class.java) {
            PeerlessListeners.Encoder(Sink(), 2, false, PeerlessListeners.FRAMES_CHANGES, false)
        }
    }

    // Byte-array delivery: each frame arrives as its own array and no buffer is ever handed over.
    private class ArraySink : FrameSink {
        val frames = mutableListOf<ByteArray>()
        var duringNextFrame: (() -> Unit)? = null

        override fun onBuffer(buffer: ByteBuffer) = throw AssertionError("byte-array delivery handed over a buffer")

        override fun onFrame(frame: Any?, length: Int) {
            frames.add((frame as ByteArray).copyOf(length))
            duringNextFrame?.also { duringNextFrame = null }?.invoke()
        }

        override fun onTimedFrame(
            frame: Any?, length: Int, startNanos: Long, startCpuNanos: Long, encodeNanos: Long, encodeCpuNanos: Long,
        ) = throw AssertionError("an untimed listener sent a timed frame")

        override fun onError(code: Int, message: String, cause: Throwable?, causeType: String?, codeName: String?) =
            throw AssertionError("unexpected error $code: $message")
    }
}

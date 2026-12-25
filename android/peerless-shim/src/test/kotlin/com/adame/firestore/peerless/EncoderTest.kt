package com.adame.firestore.peerless

import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotSame
import org.junit.Assert.assertNull
import org.junit.Assert.assertSame
import org.junit.Assert.assertTrue
import org.junit.Test
import java.nio.ByteBuffer

/** The direct buffer's life across frames, seen as .NET sees it: through the last buffer passed to onBuffer. */
class EncoderTest {
    private class Sink : FrameSink {
        val buffers = mutableListOf<ByteBuffer>()
        val frames = mutableListOf<ByteArray>()
        val errors = mutableListOf<Pair<Int, Throwable?>>()

        override fun onBuffer(buffer: ByteBuffer) {
            assertTrue("not a direct buffer", buffer.isDirect)
            buffers.add(buffer)
        }

        override fun onFrame(frame: Any?, length: Int) {
            assertNull("direct delivery passes no array", frame)
            // .NET reads from the buffer's address, whatever its position and limit.
            val view = buffers.last().duplicate().apply { clear() }
            frames.add(ByteArray(length).also { view.get(it) })
        }

        override fun onTimedFrame(
            frame: Any?, length: Int, startNanos: Long, startCpuNanos: Long, encodeNanos: Long, encodeCpuNanos: Long,
        ) = throw AssertionError("an untimed listener sent a timed frame")

        override fun onError(code: Int, message: String, cause: Throwable?, causeType: String?, codeName: String?) {
            errors.add(code to cause)
        }
    }

    private class FailingEncoder(sink: FrameSink) :
        PeerlessListeners.Encoder(sink, PeerlessListeners.DELIVERY_DIRECT_BUFFER, false) {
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
    private fun send(size: Int) {
        encoder.writer.reset()
        encoder.writer.writeString(('a' + sent++ % 26).toString().repeat(size))
        val expected = encoder.writer.toByteArray()
        val before = sink.frames.size
        encoder.deliver(0, 0)
        assertEquals("frames delivered", before + 1, sink.frames.size)
        assertArrayEquals(expected, sink.frames.last())
    }

    private fun sendSmall(count: Int) = repeat(count) { send(500) }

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
}

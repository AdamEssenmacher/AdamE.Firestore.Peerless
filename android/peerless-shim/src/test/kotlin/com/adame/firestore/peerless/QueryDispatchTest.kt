package com.adame.firestore.peerless

import org.junit.Assert.assertEquals
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test

class QueryDispatchTest {
    @Test
    fun submissionBelongsToItsRunnableAndIsClearedEvenWhenTheCallbackFails() {
        val pending = mutableListOf<Runnable>()
        val dispatch = QueryDispatch { pending.add(it) }
        val observed = mutableListOf<Long>()
        val before = System.nanoTime()
        dispatch.execute { observed.add(QueryDispatch.startNanos()) }
        val between = System.nanoTime()
        dispatch.execute {
            observed.add(QueryDispatch.startNanos())
            throw IllegalArgumentException("test")
        }
        val after = System.nanoTime()
        assertThrows(IllegalStateException::class.java) { QueryDispatch.startNanos() }
        assertThrows(IllegalArgumentException::class.java) { pending[1].run() }
        assertThrows(IllegalStateException::class.java) { QueryDispatch.startNanos() }
        pending[0].run()
        assertTrue(observed[0] in between..after)
        assertTrue(observed[1] in before..between)
        assertThrows(IllegalStateException::class.java) { QueryDispatch.startNanos() }
    }

    @Test
    fun nestedDispatchRestoresThePreviousSubmission() {
        val direct = QueryDispatch { it.run() }
        direct.execute {
            val outer = QueryDispatch.startNanos()
            direct.execute { assertTrue(QueryDispatch.startNanos() >= outer) }
            assertEquals(outer, QueryDispatch.startNanos())
        }
    }
}

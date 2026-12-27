package com.adame.firestore.peerless

import com.google.firebase.firestore.Blob
import com.google.firebase.firestore.BsonObjectId
import com.google.firebase.firestore.BsonTimestamp
import com.google.firebase.firestore.Decimal128Value
import com.google.firebase.firestore.Int32Value
import com.google.firebase.firestore.MaxKey
import com.google.firebase.firestore.MinKey
import com.google.firebase.firestore.RegexValue
import org.junit.Assert.assertEquals
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test

class FrameWriterTest {
    @Test
    fun stringsAreUtf8WithLoneSurrogatesReplaced() {
        assertEquals(bytes(0x01, 0x61), encodeString("a"))
        assertEquals(bytes(0x02, 0xC3, 0xA9), encodeString("é"))
        assertEquals(bytes(0x03, 0xE2, 0x9C, 0x93), encodeString("✓"))
        assertEquals(bytes(0x04, 0xF0, 0x9F, 0x98, 0x80), encodeString("😀"))
        // A lone high surrogate, then a lone low surrogate: each becomes U+FFFD, matching .NET's Encoding.UTF8.
        assertEquals(bytes(0x07, 0xEF, 0xBF, 0xBD, 0xEF, 0xBF, 0xBD, 0x78), encodeString("\uDE00\uD83Dx"))
    }

    @Test
    fun varintsUseTheShortestForm() {
        assertEquals(bytes(0x00), encode { it.writeVarint(0) }.toList())
        assertEquals(bytes(0x7F), encode { it.writeVarint(127) }.toList())
        assertEquals(bytes(0x80, 0x01), encode { it.writeVarint(128) }.toList())
        assertEquals(bytes(0xFF, 0xFF, 0xFF, 0xFF, 0x07), encode { it.writeVarint(Int.MAX_VALUE) }.toList())
    }

    @Test
    fun theHeaderCarriesTheMinorVersionItIsGiven() {
        val plain = encode { it.writeHeader(FrameWriter.KIND_QUERY) }.toList()
        assertEquals(bytes(0x50, 0x4C, 0x53, 0x46, 0x01, 0x00, 0x01, 0x00), plain)
        assertEquals(plain, encode { it.writeHeader(FrameWriter.KIND_QUERY, FrameWriter.MINOR_VERSION) }.toList())
        assertEquals(
            bytes(0x50, 0x4C, 0x53, 0x46, 0x01, 0x01, 0x03, 0x00),
            encode { it.writeHeader(FrameWriter.KIND_QUERY_CHANGES, FrameWriter.MINOR_CHANGES) }.toList(),
        )
    }

    // A sequence past Int.MAX_VALUE is negative as an int, which a varint refuses: it is four fixed bytes.
    @Test
    fun aSequenceIsFourBytesWhateverItsValue() {
        fun section(sequence: Int) = encode { it.writeSequenceSection(sequence) }.toList()
        assertEquals(bytes(0x03, 0x04, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00), section(0))
        assertEquals(bytes(0x03, 0x04, 0x00, 0x00, 0x00, 0x78, 0x56, 0x34, 0x12), section(0x12345678))
        assertEquals(bytes(0x03, 0x04, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x80), section(Int.MIN_VALUE))
        assertEquals(bytes(0x03, 0x04, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0xFF, 0xFF), section(-1))
    }

    // The flags byte says whether the app is shown the snapshot: 0 when it is, bit 0x01 when it isn't.
    @Test
    fun aChangesPrefixIsTheSequenceTheFlagsThenThreeCounts() {
        assertEquals(
            bytes(0xFF, 0xFF, 0xFF, 0xFF, 0x00, 0x80, 0x01, 0x00, 0xE8, 0x07),
            encode { it.writeChangesPrefix(-1, false, 128, 0, 1000) }.toList(),
        )
        assertEquals(
            bytes(0xFF, 0xFF, 0xFF, 0xFF, 0x01, 0x80, 0x01, 0x00, 0xE8, 0x07),
            encode { it.writeChangesPrefix(-1, true, 128, 0, 1000) }.toList(),
        )
        assertEquals(
            bytes(0x02, 0x00, 0x00, 0x00, 0x01, 0x02, 0x02, 0x01),
            encode { it.writeChangesPrefix(2, true, 2, 2, 1) }.toList(),
        )
        assertEquals(0x01, FrameWriter.CHANGES_NOT_RAISED.toInt())
    }

    // Type 0 added, 1 modified, 2 removed; each index is stored plus one, with 0 for none.
    @Test
    fun aChangesTypeComesFromWhichIndexesItHas() {
        assertEquals(bytes(0x00, 0x00, 0x01), encode { it.writeChange(-1, 0) }.toList())
        assertEquals(bytes(0x00, 0x00, 0x80, 0x01), encode { it.writeChange(-1, 127) }.toList())
        assertEquals(bytes(0x02, 0x01, 0x00), encode { it.writeChange(0, -1) }.toList())
        assertEquals(bytes(0x02, 0x06, 0x00), encode { it.writeChange(5, -1) }.toList())
        assertEquals(bytes(0x01, 0x01, 0x01), encode { it.writeChange(0, 0) }.toList())
        assertEquals(bytes(0x01, 0x04, 0x02), encode { it.writeChange(3, 1) }.toList())
        // Any negative index is "none", not only the SDK's -1.
        assertEquals(bytes(0x00, 0x00, 0x03), encode { it.writeChange(Int.MIN_VALUE, 2) }.toList())
        assertEquals(bytes(0x02, 0x03, 0x00), encode { it.writeChange(2, -7) }.toList())
    }

    @Test
    fun aChangeWithNeitherIndexIsRefusedBeforeAnythingIsWritten() {
        val writer = FrameWriter()
        assertThrows(IllegalArgumentException::class.java) { writer.writeChange(-1, -1) }
        assertEquals(0, writer.length())
    }

    @Test
    fun integersAndDoublesKeepTheirKinds() {
        assertEquals(FrameWriter.TAG_INTEGER.toInt(), encode { it.writeValue(3L) }[0].toInt())
        assertEquals(FrameWriter.TAG_DOUBLE.toInt(), encode { it.writeValue(3.0) }[0].toInt())
    }

    @Test
    fun anUnrecognisedValueIsWrittenAsUnsupportedWithItsClassName() {
        val frame = encode { it.writeValue(7) } // java.lang.Integer: not something getData() returns.
        assertEquals(FrameWriter.TAG_UNSUPPORTED.toInt(), frame[0].toInt())
        assertEquals("java.lang.Integer", String(frame.copyOfRange(2, frame.size), Charsets.UTF_8))
    }

    // The types Firestore 27 added. The format has no tags for them, so they must not pass for a similar kind.
    @Test
    fun bsonValuesAreWrittenAsUnsupportedWithTheirClassNames() {
        val values = listOf(MinKey.instance(), MaxKey.instance(), RegexValue("a", "i"), Int32Value(7),
            BsonObjectId("507f191e810c19729de860ea"), BsonTimestamp(1, 2), Decimal128Value("1.5"))
        for (value in values) {
            val frame = encode { it.writeValue(value) }
            assertEquals(FrameWriter.TAG_UNSUPPORTED.toInt(), frame[0].toInt())
            assertEquals(value.javaClass.name, String(frame.copyOfRange(2, frame.size), Charsets.UTF_8))
        }
    }

    @Test
    fun onlyABlobWithoutABsonSubtypeIsWrittenAsBytes() {
        val plain = encode { it.writeValue(Blob.fromBytes(byteArrayOf(5, 6))) }
        assertEquals(bytes(FrameWriter.TAG_BYTES.toInt(), 2, 5, 6), plain.toList())
        val subtyped = encode { it.writeValue(Blob.createBsonBinary(128, byteArrayOf(5, 6))) }
        assertEquals(FrameWriter.TAG_UNSUPPORTED.toInt(), subtyped[0].toInt())
        assertEquals("com.google.firebase.firestore.Blob",
            String(subtyped.copyOfRange(2, subtyped.size), Charsets.UTF_8))
    }

    @Test
    fun theBufferGrowsPastItsInitialCapacity() {
        val writer = FrameWriter(64)
        val text = "x".repeat(100_000)
        writer.writeString(text)
        assertEquals(3 + 100_000, writer.length())
    }

    @Test
    fun growingPastTheCapThrowsInsteadOfOverflowing() {
        val writer = FrameWriter(64, 1_000)
        writer.writeString("x".repeat(900))
        assertThrows(FrameWriter.FrameTooLargeException::class.java) { writer.writeString("y".repeat(200)) }
    }

    @Test
    fun aStringTooLargeForAFrameIsRejectedBeforeItsLengthOverflows() {
        val writer = FrameWriter(64, 1_000)
        // 400 chars x 3 UTF-8 bytes is past the cap; the length is computed as a long, so it can't wrap.
        assertThrows(FrameWriter.FrameTooLargeException::class.java) { writer.writeString("✓".repeat(400)) }
        assertEquals(0, writer.length())
    }

    @Test
    fun aGrownBufferCanBeShrunkBetweenFrames() {
        val writer = FrameWriter(64)
        writer.writeString("x".repeat(3_000_000))
        val grown = writer.capacity()
        writer.reset()
        writer.shrinkTo(64 * 1024)
        assertEquals(64 * 1024, writer.capacity())
        assertEquals(0, writer.length())
        writer.writeString("still works")
        assertEquals(12, writer.length())
        assert(grown > 3_000_000)
    }

    @Test
    fun keysThatOnlyDifferInLoneSurrogatesFailTheFrameInsteadOfCollidingInIt() {
        val colliding = linkedMapOf<String, Any?>("\uD800a" to 1L, "\uDBFFa" to 2L) // both become "\uFFFDa"
        assertThrows(FrameWriter.KeyCollisionException::class.java) { FrameWriter().writeMapBody(colliding) }
    }

    @Test
    fun aLiteralReplacementCharacterKeyCollidesWithALoneSurrogateKey() {
        // "\uFFFDa" is a real key; "\uD800a" is written as the same bytes.
        val colliding = linkedMapOf<String, Any?>("\uFFFDa" to 1L, "\uD800a" to 2L)
        assertThrows(FrameWriter.KeyCollisionException::class.java) { FrameWriter().writeMapBody(colliding) }
    }

    @Test
    fun aCollisionInsideANestedMapFailsTheFrameToo() {
        val nested = linkedMapOf<String, Any?>("\uDC00x" to 1L, "\uDBFFx" to 2L)
        val outer = linkedMapOf<String, Any?>("fine" to 1L, "inner" to listOf(linkedMapOf<String, Any?>("deeper" to nested)))
        assertThrows(FrameWriter.KeyCollisionException::class.java) { FrameWriter().writeMapBody(outer) }
    }

    @Test
    fun aSingleLossyKeyOrOrdinaryKeysAreFine() {
        FrameWriter().writeMapBody(linkedMapOf<String, Any?>("\uD800a" to 1L, "b" to 2L))
        FrameWriter().writeMapBody(linkedMapOf<String, Any?>("😀" to 1L, "a" to 2L))
        assertEquals("\uFFFDa😀", FrameWriter.withLoneSurrogatesReplaced("\uDC00a😀"))
    }

    // The format counts a document's field values as depth 1 and refuses an array or map value at depth 100 or more; a
    // scalar may sit at any depth. Entered the way a snapshot is: through a document's fields.
    @Test
    fun depthLimitAsTheFormatCountsIt() {
        writeDocumentWithNesting(nested(99) { listOf(it) }) // innermost array at depth 99, its string at depth 100
        val refused = assertThrows(FrameWriter.NestingTooDeepException::class.java) {
            writeDocumentWithNesting(nested(100) { listOf(it) })
        }
        assertTrue(refused.message!!.contains("depth 100"))
        // Maps take their own path (refuseDeep, then the map body one level deeper), so check both edges for them too.
        writeDocumentWithNesting(nested(99) { linkedMapOf<String, Any?>("k" to it) })
        assertThrows(FrameWriter.NestingTooDeepException::class.java) {
            writeDocumentWithNesting(nested(100) { linkedMapOf<String, Any?>("k" to it) })
        }
    }

    @Test
    fun veryDeepDataIsRefusedInsteadOfOverflowingTheStack() {
        assertThrows(FrameWriter.NestingTooDeepException::class.java) {
            FrameWriter().writeValue(nested(100_000) { listOf(it) })
        }
    }

    private fun nested(containers: Int, wrap: (Any?) -> Any): Any {
        var value: Any = "leaf"
        repeat(containers) { value = wrap(value) }
        return value
    }

    private fun writeDocumentWithNesting(value: Any) {
        FrameWriter().writeDocument("c/d", true, false, false, linkedMapOf("field" to value))
    }

    private fun encodeString(value: String) = encode { it.writeString(value) }.toList()

    private fun encode(write: (FrameWriter) -> Unit): ByteArray = FrameWriter().also(write).toByteArray()

    private fun bytes(vararg values: Int) = values.map { it.toByte() }
}

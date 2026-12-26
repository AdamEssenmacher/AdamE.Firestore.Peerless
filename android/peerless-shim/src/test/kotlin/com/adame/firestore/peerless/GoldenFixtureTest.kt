package com.adame.firestore.peerless

import com.google.firebase.Timestamp
import com.google.firebase.firestore.Blob
import com.google.firebase.firestore.FieldValue
import com.google.firebase.firestore.GeoPoint
import org.junit.Assert.assertEquals
import org.junit.Test
import java.io.File
import java.security.MessageDigest

/**
 * The Java encoder must reproduce the golden frames in fixtures/wire byte for byte. The inputs mirror
 * fixtures/wire/README.md (and GoldenFixtures.cs), in the same key order.
 */
class GoldenFixtureTest {
    private val fixtures = File(
        System.getProperty("peerless.fixtures") ?: error("The peerless.fixtures system property is not set."),
    )

    @Test
    fun largeDocument() {
        val fields = linkedMapOf<String, Any?>()
        repeat(16381) { fields["k$it"] = null }
        fields["list"] = List(16384) { it % 2 != 0 }
        fields["text"] = "😀".repeat(4096)
        fields["blob"] = Blob.fromBytes(ByteArray(3360 * 256) { it.toByte() })

        val writer = FrameWriter(64)
        writer.writeHeader(FrameWriter.KIND_DOCUMENT)
        writer.writeMetadataSection(false, false)
        writer.beginSection(FrameWriter.SECTION_DOCUMENTS)
        writer.writeVarint(1)
        writer.writeDocument("fixtures/large", true, false, false, fields)
        writer.endSection()

        val digest = MessageDigest.getInstance("SHA-256").digest(writer.toByteArray())
        assertEquals(File(fixtures, "document-large.sha256").readText().trim(), digest.toHex().lowercase())
    }

    @Test
    fun documentScalars() {
        val writer = FrameWriter()
        writer.writeHeader(FrameWriter.KIND_DOCUMENT)
        writer.writeMetadataSection(false, false)
        writer.beginSection(FrameWriter.SECTION_DOCUMENTS)
        writer.writeVarint(1)
        writer.writeString("fixtures/scalars")
        writer.writeByte(0x01)

        // A DocumentReference can't be built without a FirebaseFirestore instance, so this map is written entry by
        // entry with the writer's own building blocks; the reference goes through writeReference, which is what
        // writeValue calls for a DocumentReference.
        val fields = linkedMapOf<String, Any?>(
            "null" to null,
            "false" to false,
            "true" to true,
            "zero" to 0L,
            "int-min" to Long.MIN_VALUE,
            "int-max" to Long.MAX_VALUE,
            "int-negative" to -42L,
            "double-whole" to 3.0,
            "double-fraction" to -1.5,
            "double-negative-zero" to -0.0,
            "double-nan" to Double.NaN,
            "double-infinity" to Double.POSITIVE_INFINITY,
            "string-empty" to "",
            "string-ascii" to "hello",
            "string-unicode" to "héllo wörld ✓ 😀",
            "bytes" to Blob.fromBytes(byteArrayOf(0x00, 0x01, 0x7F, 0x80.toByte(), 0xFF.toByte())),
            "bytes-empty" to Blob.fromBytes(byteArrayOf()),
            "timestamp" to Timestamp(1_767_225_600L, 123_456_789),
            "timestamp-pre-epoch" to Timestamp(-1L, 999_999_999),
            "geopoint" to GeoPoint(42.3314, -83.0458),
            "reference" to Reference("users/user-001"),
            "unsupported" to FieldValue.vector(doubleArrayOf(1.0)),
        )
        writer.writeVarint(fields.size)
        for ((key, value) in fields) {
            writer.writeString(key)
            if (value is Reference) writer.writeReference(value.path) else writer.writeValue(value)
        }
        writer.endSection()

        assertFixture("document-scalars", writer)
    }

    @Test
    fun documentMissing() {
        val writer = FrameWriter()
        writer.writeHeader(FrameWriter.KIND_DOCUMENT)
        writer.writeMetadataSection(true, false)
        writer.beginSection(FrameWriter.SECTION_DOCUMENTS)
        writer.writeVarint(1)
        writer.writeDocument("fixtures/missing", false, true, false, null)
        writer.endSection()

        assertFixture("document-missing", writer)
    }

    @Test
    fun queryNested() {
        val writer = FrameWriter()
        writeQueryNested(writer)

        assertFixture("query-nested", writer)
    }

    // The base that query-changes.bin applies to: query-nested.bin with a sequence section of 0 after it. Sections
    // come in any order, so appending one to a finished frame is still a frame.
    @Test
    fun queryNestedWithItsSequence() {
        val section = FrameWriter()
        section.writeSequenceSection(0)
        assertEquals("03 04 00 00 00 00 00 00 00", section.toByteArray().toSpacedHex())

        val writer = FrameWriter()
        writeQueryNested(writer)
        writer.writeSequenceSection(0)
        val expected = File(fixtures, "query-nested.bin").readBytes() + section.toByteArray()
        assertEquals(expected.toHex(), writer.toByteArray().toHex())
    }

    // Removes items/b from query-nested and adds items/c {n: 1} in front of items/a (fixtures/wire/README.md). The
    // result keeps items/a, which has pending writes, so the snapshot has them, and section 1 says so.
    @Test
    fun queryChanges() {
        val writer = FrameWriter()
        writer.writeHeader(FrameWriter.KIND_QUERY_CHANGES, FrameWriter.MINOR_CHANGES)
        writer.writeMetadataSection(false, true)
        writer.beginSection(FrameWriter.SECTION_DOCUMENTS)
        writer.writeVarint(1)
        writer.writeDocument("items/c", true, false, false, linkedMapOf<String, Any?>("n" to 1L))
        writer.endSection()
        writer.beginSection(FrameWriter.SECTION_CHANGES)
        writer.writeChangesPrefix(1, false, 2, 2, 2)
        writer.writeChange(1, -1)
        writer.writeChange(-1, 0)
        writer.endSection()

        // Written out here as well as read from the file, which the .NET tests can regenerate: the two then can't
        // move together unnoticed.
        val expected = listOf(
            "50 4C 53 46 01 01 03 00",
            "01 01 00 00 00 02",
            "02 16 00 00 00 01 07 69 74 65 6D 73 2F 63 01 01 01 6E 03 01 00 00 00 00 00 00 00",
            "03 0E 00 00 00 01 00 00 00 00 02 02 02 02 02 00 00 00 01",
        ).joinToString(" ")
        assertEquals(60, writer.length())
        assertEquals(expected, writer.toByteArray().toSpacedHex())
        assertFixture("query-changes", writer)
    }

    // What follows query-changes.bin: the app writes n: 1.0 to items/c. The document is replaced where it is and now
    // has pending writes of its own, and the frame's flags say the app isn't shown the snapshot.
    @Test
    fun queryChangesNotRaised() {
        val writer = FrameWriter()
        writer.writeHeader(FrameWriter.KIND_QUERY_CHANGES, FrameWriter.MINOR_CHANGES)
        writer.writeMetadataSection(false, true)
        writer.beginSection(FrameWriter.SECTION_DOCUMENTS)
        writer.writeVarint(1)
        writer.writeDocument("items/c", true, false, true, linkedMapOf<String, Any?>("n" to 1.0))
        writer.endSection()
        writer.beginSection(FrameWriter.SECTION_CHANGES)
        writer.writeChangesPrefix(2, true, 2, 2, 1)
        writer.writeChange(0, 0)
        writer.endSection()

        val expected = listOf(
            "50 4C 53 46 01 01 03 00",
            "01 01 00 00 00 02",
            "02 16 00 00 00 01 07 69 74 65 6D 73 2F 63 05 01 01 6E 04 00 00 00 00 00 00 F0 3F",
            "03 0B 00 00 00 02 00 00 00 01 02 02 01 01 01 01",
        ).joinToString(" ")
        assertEquals(57, writer.length())
        assertEquals(expected, writer.toByteArray().toSpacedHex())
        assertFixture("query-changes-not-raised", writer)
    }

    private fun writeQueryNested(writer: FrameWriter) {
        val nested = linkedMapOf<String, Any?>(
            "level" to 1L,
            "deeper" to linkedMapOf<String, Any?>(
                "list" to listOf(1L, 2.5, "three", null, true, linkedMapOf("k" to "v"), listOf(listOf<Any?>())),
            ),
        )
        writer.writeHeader(FrameWriter.KIND_QUERY)
        writer.writeMetadataSection(false, true)
        writer.beginSection(FrameWriter.SECTION_DOCUMENTS)
        writer.writeVarint(2)
        writer.writeDocument(
            "items/a", true, false, true,
            linkedMapOf<String, Any?>(
                "tags" to listOf("x", "y"),
                "empty-array" to listOf<Any?>(),
                "empty-map" to linkedMapOf<String, Any?>(),
                "nested" to nested,
            ),
        )
        writer.writeDocument(
            "items/b", true, false, false,
            linkedMapOf<String, Any?>("count" to 128L, "long-string" to "a".repeat(200)),
        )
        writer.endSection()
    }

    @Test
    fun queryEmpty() {
        val writer = FrameWriter()
        writer.writeHeader(FrameWriter.KIND_QUERY)
        writer.writeMetadataSection(true, false)
        writer.beginSection(FrameWriter.SECTION_DOCUMENTS)
        writer.writeVarint(0)
        writer.endSection()

        assertFixture("query-empty", writer)
    }

    @Test
    fun aReusedWriterProducesTheSameFrameAgain() {
        val writer = FrameWriter(64)
        repeat(3) {
            writer.reset()
            writer.writeHeader(FrameWriter.KIND_QUERY)
            writer.writeMetadataSection(true, false)
            writer.beginSection(FrameWriter.SECTION_DOCUMENTS)
            writer.writeVarint(0)
            writer.endSection()
            assertFixture("query-empty", writer)
        }
    }

    private data class Reference(val path: String)

    private fun assertFixture(name: String, writer: FrameWriter) {
        val expected = File(fixtures, "$name.bin").readBytes()
        assertEquals(name, expected.toHex(), writer.toByteArray().toHex())
    }

    private fun ByteArray.toHex() = joinToString("") { "%02X".format(it) }

    private fun ByteArray.toSpacedHex() = joinToString(" ") { "%02X".format(it) }
}

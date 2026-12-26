namespace AdamE.Firestore.Peerless;

/// <summary>The constants of <c>docs/wire-format.md</c>, versions 1.0 and 1.1.</summary>
internal static class Wire
{
    public static ReadOnlySpan<byte> Magic => "PLSF"u8;

    public const byte MajorVersion = 1;
    public const byte MinorVersion = 0;

    // The minor version an encoder in changes mode writes: its frames carry section 3 and may be of kind 3.
    public const byte ChangesMinorVersion = 1;
    public const int HeaderLength = 8;
    public const int MaxDepth = 100;

    // The most structural changes (a removal, an addition, or a modification that moves its document) one
    // changes-only frame may ask a decoder to apply. Each can shift the whole working list, so this bounds the work a
    // frame can ask for; an encoder with more sends a full frame instead. A modification that leaves its document
    // where it is costs one array slot and is not counted.
    public const int MaxStructuralChanges = 1024;

    // The cap's name from when it counted every change. Shim-side code outside this library still reads it.
    public const int MaxChanges = MaxStructuralChanges;

    public static class FrameKind
    {
        public const byte Query = 1;
        public const byte Document = 2;

        // Read only by the stateful query decoder (QueryFrameState); every other entry rejects it.
        public const byte QueryChanges = 3;
    }

    public static class Section
    {
        public const byte Metadata = 1;
        public const byte Documents = 2;

        // A sequence number in a query frame, the change list in a changes-only frame. Skipped as unknown by the
        // stateless entries.
        public const byte Changes = 3;
    }

    // The flags byte of a changes-only frame's section 3. Every other bit must be 0: a decoder rejects the frame.
    public static class ChangesFlags
    {
        // The listener this frame was encoded for is not shown this snapshot: the decoder applies it to the result it
        // keeps, and nobody is called.
        public const byte NotRaised = 0x01;
    }

    public static class ChangeType
    {
        public const byte Added = 0;
        public const byte Modified = 1;
        public const byte Removed = 2;
    }

    public static class MetadataFlags
    {
        public const byte FromCache = 0x01;
        public const byte HasPendingWrites = 0x02;
    }

    public static class DocumentFlags
    {
        public const byte Exists = 0x01;
        public const byte FromCache = 0x02;
        public const byte HasPendingWrites = 0x04;
    }

    public static class Tag
    {
        public const byte Null = 0;
        public const byte False = 1;
        public const byte True = 2;
        public const byte Integer = 3;
        public const byte Double = 4;
        public const byte String = 5;
        public const byte Bytes = 6;
        public const byte Timestamp = 7;
        public const byte GeoPoint = 8;
        public const byte Reference = 9;
        public const byte Array = 10;
        public const byte Map = 11;
        public const byte Unsupported = 12;
    }
}

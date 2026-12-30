using AdamE.Firestore.Peerless.macOS;

public static class Consumer
{
    public static PeerlessFirestore Open(string hostLibrary) => new(hostLibrary);
}

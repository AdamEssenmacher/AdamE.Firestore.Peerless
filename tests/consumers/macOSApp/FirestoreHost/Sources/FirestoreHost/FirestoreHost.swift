import FirebaseCore
import FirebaseFirestore
import PeerlessMacNative

@_cdecl("firestore_host_configure")
public func configure() {
    // Without this call the linker leaves the adapter out of the library.
    _ = adame_peerless_mac_abi_version()
    let options = FirebaseOptions(googleAppID: "1:123456789012:ios:0123456789abcdef", gcmSenderID: "123456789012")
    options.projectID = "demo-peerless-consumer"
    options.apiKey = "AIzaSyA00000000000000000000000000000000" // made up: only its format is checked
    FirebaseApp.configure(options: options)
    // Nothing may survive from an earlier run.
    let settings = FirestoreSettings()
    settings.cacheSettings = MemoryCacheSettings()
    Firestore.firestore().settings = settings
}

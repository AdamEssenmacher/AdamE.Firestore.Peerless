// swift-tools-version:6.2
import PackageDescription

// -fobjc-arc-exceptions: both targets raise on input they refuse and catch it further up, so ARC must release the
// strong references held by the frames that exception unwinds through. ios/build-shim.sh passes it for the same reason.
let arc: CSetting = .unsafeFlags(["-fobjc-arc", "-fobjc-arc-exceptions"])

let package = Package(
    name: "PeerlessMacNative",
    platforms: [.macOS(.v14)],
    products: [.library(name: "PeerlessMacNative", targets: ["PeerlessMacNative"])],
    dependencies: [
        .package(url: "https://github.com/firebase/firebase-ios-sdk.git", exact: "13.0.0", traits: ["Firestore"]),
    ],
    targets: [
        .target(
            name: "PeerlessAppleShim",
            dependencies: [.product(name: "FirebaseFirestore", package: "firebase-ios-sdk")],
            path: "ios/PeerlessShim",
            sources: ["src"],
            publicHeadersPath: "include",
            cSettings: [
                .define("ADAME_PEERLESS_FIREBASE_VERSION", to: "\"13.0.0\""),
                arc,
            ]),
        .target(
            name: "PeerlessMacNative",
            dependencies: ["PeerlessAppleShim", .product(name: "FirebaseFirestore", package: "firebase-ios-sdk")],
            path: "macos/PeerlessMacNative",
            cSettings: [arc]),
    ])

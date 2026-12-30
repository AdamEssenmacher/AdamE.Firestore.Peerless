// swift-tools-version:6.2
import PackageDescription

let package = Package(
    name: "FirestoreHost",
    platforms: [.macOS(.v14)],
    products: [.library(name: "FirestoreHost", type: .dynamic, targets: ["FirestoreHost"])],
    dependencies: [
        .package(path: Context.environment["PEERLESS_SWIFT_PACKAGE"]!),
        .package(url: "https://github.com/firebase/firebase-ios-sdk.git", exact: "13.3.0", traits: ["Firestore"]),
    ],
    targets: [
        .target(name: "FirestoreHost", dependencies: [
            .product(name: "PeerlessMacNative", package: "PeerlessMacNative"),
            .product(name: "FirebaseFirestore", package: "firebase-ios-sdk"),
        ]),
    ])

// swift-tools-version:6.2
import PackageDescription

// The host image for the managed macOS tests: a dynamic library that links the real native adapter and Firestore, as an
// app's host does, plus the test hooks in MacHost.m. scripts/test-macos-managed.sh builds it.
let package = Package(
    name: "MacHost",
    platforms: [.macOS(.v14)],
    products: [.library(name: "MacHost", type: .dynamic, targets: ["MacHost"])],
    dependencies: [
        .package(name: "PeerlessMacNative", path: "../.."),
        .package(url: "https://github.com/firebase/firebase-ios-sdk.git", exact: "13.0.0", traits: ["Firestore"]),
    ],
    targets: [
        .target(
            name: "MacHost",
            dependencies: [
                .product(name: "PeerlessMacNative", package: "PeerlessMacNative"),
                .product(name: "FirebaseFirestore", package: "firebase-ios-sdk"),
            ],
            cSettings: [.unsafeFlags(["-fobjc-arc"])]),
    ])

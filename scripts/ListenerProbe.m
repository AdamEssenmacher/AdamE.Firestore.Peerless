// Standalone XCTest observer. The host drives each step through one-use files in this
// runner's private container. Never launch a replacement for the benchmark process.
#import <XCTest/XCTest.h>

@interface ListenerProbe : XCTestCase
@end

@implementation ListenerProbe
- (NSURL *)marker:(NSString *)name {
    NSURL *documents = [NSFileManager.defaultManager URLsForDirectory:NSDocumentDirectory
                                                            inDomains:NSUserDomainMask].firstObject;
    return [documents URLByAppendingPathComponent:name];
}

- (void)signal:(NSString *)name {
    XCTAssertTrue([@"ok" writeToURL:[self marker:name] atomically:YES encoding:NSUTF8StringEncoding error:NULL]);
}

- (void)await:(NSString *)name {
    NSTimeInterval deadline = NSProcessInfo.processInfo.systemUptime + 300;
    while (![NSFileManager.defaultManager fileExistsAtPath:[self marker:name].path]) {
        XCTAssertLessThan(NSProcessInfo.processInfo.systemUptime, deadline);
        [NSRunLoop.currentRunLoop runUntilDate:[NSDate dateWithTimeIntervalSinceNow:0.2]];
    }
}

- (void)testLifecycle {
    self.continueAfterFailure = NO;
    [self signal:@"ready"];
    for (int cycle = 1; cycle <= 3; cycle++) {
        [self await:[NSString stringWithFormat:@"home%d", cycle]];
        XCUIApplication *app = [[XCUIApplication alloc] initWithBundleIdentifier:@"com.adame.firestore.peerless.benchmarks"];
        XCTAssertTrue([app waitForState:XCUIApplicationStateRunningForeground timeout:10]);
        [XCUIDevice.sharedDevice pressButton:XCUIDeviceButtonHome];
        XCTAssertTrue([app waitForState:XCUIApplicationStateRunningBackgroundSuspended timeout:45]);
        [self signal:[NSString stringWithFormat:@"before%d", cycle]];
        [self await:[NSString stringWithFormat:@"written%d", cycle]];
        XCTAssertEqual(app.state, XCUIApplicationStateRunningBackgroundSuspended);
        [self signal:[NSString stringWithFormat:@"after%d", cycle]];
        [self await:[NSString stringWithFormat:@"resume%d", cycle]];
        XCTAssertEqual(app.state, XCUIApplicationStateRunningBackgroundSuspended);
        [app activate];
        XCTAssertTrue([app waitForState:XCUIApplicationStateRunningForeground timeout:15]);
    }
}
@end

#ifndef MAC_HOST_H
#define MAC_HOST_H

#include <stdint.h>

/// Configures the default Firebase app offline, with callbacks on a queue of its own: the test process runs no main
/// run loop. Call once, before anything else.
void mac_host_configure(void);

/// Makes the next document listener register with the test instead of Firestore, so the test can call it back.
void mac_host_capture_next_listener(void);

/// Fails the captured listener with an NSError, on the callback queue. Returns once the callback has.
void mac_host_fail_captured_listener(const char *domain, int64_t code, const char *message);

/// Sends the captured listener a snapshot the shim can't encode, on the callback queue. Returns 1 if the snapshot was
/// freed afterwards, 0 if something still holds it.
int32_t mac_host_send_refused_snapshot(void);

/// Rejects the next batch with an NSError, on the callback queue, instead of sending it to Firestore.
void mac_host_reject_next_batch(const char *domain, int64_t code, const char *message);

#endif

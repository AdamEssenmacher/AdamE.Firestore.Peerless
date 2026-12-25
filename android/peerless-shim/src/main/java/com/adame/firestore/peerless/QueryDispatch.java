package com.adame.firestore.peerless;

import java.util.concurrent.Executor;

/** Correlate each runnable with its own submission, even if many callbacks are pending. */
final class QueryDispatch implements Executor {
    private static final ThreadLocal<Long> start = new ThreadLocal<>();
    private final Executor target;

    QueryDispatch(Executor target) {
        this.target = target;
    }

    @Override
    public void execute(Runnable command) {
        long submitted = System.nanoTime();
        target.execute(() -> {
            Long previous = start.get();
            start.set(submitted);
            try {
                command.run();
            } finally {
                if (previous == null)
                    start.remove();
                else
                    start.set(previous);
            }
        });
    }

    static long startNanos() {
        Long submitted = start.get();
        if (submitted == null)
            throw new IllegalStateException("Outside a timed query dispatch");
        return submitted;
    }
}

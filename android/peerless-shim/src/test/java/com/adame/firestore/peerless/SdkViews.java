package com.adame.firestore.peerless;

import com.google.firebase.firestore.core.Query;
import com.google.firebase.firestore.core.QueryOrPipeline;
import com.google.firebase.firestore.core.View;
import com.google.firebase.firestore.model.DocumentKey;

/** In Java because the SDK's query wrapper is internal to Kotlin, which the Kotlin tests can't name. */
final class SdkViews {
    private SdkViews() {
    }

    static QueryOrPipeline wrap(Query query) {
        return new QueryOrPipeline.QueryWrapper(query);
    }

    static View of(Query query) {
        return new View(wrap(query), DocumentKey.emptyKeySet());
    }
}

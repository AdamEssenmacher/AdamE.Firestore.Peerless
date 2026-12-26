package com.google.firebase.firestore

import com.google.firebase.firestore.core.ViewSnapshot
import java.util.concurrent.Executor
import com.google.firebase.firestore.core.Query as CoreQuery

/**
 * A query that keeps how a listener was registered with it and hands that listener nothing by itself, so a test can
 * see what PeerlessListeners asks Firestore for and then call the listener as Firestore would.
 *
 * It lives in the SDK's package because Query's constructor and QuerySnapshot's are package-private. A Query needs a
 * FirebaseFirestore, which registering here never consults.
 */
class RecordingQuery(query: CoreQuery, private val instance: FirebaseFirestore) : Query(query, instance) {
    /** What each registration asked for, in order. */
    val registered = mutableListOf<MetadataChanges>()
    val executors = mutableListOf<Executor?>()
    lateinit var listener: EventListener<QuerySnapshot>

    override fun addSnapshotListener(
        metadataChanges: MetadataChanges, listener: EventListener<QuerySnapshot>,
    ): ListenerRegistration = record(null, metadataChanges, listener)

    override fun addSnapshotListener(
        executor: Executor, metadataChanges: MetadataChanges, listener: EventListener<QuerySnapshot>,
    ): ListenerRegistration = record(executor, metadataChanges, listener)

    private fun record(
        executor: Executor?, metadataChanges: MetadataChanges, listener: EventListener<QuerySnapshot>,
    ): ListenerRegistration {
        registered.add(metadataChanges)
        executors.add(executor)
        this.listener = listener
        return ListenerRegistration { }
    }

    /** Calls the registered listener with the snapshot Firestore would make of a view's. */
    fun raise(view: ViewSnapshot) = listener.onEvent(QuerySnapshot(this, view, instance), null)
}

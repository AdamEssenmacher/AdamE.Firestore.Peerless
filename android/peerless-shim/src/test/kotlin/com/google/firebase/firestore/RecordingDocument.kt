package com.google.firebase.firestore

import com.google.firebase.firestore.model.Document
import com.google.firebase.firestore.model.DocumentKey

/**
 * [RecordingQuery] for one document: it keeps the listener registered with it, so a test can call that listener as
 * Firestore would. In the SDK's package because the constructors it needs are package-private.
 */
class RecordingDocument(key: DocumentKey, private val instance: FirebaseFirestore) : DocumentReference(key, instance) {
    lateinit var listener: EventListener<DocumentSnapshot>

    override fun addSnapshotListener(
        metadataChanges: MetadataChanges, listener: EventListener<DocumentSnapshot>,
    ): ListenerRegistration {
        this.listener = listener
        return ListenerRegistration { }
    }

    /** Calls the registered listener with the snapshot Firestore would make of the document, read from the server. */
    fun raise(document: Document) =
        listener.onEvent(DocumentSnapshot.fromDocument(instance, document, false, false), null)
}

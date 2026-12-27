package com.google.firebase.firestore

import com.google.firebase.firestore.model.Document

/**
 * Makes the snapshot Firestore would make of a document, read from the server. In the SDK's package because the
 * method it needs is package-private.
 */
object DocumentSnapshots {
    fun of(document: Document, instance: FirebaseFirestore): DocumentSnapshot =
        DocumentSnapshot.fromDocument(instance, document, false, false)
}

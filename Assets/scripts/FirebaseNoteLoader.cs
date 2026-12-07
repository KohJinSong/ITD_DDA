using System.Collections.Generic;
using UnityEngine;
using Firebase.Database;

public class FirebaseNoteLoader : MonoBehaviour
{
    public GameObject notePrefab;
    public string locationId = "loc1";

    DatabaseReference locRef;
    Dictionary<string, GameObject> spawnedNotes = new Dictionary<string, GameObject>();

    void OnEnable()
    {
        locRef = NoteFirebase.Db.Child("notes").Child(locationId);

        // Subscribe to all three handlers
        locRef.ChildAdded += OnNoteAdded;
        locRef.ChildChanged += OnNoteChanged;
        locRef.ChildRemoved += OnNoteRemoved;
    }

    void OnDisable()
    {
        if (locRef == null) return;

        // Unsubscribe to stop listeners when marker is lost
        locRef.ChildAdded -= OnNoteAdded;
        locRef.ChildChanged -= OnNoteChanged;
        locRef.ChildRemoved -= OnNoteRemoved;
    }

    // Runs when a new note is added in Firebase
    void OnNoteAdded(object sender, ChildChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError(args.DatabaseError.Message);
            return;
        }
        if (args.Snapshot == null) return;

        string key = args.Snapshot.Key;

        // Prevent duplicates when re-scanning the marker
        if (spawnedNotes.ContainsKey(key)) return;

        SpawnNote(key, args.Snapshot);
    }

    // Runs when an existing note is edited (hearts, position)
    void OnNoteChanged(object sender, ChildChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError(args.DatabaseError.Message);
            return;
        }
        if (args.Snapshot == null) return;

        string key = args.Snapshot.Key;

        if (!spawnedNotes.TryGetValue(key, out GameObject go)) return;

        NoteData data = JsonUtility.FromJson<NoteData>(args.Snapshot.GetRawJsonValue());

        var note = go.GetComponentInChildren<Note>();
        if (note != null)
        {
            note.SetText(data.title, data.info);
            note.InitFirebase(locationId, key, data.hearts);
        }

        go.transform.localPosition = new Vector3(data.posX, data.posY, data.posZ);
    }

    // Runs when a note is deleted in Firebase (e.g. from the web dashboard)
    void OnNoteRemoved(object sender, ChildChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError(args.DatabaseError.Message);
            return;
        }
        if (args.Snapshot == null) return;

        string key = args.Snapshot.Key;

        if (spawnedNotes.TryGetValue(key, out GameObject go))
        {
            Destroy(go);
            spawnedNotes.Remove(key);
        }
    }

    // Shared function to spawn one note from a snapshot
    void SpawnNote(string key, DataSnapshot snapshot)
    {
        NoteData data = JsonUtility.FromJson<NoteData>(snapshot.GetRawJsonValue());

        GameObject go = Instantiate(notePrefab, transform);
        go.transform.localPosition = new Vector3(data.posX, data.posY, data.posZ);
        go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        var note = go.GetComponentInChildren<Note>();
        if (note != null)
        {
            note.SetText(data.title, data.info);
            note.InitFirebase(locationId, key, data.hearts);
        }
        else
        {
            Debug.LogError("Note script not found on spawned prefab!");
        }

        spawnedNotes[key] = go;
    }
}
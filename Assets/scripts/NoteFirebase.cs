using UnityEngine;
using Firebase.Database;

public static class NoteFirebase
{
    static DatabaseReference db;
    public static DatabaseReference Db
    {
        get
        {
            if (db == null)
                db = FirebaseDatabase.GetInstance(
                    "https://itd-dda-5c195-default-rtdb.asia-southeast1.firebasedatabase.app/"
                ).RootReference;
            return db;
        }
    }

    public static void SetHearts(string loc, string key, int hearts)
    {
        Db.Child("notes").Child(loc).Child(key).Child("hearts").SetValueAsync(hearts);
    }

    public static void SetPosition(string loc, string key, Vector3 localPos)
    {
        var noteRef = Db.Child("notes").Child(loc).Child(key);
        noteRef.Child("posX").SetValueAsync(localPos.x);
        noteRef.Child("posY").SetValueAsync(localPos.y);
        noteRef.Child("posZ").SetValueAsync(localPos.z);
    }
}
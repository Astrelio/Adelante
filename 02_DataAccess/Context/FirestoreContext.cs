using Google.Cloud.Firestore;

namespace _02_DataAccess.Context;

public class FirestoreContext
{
    public FirestoreDb Db { get; }

    public FirestoreContext(string projectId)
    {
        // Notice: Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", pathToJson);
        // Should be called from the Composition Root (04_Presentation_MVC / Program.cs) before instantiating this object.
        Db = FirestoreDb.Create(projectId);
    }
}

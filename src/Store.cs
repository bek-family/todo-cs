// The tasks kept in the app's storage, under one key, as the phone keeps
// an app's storage between its runs.

using PhoneAppWorld;
using PhoneAppWorld.wit.Imports.bek.host.v1_2_0;

namespace Todo;

public static class Store
{
    private const string Key = "tasks";

    public static Tasks Load() => Tasks.Decode(IHostApiImports.StorageGet(Key));

    /// <summary>The tasks kept; whether they could be (the storage may be full).</summary>
    public static bool Save(Tasks tasks)
    {
        try
        {
            IHostApiImports.StorageSet(Key, tasks.Encode());
            return true;
        }
        catch (WitException)
        {
            return false;
        }
    }
}

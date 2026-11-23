// The world's exports, which the glue componentize-dotnet generates calls:
// it looks for this class in the world's namespace.

using Todo;

namespace PhoneAppWorld;

public sealed class PhoneAppWorldExportsImpl : IPhoneAppWorldExports
{
    private static TodoApp? _app;

    public static void Init() => _app = new TodoApp();

    public static void Update() => _app?.Update();
}

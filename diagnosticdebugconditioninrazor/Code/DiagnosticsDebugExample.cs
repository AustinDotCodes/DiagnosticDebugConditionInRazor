using Sandbox;
using DiagnosticsDebug;

public sealed class DiagnosticsDebugExample : Component
{

    [Button]
    public async void Debug()
    {
        Logging.Test();
		Logging.Test2();
    }
}

using Foundation;

namespace LangileenKudeaketa;

/// <summary>
/// Apple plataformetako aplikazio-delegatua: MAUI abiarazten du.
/// </summary>
[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}

using Android.App;
using Android.Runtime;

namespace LangileenKudeaketa;

/// <summary>
/// Android-eko aplikazioa: MAUI abiarazten du.
/// </summary>
[Application]
public class MainApplication : MauiApplication
{
    /// <summary>
    /// Android-eko aplikazioa sortu (Android sistemak deitzen du).
    /// </summary>
    /// <param name="handle">Android-eko aplikazio-objektuaren erreferentzia (JNI).</param>
    /// <param name="ownership">Erreferentziaren jabetza nola kudeatu behar den.</param>
    public MainApplication(IntPtr handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    /// <summary>
    /// MAUI aplikazioa eraiki MauiProgram klasearekin.
    /// </summary>
    /// <returns>Eraikitako MAUI aplikazioa.</returns>
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}

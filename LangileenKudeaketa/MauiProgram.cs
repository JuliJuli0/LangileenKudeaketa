namespace LangileenKudeaketa;

/// <summary>
/// MAUI aplikazioaren abiarazlea.
/// </summary>
public static class MauiProgram
{
    /// <summary>
    /// Aplikazioa konfiguratu eta eraiki.
    /// </summary>
    /// <returns>Eraikitako MAUI aplikazioa.</returns>
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        return builder.Build();
    }
}
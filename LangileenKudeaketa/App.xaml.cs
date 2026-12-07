namespace LangileenKudeaketa;

/// <summary>
/// Aplikazioaren klase nagusia: baliabideak kargatu eta leihoa sortzen du.
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// Aplikazioa hasieratu. Windowsen sistemaren gai aktiboa jarraitzen du (argia edo iluna); Androiden beti gai iluna erabiltzen da.
    /// </summary>
    public App()
    {
        // Aplikazioak Windowsen gai aktiboa jarraitzen du (argia edo iluna), lehenetsita
        InitializeComponent();

#if ANDROID
        // Androidek ere Windowseko itxura bera izan dezan, beti gai iluna erabili (sistemaren gaia gorabehera)
        UserAppTheme = AppTheme.Dark;

        // Teklatua agertzean pantaila txikitu, idazten ari den eremua ez estaltzeko
        Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.Application.SetWindowSoftInputModeAdjust(
            this, Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.WindowSoftInputModeAdjust.Resize);
#endif
    }

    /// <summary>
    /// Leiho nagusia sortu, bere izenburu eta tamainarekin (gutxieneko tamaina barne).
    /// </summary>
    /// <param name="activationState">Aplikazioaren aktibazio-egoera (ez da erabiltzen).</param>
    /// <returns>Aplikazioaren leiho nagusia.</returns>
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var leihoa = new Window(new AppShell()) { Title = "Langileen kudeaketa" };

        // Tamainak ordenagailuetan soilik (mugikorretan leihoak pantaila osoa hartzen du)
        if (DeviceInfo.Idiom == DeviceIdiom.Desktop)
        {
            leihoa.Width = 1360;
            leihoa.Height = 820;
            leihoa.MinimumWidth = 1100;
            leihoa.MinimumHeight = 700;
        }

        return leihoa;
    }
}

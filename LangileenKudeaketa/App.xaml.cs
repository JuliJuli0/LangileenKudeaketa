namespace LangileenKudeaketa;

/// <summary>
/// Aplikazioaren klase nagusia: baliabideak kargatu eta leihoa sortzen du.
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// Aplikazioa hasieratu. Aplikazioak Windowsen gai aktiboa jarraitzen du (argia edo iluna), lehenetsita.
    /// </summary>
    public App()
    {
        // Aplikazioak Windowsen gai aktiboa jarraitzen du (argia edo iluna), lehenetsita
        InitializeComponent();
    }

    /// <summary>
    /// Leiho nagusia sortu, bere izenburu eta tamainarekin (gutxieneko tamaina barne).
    /// </summary>
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell())
        {
            Title = "Langileen kudeaketa",
            Width = 1360,
            Height = 820,
            MinimumWidth = 1100,
            MinimumHeight = 700
        };
    }
}

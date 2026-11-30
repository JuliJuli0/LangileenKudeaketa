namespace LangileenKudeaketa;

/// <summary>
/// Nabigazio nagusia: ezkerreko menua Langileak eta Departamentuak pantailekin.
/// </summary>
public partial class AppShell : Shell
{
    /// <summary>
    /// "Shell"-a hasieratu.
    /// </summary>
    public AppShell()
    {
        InitializeComponent();

        // Telefonoetan menua ezkutuan hasten da (hanburgesa-botoiarekin irekitzen da)
        if (DeviceInfo.Idiom == DeviceIdiom.Phone)
            FlyoutBehavior = FlyoutBehavior.Flyout;

        // iOS-en aplikazioek ezin dute beren burua itxi: IRTEN botoia kendu
        if (DeviceInfo.Platform == DevicePlatform.iOS)
            FlyoutFooter = null;

        SizeChanged += (_, _) => Egokitu();
        Navigated += (_, _) => (CurrentPage as IEgokigarria)?.Egokitu();
    }

    /// <summary>
    /// Leihoa estua bada (mugikorrak, tabletak bertikalean) menua ezkutatu; zabala bada, finko utzi.
    /// </summary>
    void Egokitu()
    {
        if (Width <= 0) return;

        var portaera = Width < Diseinua.MenuFinkoaMuga ? FlyoutBehavior.Flyout : FlyoutBehavior.Locked;
        if (FlyoutBehavior != portaera)
            FlyoutBehavior = portaera;

        (CurrentPage as IEgokigarria)?.Egokitu();
    }

    /// <summary>
    /// Aplikaziotik irten.
    /// </summary>
    void Irten_Clicked(object sender, EventArgs e)
    {
        Application.Current?.Quit();
    }
}

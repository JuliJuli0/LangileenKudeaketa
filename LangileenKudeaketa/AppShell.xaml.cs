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
    }

    /// <summary>
    /// Aplikaziotik irten.
    /// </summary>
    void Irten_Clicked(object sender, EventArgs e)
    {
        Application.Current?.Quit();
    }
}

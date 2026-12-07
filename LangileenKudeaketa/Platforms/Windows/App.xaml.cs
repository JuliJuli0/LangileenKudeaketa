using Microsoft.UI.Xaml;

namespace LangileenKudeaketa.WinUI;

/// <summary>
/// Windowseko abiarazlea: MAUI aplikazioa sortzen du.
/// </summary>
public partial class App : MauiWinUIApplication
{
	/// <summary>
	/// Windowseko aplikazioa hasieratu.
	/// </summary>
	public App()
	{
		this.InitializeComponent();
	}

	/// <summary>
	/// MAUI aplikazioa eraiki MauiProgram klasearekin.
	/// </summary>
	/// <returns>Eraikitako MAUI aplikazioa.</returns>
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}


using Microsoft.UI.Xaml;

namespace LangileenKudeaketa.WinUI;

/// <summary>
/// Windowseko abiarazlea: MAUI aplikazioa sortzen du.
/// </summary>
public partial class App : MauiWinUIApplication
{
	public App()
	{
		this.InitializeComponent();
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}


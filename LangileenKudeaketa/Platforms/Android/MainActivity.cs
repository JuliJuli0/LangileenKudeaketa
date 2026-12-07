using Android.App;
using Android.Content.PM;

namespace LangileenKudeaketa;

/// <summary>
/// Android-eko jarduera nagusia: MAUI aplikazioa erakusten du.
/// Pantaila zutik (portrait) blokeatuta dago, beraz ez da tumbatuta erabiltzen.
/// </summary>
[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
    ScreenOrientation = ScreenOrientation.Portrait,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode
        | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
}

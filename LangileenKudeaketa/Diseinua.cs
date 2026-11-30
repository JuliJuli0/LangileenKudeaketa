using System.Runtime.CompilerServices;

namespace LangileenKudeaketa;

/// <summary>
/// Pantailaren tamainaren arabera diseinua egokitzen duten orriak (mugikorra / ordenagailua).
/// </summary>
public interface IEgokigarria
{
    /// <summary>
    /// Diseinua uneko zabaleraren arabera egokitu.
    /// </summary>
    void Egokitu();
}

/// <summary>
/// Diseinu moldagarriaren laguntzaileak: pantaila estuetan (mugikorrak) zutabe bakarra erabiltzen da.
/// </summary>
public static class Diseinua
{
    /// <summary>
    /// Orri batek zabalera hau baino gutxiago badu, diseinu estua (mugikorra) erabiltzen da.
    /// </summary>
    public const double OrriEstuaMuga = 820;

    /// <summary>
    /// Leihoak zabalera hau baino gutxiago badu, ezkerreko menua ezkutatu egiten da (hanburgesa-menua).
    /// </summary>
    public const double MenuFinkoaMuga = 1000;

    /// <summary>
    /// true: orriak diseinu estua behar du.
    /// </summary>
    public static bool Estua(VisualElement orria) => orria.Width > 0 && orria.Width < OrriEstuaMuga;

    /// <summary>
    /// true: ezkerreko menua ez dago finko (nabigazio-barra behar da menua irekitzeko).
    /// </summary>
    public static bool MenuMugikorra => Shell.Current?.FlyoutBehavior != FlyoutBehavior.Locked;

    /// <summary>
    /// Zutabeen definizioa testutik sortu (adib.: "110,*,2*,Auto").
    /// </summary>
    public static ColumnDefinitionCollection Zutabeak(string definizioa)
    {
        var zutabeak = new ColumnDefinitionCollection();
        foreach (var zatia in definizioa.Split(',', StringSplitOptions.TrimEntries))
            zutabeak.Add(new ColumnDefinition(Luzera(zatia)));
        return zutabeak;
    }

    /// <summary>
    /// "*", "2*", "Auto" edo zenbaki bat GridLength bihurtu.
    /// </summary>
    static GridLength Luzera(string testua)
    {
        if (testua.Equals("Auto", StringComparison.OrdinalIgnoreCase)) return GridLength.Auto;
        if (testua.EndsWith('*'))
        {
            string zenbakia = testua.TrimEnd('*');
            return new GridLength(zenbakia == "" ? 1 : double.Parse(zenbakia, System.Globalization.CultureInfo.InvariantCulture), GridUnitType.Star);
        }
        return new GridLength(double.Parse(testua, System.Globalization.CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Txartel baten barne-tartea aldatu (null: estiloko balioa berreskuratu).
    /// </summary>
    public static void PaddingaEzarri(Border txartela, Thickness? tartea)
    {
        if (tartea is Thickness t) txartela.Padding = t;
        else txartela.ClearValue(Border.PaddingProperty);
    }

    /// <summary>
    /// Taula baten goiburua egokitu: pantaila estuetan "estuak" zutabeak soilik erakusten dira, ordena horretan.
    /// </summary>
    public static void GoiburuaEgokitu(Grid goiburua, bool estua, string zutabeZabalak, string zutabeEstuak,
        Label[] guztiak, Label[] estuak)
    {
        goiburua.ColumnDefinitions = Zutabeak(estua ? zutabeEstuak : zutabeZabalak);
        for (int i = 0; i < guztiak.Length; i++)
        {
            int zutabea = estua ? Array.IndexOf(estuak, guztiak[i]) : i;
            guztiak[i].IsVisible = zutabea >= 0;
            if (zutabea >= 0) Grid.SetColumn(guztiak[i], zutabea);
        }
    }

    /// <summary>
    /// Grid baten jatorrizko egitura (berrezartzeko).
    /// </summary>
    sealed record Jatorrizkoa(ColumnDefinitionCollection Zutabeak, RowDefinitionCollection Errenkadak,
        List<(IView Umea, int Errenkada, int Zutabea)> Kokapenak);

    static readonly ConditionalWeakTable<Grid, Jatorrizkoa> jatorrizkoak = new();

    /// <summary>
    /// Grid baten umeak "zutabeak" zutabetan berrantolatu (XAMLeko ordenan, ezkerretik eskuinera).
    /// "zutabeak" null bada, jatorrizko egitura berrezartzen da.
    /// </summary>
    public static void Berrantolatu(Grid grid, int? zutabeak)
    {
        var j = jatorrizkoak.GetValue(grid, g => new Jatorrizkoa(
            g.ColumnDefinitions, g.RowDefinitions,
            g.Children.Select(u => (u, g.GetRow(u), g.GetColumn(u))).ToList()));

        if (zutabeak is not int n)
        {
            grid.ColumnDefinitions = j.Zutabeak;
            grid.RowDefinitions = j.Errenkadak;
            foreach (var (umea, errenkada, zutabea) in j.Kokapenak)
            {
                grid.SetRow(umea, errenkada);
                grid.SetColumn(umea, zutabea);
            }
            return;
        }

        var zutabeBerriak = new ColumnDefinitionCollection();
        for (int i = 0; i < n; i++)
            zutabeBerriak.Add(new ColumnDefinition(GridLength.Star));

        var errenkadaBerriak = new RowDefinitionCollection();
        int errenkadaKopurua = (j.Kokapenak.Count + n - 1) / n;
        for (int i = 0; i < errenkadaKopurua; i++)
            errenkadaBerriak.Add(new RowDefinition(GridLength.Auto));

        grid.ColumnDefinitions = zutabeBerriak;
        grid.RowDefinitions = errenkadaBerriak;
        for (int i = 0; i < j.Kokapenak.Count; i++)
        {
            grid.SetRow(j.Kokapenak[i].Umea, i / n);
            grid.SetColumn(j.Kokapenak[i].Umea, i % n);
        }
    }
}

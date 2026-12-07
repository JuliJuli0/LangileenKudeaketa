namespace LangileenKudeaketa;

/// <summary>
/// Taulen goiburuen ordena: goiburuan klik bikoitza egitean A-Z eta Z-A txandakatzen du,
/// Eta ordenatzen ari den zutabean gezia erakusten du (▲ A-Z, ▼ Z-A).
/// </summary>
public class GoiburuOrdena
{
    // Goiburuko etiketak eta haien jatorrizko testuak (gezia gehitu aurretik), gakoaren arabera
    readonly Dictionary<string, Label> goiburuak = new();
    readonly Dictionary<string, string> testuak = new();

    /// <summary>
    /// Ordena aldatzean exekutatzen den ekintza.
    /// </summary>
    readonly Action aldatuta;

    /// <summary>
    /// Ordenatzen ari den zutabearen gakoa (null: ordenarik ez)
    /// </summary>
    string? aukeratua;

    /// <summary>
    /// true: A-Z, false: Z-A.
    /// </summary>
    bool gorantz = true;

    /// <summary>
    /// Goiburuen ordena-kudeatzailea sortu.
    /// </summary>
    /// <param name="aldatuta">Ordena aldatzean exekutatzen da (zerrenda berriro kalkulatzeko).</param>
    public GoiburuOrdena(Action aldatuta)
    {
        this.aldatuta = aldatuta;
    }

    /// <summary>
    /// Goiburuko etiketa bati klik bikoitza eta sagua gainean jartzean azpimarra gehitu.
    /// </summary>
    /// <param name="gakoa">Zutabearen gako bakarra (ordenatzeko erabiltzen da).</param>
    /// <param name="etiketa">Zutabearen goiburuko etiketa.</param>
    public void Gehitu(string gakoa, Label etiketa)
    {
        goiburuak[gakoa] = etiketa;
        testuak[gakoa] = etiketa.Text;

        var klika = new TapGestureRecognizer { NumberOfTapsRequired = 2 };
        klika.Tapped += (_, _) => Klikatu(gakoa);
        etiketa.GestureRecognizers.Add(klika);

        var sagua = new PointerGestureRecognizer();
        sagua.PointerEntered += (_, _) => etiketa.TextDecorations = TextDecorations.Underline;
        sagua.PointerExited += (_, _) => etiketa.TextDecorations = TextDecorations.None;
        etiketa.GestureRecognizers.Add(sagua);

        ToolTipProperties.SetText(etiketa, "Klik bikoitza: A-Z / Z-A ordenatu");
    }

    /// <summary>
    /// Goiburuan klik bikoitza: zutabe bera bada noranzkoa aldatu; bestela zutabe berria A-Z ordenan.
    /// </summary>
    /// <param name="gakoa">Klik egin den zutabearen gakoa.</param>
    void Klikatu(string gakoa)
    {
        if (aukeratua == gakoa)
            gorantz = !gorantz;
        else
        {
            aukeratua = gakoa;
            gorantz = true;
        }

        GeziakEguneratu();
        aldatuta();
    }

    /// <summary>
    /// Ordenatzen ari den zutabean gezia (▲/▼) erakutsi eta besteetan kendu.
    /// </summary>
    void GeziakEguneratu()
    {
        foreach (var (gakoa, etiketa) in goiburuak)
            etiketa.Text = testuak[gakoa] + (gakoa == aukeratua ? (gorantz ? " ▲" : " ▼") : "");
    }

    /// <summary>
    /// Zerrenda aukeratutako zutabearen arabera ordenatu (ordenarik ez badago, aldatu gabe itzultzen da)
    /// </summary>
    /// <typeparam name="T">Zerrendako elementu mota.</typeparam>
    /// <param name="zerrenda">Ordenatu beharreko zerrenda.</param>
    /// <param name="hautatzaileak">Zutabe-gako bakoitzeko, ordenatzeko balioa lortzen duen funtzioa.</param>
    /// <returns>Ordenatutako zerrenda (ordenarik ez badago, jatorrizkoa).</returns>
    public IEnumerable<T> Ordenatu<T>(IEnumerable<T> zerrenda, Dictionary<string, Func<T, object>> hautatzaileak)
    {
        if (aukeratua == null || !hautatzaileak.TryGetValue(aukeratua, out var hautatzailea))
            return zerrenda;

        return gorantz
            ? zerrenda.OrderBy(hautatzailea, Alderatzailea.Bakarra)
            : zerrenda.OrderByDescending(hautatzailea, Alderatzailea.Bakarra);
    }

    /// <summary>
    /// Testuak alfabetikoki alderatzen ditu (maiuskulak kontuan hartu gabe); zenbakiak eta datak berez.
    /// </summary>
    sealed class Alderatzailea : IComparer<object>
    {
        /// <summary>
        /// Instantzia bakarra (berrerabiltzeko).
        /// </summary>
        public static readonly Alderatzailea Bakarra = new();

        /// <summary>
        /// Bi balio alderatu: testuak alfabetikoki, gainerakoak beren ordenan.
        /// </summary>
        /// <param name="x">Lehen balioa.</param>
        /// <param name="y">Bigarren balioa.</param>
        /// <returns>Negatiboa x y baino lehenago badago, 0 berdinak badira, positiboa x y baino geroago badago.</returns>
        public int Compare(object? x, object? y)
        {
            if (x is string a && y is string b)
                return string.Compare(a, b, StringComparison.CurrentCultureIgnoreCase);
            return Comparer<object>.Default.Compare(x!, y!);
        }
    }
}

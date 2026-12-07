namespace LangileenKudeaketa;

/// <summary>
/// Departamentuak pantaila: departamentuen zerrenda, formularioa (gehitu, aldatu, ezabatu) eta departamentuko langileak.
/// </summary>
public partial class DepartamentuakPage : ContentPage, IEgokigarria
{
    /// <summary>
    /// Azken aldiz aplikatutako diseinua (null: oraindik ez da aplikatu; true: estua/mugikorra)
    /// </summary>
    bool? estuaZen;

    /// <summary>
    /// Pantaila estuetan: true bada formularioa erakusten da; false bada, departamentuen zerrenda.
    /// </summary>
    bool formularioaIrekita;

    /// <summary>
    /// Aukeratutako departamentua (null: berria)
    /// </summary>
    Departamentua? unekoa;

    /// <summary>
    /// Arduradun izan daitezkeen langileak.
    /// </summary>
    List<Langilea> hautagaiak = new();

    /// <summary>
    /// true: zerrenda ordenatzen ari gara (aukeraketa ez kargatu berriro)
    /// </summary>
    bool zerrendaEguneratzen;

    // Goiburuetan klik bikoitzez ordenatzeko
    readonly GoiburuOrdena departamentuOrdena;
    readonly GoiburuOrdena langileOrdena;

    /// <summary>
    /// Departamentuen taulako zutabe bakoitzaren arabera ordenatzeko balioak.
    /// </summary>
    static readonly Dictionary<string, Func<Departamentua, object>> DepartamentuGakoak = new()
    {
        ["kodea"] = d => d.Kodea,
        ["izena"] = d => d.Izena,
        ["kokapena"] = d => d.Kokapena,
        ["arduraduna"] = d => d.ArduradunaIzena,
        ["langileak"] = d => d.LangileKopurua
    };

    /// <summary>
    /// Departamentuko langileen taulako zutabe bakoitzaren arabera ordenatzeko balioak.
    /// </summary>
    static readonly Dictionary<string, Func<Langilea, object>> LangileGakoak = new()
    {
        ["nan"] = l => l.Nan,
        ["izena"] = l => l.IzenOsoa,
        ["lanpostua"] = l => l.Lanpostua,
        ["egoera"] = l => l.Egoera
    };

    /// <summary>
    /// Pantaila hasieratu eta taulen goiburuetan ordenatzeko klik bikoitza gehitu.
    /// </summary>
    public DepartamentuakPage()
    {
        InitializeComponent();

        // Goiburuak: klik bikoitzez A-Z / Z-A
        departamentuOrdena = new GoiburuOrdena(DepartamentuaBerrantolatu);
        departamentuOrdena.Gehitu("kodea", kodeaGoiburua);
        departamentuOrdena.Gehitu("izena", depIzenaGoiburua);
        departamentuOrdena.Gehitu("kokapena", kokapenaGoiburua);
        departamentuOrdena.Gehitu("arduraduna", arduradunaGoiburua);
        departamentuOrdena.Gehitu("langileak", langileKopuruaGoiburua);

        langileOrdena = new GoiburuOrdena(LangileakErakutsi);
        langileOrdena.Gehitu("nan", nanGoiburua);
        langileOrdena.Gehitu("izena", langIzenaGoiburua);
        langileOrdena.Gehitu("lanpostua", lanpostuaGoiburua);
        langileOrdena.Gehitu("egoera", egoeraGoiburua);

        SizeChanged += (_, _) => Egokitu();
        eskuinScroll.SizeChanged += (_, _) => EskuinAltueraEgokitu();
    }

    // ---------- Diseinu moldagarria (mugikorrak) ----------

    /// <summary>
    /// Diseinua orriaren zabaleraren arabera egokitu: pantaila estuetan zutabe bakarra
    /// (zerrenda edo formularioa, ez biak batera) eta errenkada laburragoak.
    /// </summary>
    public void Egokitu()
    {
        // Menua ezkutuan badago, nabigazio-barra behar da (hanburgesa-botoia eta izenburua)
        bool barra = Diseinua.MenuMugikorra;
        Shell.SetNavBarIsVisible(this, barra);
        izenburuaBlokea.IsVisible = !barra;

        bool estua = Diseinua.Estua(this);
        if (estua != estuaZen)
        {
            estuaZen = estua;

            erroa.Padding = estua ? new Thickness(12) : new Thickness(28);
            erroa.RowSpacing = estua ? 12 : 24;

            edukiaGrid.ColumnDefinitions = Diseinua.Zutabeak(estua ? "*" : "3*,2*");
            edukiaGrid.ColumnSpacing = estua ? 0 : 24;
            Grid.SetColumn(eskuinScroll, estua ? 0 : 1);
            Diseinua.PaddingaEzarri(zerrendaPanel, estua ? new Thickness(12) : null);

            // Departamentuen taula: pantaila estuetan Izena eta Langileak (kodea, kokapena eta arduraduna izenaren azpian)
            Diseinua.GoiburuaEgokitu(depGoiburua, estua, "90,*,*,*,90", "*,90",
                new[] { kodeaGoiburua, depIzenaGoiburua, kokapenaGoiburua, arduradunaGoiburua, langileKopuruaGoiburua },
                new[] { depIzenaGoiburua, langileKopuruaGoiburua });
            departamentuZerrenda.ItemTemplate = (DataTemplate)Resources[estua ? "DepartamentuTxantiloiEstua" : "DepartamentuTxantiloiZabala"];

            // Departamentuko langileak: pantaila estuetan Izena eta Egoera (NAN eta lanpostua izenaren azpian)
            Diseinua.GoiburuaEgokitu(langGoiburua, estua, "100,*,*,80,44", "*,80,44",
                new[] { nanGoiburua, langIzenaGoiburua, lanpostuaGoiburua, egoeraGoiburua },
                new[] { langIzenaGoiburua, egoeraGoiburua });
            langileZerrenda.ItemTemplate = (DataTemplate)Resources[estua ? "LangileTxantiloiEstua" : "LangileTxantiloiZabala"];

            // Pantaila estuetan eskuineko zatia "scroll"-arekin: langileen zerrendak altuera finkoa du
            eskuinekoPanela.RowDefinitions = new RowDefinitionCollection
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(estua ? GridLength.Auto : GridLength.Star)
            };
            eskuinekoPanela.RowSpacing = estua ? 12 : 24;
            langileZerrenda.HeightRequest = estua ? 320 : -1;
            eskuinScroll.VerticalScrollBarVisibility = estua ? ScrollBarVisibility.Default : ScrollBarVisibility.Never;

            berriaEstuaBtn.IsVisible = estua;
            atzeraBtn.IsVisible = estua;
        }

        EskuinAltueraEgokitu();
        PanelakEgokitu();
    }

    /// <summary>
    /// Pantaila zabaletan eskuineko zatiak ScrollView-aren altuera bera du (langileen zerrendak gainerako tartea hartzen du).
    /// </summary>
    void EskuinAltueraEgokitu()
    {
        if (estuaZen == true)
            eskuinekoPanela.HeightRequest = -1;
        else if (eskuinScroll.Height > 0)
            eskuinekoPanela.HeightRequest = eskuinScroll.Height;
    }

    /// <summary>
    /// Pantaila estuetan zerrenda edo formularioa erakutsi (ez biak batera).
    /// </summary>
    void PanelakEgokitu()
    {
        bool estua = estuaZen == true;
        zerrendaPanel.IsVisible = !estua || !formularioaIrekita;
        eskuinScroll.IsVisible = !estua || formularioaIrekita;
    }

    /// <summary>
    /// Pantaila estuetan formularioa ireki (goitik hasita).
    /// </summary>
    void FormularioaIreki()
    {
        formularioaIrekita = true;
        PanelakEgokitu();
        if (estuaZen == true)
            _ = eskuinScroll.ScrollToAsync(0, 0, false);
    }

    /// <summary>
    /// Pantaila estuetan zerrendara itzuli.
    /// </summary>
    void ZerrendaraItzuli()
    {
        formularioaIrekita = false;
        PanelakEgokitu();
    }

    /// <summary>
    /// "+ Berria" botoia (pantaila estuetan, zerrendaren goiburuan): formulario hutsa ireki.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void BerriaEstua_Clicked(object sender, EventArgs e)
    {
        Garbitu();
        FormularioaIreki();
    }

    /// <summary>
    /// "‹ Zerrendara" botoia (pantaila estuetan): formularioa itxi eta zerrendara itzuli.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Atzera_Clicked(object sender, EventArgs e)
    {
        Garbitu();
        ZerrendaraItzuli();
    }

    /// <summary>
    /// Android-eko atzera botoia: formularioa irekita badago (pantaila estuetan), zerrendara itzuli.
    /// </summary>
    /// <returns>true atzera botoia pantailan bertan kudeatu bada (panela itxi da); false bestela, sistemaren ohiko portaera erabiltzeko.</returns>
    protected override bool OnBackButtonPressed()
    {
        if (estuaZen == true && formularioaIrekita)
        {
            Atzera_Clicked(this, EventArgs.Empty);
            return true;
        }
        return base.OnBackButtonPressed();
    }

    /// <summary>
    /// Pantaila agertzean zerrenda eguneratu; Langileak pantailatik etorri bada, departamentu hori aukeratu.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();

        ZerrendaEguneratu();

        // Langileak pantailatik etorri bada, langilearen departamentua aukeratu
        var d = DatuZerbitzua.AukeratutakoDepartamentua;
        DatuZerbitzua.AukeratutakoDepartamentua = null;
        if (d != null)
        {
            departamentuZerrenda.SelectedItem = d;
            Kargatu(d);
            FormularioaIreki();
        }
        else
        {
            Garbitu();
            ZerrendaraItzuli();
        }
    }

    /// <summary>
    /// Departamentuen zerrenda kargatu, goiburuan aukeratutako ordenan.
    /// </summary>
    void ZerrendaEguneratu()
    {
        departamentuZerrenda.ItemsSource = departamentuOrdena
            .Ordenatu(DatuZerbitzua.Departamentuak, DepartamentuGakoak).ToList();
    }

    /// <summary>
    /// Goiburuko ordena aldatzean: zerrenda berriro kalkulatu eta aukeratutako departamentua mantendu
    /// (formularioko datuak galdu ez daitezen, aukeraketa-gertaera ez da kargatzen)
    /// </summary>
    void DepartamentuaBerrantolatu()
    {
        zerrendaEguneratzen = true;
        ZerrendaEguneratu();
        if (unekoa != null && DatuZerbitzua.Departamentuak.Contains(unekoa))
            departamentuZerrenda.SelectedItem = unekoa;
        Dispatcher.Dispatch(() => zerrendaEguneratzen = false);
    }

    /// <summary>
    /// Aukeratutako departamentuko langileak, goiburuan aukeratutako ordenan.
    /// </summary>
    void LangileakErakutsi()
    {
        if (unekoa == null)
        {
            langileZerrenda.ItemsSource = null;
            return;
        }

        var langileak = DatuZerbitzua.Langileak.Where(l => l.Departamentua == unekoa);
        langileZerrenda.ItemsSource = langileOrdena.Ordenatu(langileak, LangileGakoak).ToList();
    }

    /// <summary>
    /// Formularioa hutsik utzi (departamentu berria)
    /// </summary>
    void Garbitu()
    {
        unekoa = null;
        departamentuZerrenda.SelectedItem = null;
        formularioTitulua.Text = "Departamentu berria";
        izenaEntry.Text = "";
        kodeaEntry.Text = "";
        kokapenaEntry.Text = "";
        ArduradunakKargatu(null);
        langileZerrenda.ItemsSource = null;
        Egiaztatu();
    }

    /// <summary>
    /// Departamentuaren datuak eta bertako langileak erakutsi.
    /// </summary>
    /// <param name="d">Formularioan erakutsi beharreko departamentua.</param>
    void Kargatu(Departamentua d)
    {
        unekoa = d;
        formularioTitulua.Text = "Departamentua editatu";
        izenaEntry.Text = d.Izena;
        kodeaEntry.Text = d.Kodea;
        kokapenaEntry.Text = d.Kokapena;
        ArduradunakKargatu(d);
        LangileakErakutsi();
        Egiaztatu();
    }

    /// <summary>
    /// Arduraduna aukeratzeko zerrenda: departamentuan lanean ari diren langileak.
    /// Lehen aukera beti "Arduradunik gabe" da, beraz zerrenda ez da inoiz hutsik geratzen.
    /// </summary>
    /// <param name="d">Arduradunen zerrenda kargatu beharreko departamentua (null: departamentu berria, hautagairik gabe).</param>
    void ArduradunakKargatu(Departamentua? d)
    {
        hautagaiak = d == null
            ? new List<Langilea>()
            : DatuZerbitzua.Langileak.Where(l => l.Departamentua == d && (l.Aktiboa || l == d.Arduraduna)).ToList();

        var izenak = new List<string> { "Arduradunik gabe" };
        izenak.AddRange(hautagaiak.Select(l => $"{l.IzenOsoa} ({l.Nan})"));
        arduradunaPicker.ItemsSource = izenak;

        int aukera = d?.Arduraduna != null ? hautagaiak.IndexOf(d.Arduraduna) : -1;
        // "Picker"-eko 0. aukera "Arduradunik gabe" da; horregatik +1
        arduradunaPicker.SelectedIndex = aukera + 1;

        arduradunaPicker.IsEnabled = hautagaiak.Count > 0;

        // Arduraduna bajan jarri bada, beste langile aktibo bat aukeratzeko abisua
        bool faltaDa = d?.ArduradunaFaltaDa == true;
        arduradunaAbisua.IsVisible = faltaDa;
        arduradunaAbisua.Text = faltaDa
            ? $"⚠ {d!.ArduradunBajaIzena} arduraduna bajan jarri da eta kendu egin da. Aukeratu departamentuko beste langile aktibo bat."
            : "";
        arduradunaOharra.Text = d == null
            ? "Departamentua gorde ondoren, bertako langileen artean aukeratu ahal izango da."
            : hautagaiak.Count > 0
                ? "Aukeratu departamentu honetan lan egiten duen langile bat."
                : DatuZerbitzua.Langileak.Any(l => l.Departamentua == d)
                    ? "Departamentuko langile guztiak Baja egoeran daude. Arduraduna aktibo egon behar da."
                    : "Departamentu honetan ez dago langilerik. Esleitu langileak Langileak pantailan.";
    }

    /// <summary>
    /// Departamentu bat aukeratzean: datuak eta bertako langileak erakutsi.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Departamentua_Aukeratuta(object sender, SelectionChangedEventArgs e)
    {
        if (zerrendaEguneratzen) return;
        if (e.CurrentSelection.FirstOrDefault() is not Departamentua d) return;
        Kargatu(d);
        FormularioaIreki();
    }

    /// <summary>
    /// Berria botoia: formularioa garbitu departamentu berri bat sortzeko.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Berria_Clicked(object sender, EventArgs e) => Garbitu();

    /// <summary>
    /// Eremu bat aldatzean berriro egiaztatu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Eremua_Aldatuta(object sender, EventArgs e) => Egiaztatu();

    /// <summary>
    /// Errore-mezua erakutsi (null bada ezkutatu).
    /// </summary>
    /// <param name="etiketa">Errorea erakusteko etiketa.</param>
    /// <param name="errorea">Errore-mezua, edo null ezkutatzeko.</param>
    static void ErroreaErakutsi(Label etiketa, string? errorea)
    {
        etiketa.Text = errorea ?? "";
        etiketa.IsVisible = errorea != null;
    }

    /// <summary>
    /// Eremuak egiaztatu; Gorde botoia aktibatu edo desaktibatu.
    /// </summary>
    /// <returns>true Gorde botoia aktibatuta geratu bada (eremu guztiak zuzenak dira); false bestela.</returns>
    bool Egiaztatu()
    {
        string izena = (izenaEntry.Text ?? "").Trim();
        string kodea = Balidazioa.KodeaNormalizatu(kodeaEntry.Text);

        string? izenaErr = izena == "" ? null : Balidazioa.DepartamentuIzena(izena);
        string? kodeaErr = kodea == "" ? null : Balidazioa.DepartamentuKodea(kodea);

        // Kodeak bakarra izan behar du
        if (kodea != "" && kodeaErr == null
            && DatuZerbitzua.Departamentuak.Any(d => d != unekoa && d.Kodea.Equals(kodea, StringComparison.OrdinalIgnoreCase)))
            kodeaErr = "Kode hori beste departamentu batek erabiltzen du.";

        string? kokapenaErr = Balidazioa.Kokapena(kokapenaEntry.Text);

        ErroreaErakutsi(izenaErrorea, izenaErr);
        ErroreaErakutsi(kodeaErrorea, kodeaErr);
        ErroreaErakutsi(kokapenaErrorea, kokapenaErr);

        gordeBtn.IsEnabled = izena != "" && kodea != "" && izenaErr == null && kodeaErr == null && kokapenaErr == null;
        ezabatuBtn.IsEnabled = unekoa != null;
        return gordeBtn.IsEnabled;
    }

    /// <summary>
    /// Gorde botoia: departamentua sortu edo aldatu eta arduraduna esleitu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Gorde_Clicked(object sender, EventArgs e)
    {
        if (!Egiaztatu()) return;

        var dep = unekoa ?? new Departamentua();
        dep.Izena = (izenaEntry.Text ?? "").Trim();
        dep.Kodea = Balidazioa.KodeaNormalizatu(kodeaEntry.Text);
        dep.Kokapena = (kokapenaEntry.Text ?? "").Trim();

        int aukera = arduradunaPicker.SelectedIndex;
        dep.Arduraduna = aukera > 0 && aukera <= hautagaiak.Count ? hautagaiak[aukera - 1] : null;

        // Arduradun berria aukeratu bada, bajaren abisua kendu
        if (dep.Arduraduna != null)
            dep.ArduradunBajaIzena = null;

        DatuZerbitzua.GordeDepartamentua(dep);

        ZerrendaEguneratu();
        departamentuZerrenda.SelectedItem = dep;
        Kargatu(dep);
    }

    /// <summary>
    /// Ezabatu botoia: langilerik ez badu eta erabiltzaileak baieztatzen badu, departamentua ezabatu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    async void Ezabatu_Clicked(object sender, EventArgs e)
    {
        if (unekoa == null)
        {
            await DisplayAlertAsync("Abisua", "Aukeratu departamentu bat.", "Ados");
            return;
        }

        // Langileak esleituta dituen departamentua ezin da ezabatu
        int langileKopurua = DatuZerbitzua.Langileak.Count(l => l.Departamentua == unekoa);
        if (langileKopurua > 0)
        {
            await DisplayAlertAsync("Abisua",
                $"Departamentu honek {langileKopurua} langile esleituta ditu, ezin da ezabatu. Aldatu lehenengo langileen departamentua.",
                "Ados");
            return;
        }

        bool baieztatu = await DisplayAlertAsync("Baieztatu",
            $"Ziur zaude \"{unekoa.Izena}\" ({unekoa.Kodea}) departamentua ezabatu nahi duzula? Ekintza hau ezin da desegin.",
            "Bai, ezabatu", "Ez");
        if (!baieztatu) return;

        DatuZerbitzua.EzabatuDepartamentua(unekoa);
        ZerrendaEguneratu();
        Garbitu();
        ZerrendaraItzuli();
    }

    /// <summary>
    /// Errenkadan klik bikoitza egitean edo gezia sakatzean: Langileak pantailara joan eta langile hori aukeratu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    async void Langilea_Ireki(object? sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not Langilea l) return;

        DatuZerbitzua.AukeratutakoLangilea = l;
        await Shell.Current.GoToAsync("//LangileakPage");
    }
}

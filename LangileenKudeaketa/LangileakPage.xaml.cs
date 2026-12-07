using System.Globalization;

namespace LangileenKudeaketa;

/// <summary>
/// Langileak pantaila: bilaketa eta iragazkiak, langileen zerrenda, fitxa, alta/aldaketa eta departamentu-aldaketak.
/// </summary>
public partial class LangileakPage : ContentPage, IEgokigarria
{
    /// <summary>
    /// Azken aldiz aplikatutako diseinua (null: oraindik ez da aplikatu; true: estua/mugikorra)
    /// </summary>
    bool? estuaZen;

    /// <summary>
    /// Bilatzailearen jatorrizko laguntza-testua (pantaila zabaletarako).
    /// </summary>
    readonly string bilaketaTestuLuzea;

    /// <summary>
    /// Estatistika-txartelen jatorrizko izenak (pantaila estuetan izen laburrak erabiltzen dira).
    /// </summary>
    readonly Dictionary<Label, string> estatistikaIzenak = new();

    /// <summary>
    /// Nabigazio-barrako "+ Berria" botoia (menua ezkutuan dagoenean).
    /// </summary>
    readonly ToolbarItem berriaTresna;

    /// <summary>
    /// Aukeratutako langilea (aldatzen ari bagara, aldatzen ari dena)
    /// </summary>
    Langilea? unekoa;

    /// <summary>
    /// true: alta-panela langile bat aldatzeko erabiltzen ari da.
    /// </summary>
    bool editatzen;

    /// <summary>
    /// true: azpimenuaren aukerak berrezartzen ari gara (ez bilatu berriro)
    /// </summary>
    bool berriztatzen;

    /// <summary>
    /// true: zerrenda goiburuaren ordenarekin berriro kalkulatzen ari gara (panela ez aldatu)
    /// </summary>
    bool zerrendaBerrantolatzen;

    // Goiburuetan klik bikoitzez ordenatzeko
    readonly GoiburuOrdena goiburuOrdena;
    readonly GoiburuOrdena historikoOrdena;

    /// <summary>
    /// Langileen taulako zutabe bakoitzaren arabera ordenatzeko balioak.
    /// </summary>
    static readonly Dictionary<string, Func<Langilea, object>> LangileGakoak = new()
    {
        ["nan"] = l => l.Nan,
        ["izena"] = l => l.IzenOsoa,
        ["lanpostua"] = l => l.Lanpostua,
        ["departamentua"] = l => l.DepartamentuIzena,
        ["herria"] = l => l.Herria,
        ["soldata"] = l => l.Soldata,
        ["egoera"] = l => l.Egoera
    };

    /// <summary>
    /// Historikoaren taulako zutabe bakoitzaren arabera ordenatzeko balioak.
    /// </summary>
    static readonly Dictionary<string, Func<DepartamentuAldaketa, object>> HistorikoGakoak = new()
    {
        ["data"] = a => a.Data,
        ["aurrekoa"] = a => a.AurrekoDepartamentua,
        ["berria"] = a => a.DepartamentuBerria
    };

    // Iragazteko menu nagusiko aukerak (ordenatzeko, taularen goiburuan klik bikoitza)
    const string BatEreEz = "Iragazkirik gabe";
    const string IragaziSoldata = "Soldata";
    const string IragaziHerria = "Herria";
    const string IragaziLanpostua = "Lanpostua";
    const string IragaziDepartamentua = "Departamentua";

    // Azpimenuetako aukerak (soldataren "slider"-ak 50 €-ko pausoetan mugitzen dira)
    const double SoldataPausoa = 50;
    const string HerriGuztiak = "Herri guztiak";
    const string LanpostuGuztiak = "Lanpostu guztiak";
    const string DepartamentuGuztiak = "Departamentu guztiak";
    const string EgoeraGuztiak = "Guztiak";
    const string EgoeraAktiboak = "Aktiboak";
    const string EgoeraBajakoak = "Bajakoak";

    /// <summary>
    /// Pantaila hasieratu: goiburuen ordena, "picker"-en aukerak eta daten mugak.
    /// Androiden, hatza sakatzen den bitartean estatistika-txartelei ertz urdina jartzen zaie (Windowseko "hover"-a bezala).
    /// </summary>
    public LangileakPage()
    {
        InitializeComponent();

#if ANDROID
        // Mugikorrean ez dago sagurik: hatza txartelaren gainean dagoen bitartean ertz urdina erakusten da (Windowsen "hover"-a bezala)
        foreach (var txartela in estatistikakGrid.Children.OfType<Border>())
        {
            if (!txartela.GestureRecognizers.OfType<PointerGestureRecognizer>().Any())
                continue;
            txartela.HandlerChanged += (_, _) =>
            {
                if (txartela.Handler?.PlatformView is not Android.Views.View ikuspegia)
                    return;
                ikuspegia.Touch += (_, e) =>
                {
                    switch (e.Event?.Action)
                    {
                        case Android.Views.MotionEventActions.Down:
                            Txartela_SaguaGainean(txartela, EventArgs.Empty);
                            break;
                        case Android.Views.MotionEventActions.Up:
                        case Android.Views.MotionEventActions.Cancel:
                            Txartela_SaguaKanpoan(txartela, EventArgs.Empty);
                            break;
                    }
                    // Ez da ukitzea kontsumitzen: klik-ak (iragazkiak) lehen bezala funtzionatzen du
                    e.Handled = false;
                };
            };
        }
#endif

        // Goiburuak: klik bikoitzez A-Z / Z-A
        goiburuOrdena = new GoiburuOrdena(GoiburuaAldatuta);
        goiburuOrdena.Gehitu("nan", nanGoiburua);
        goiburuOrdena.Gehitu("izena", izenaGoiburua);
        goiburuOrdena.Gehitu("lanpostua", lanpostuaGoiburua);
        goiburuOrdena.Gehitu("departamentua", departamentuaGoiburua);
        goiburuOrdena.Gehitu("herria", herriaGoiburua);
        goiburuOrdena.Gehitu("soldata", soldataGoiburua);
        goiburuOrdena.Gehitu("egoera", egoeraGoiburua);

        historikoOrdena = new GoiburuOrdena(HistorikoaErakutsi);
        historikoOrdena.Gehitu("data", dataGoiburua);
        historikoOrdena.Gehitu("aurrekoa", aurrekoaGoiburua);
        historikoOrdena.Gehitu("berria", berriaGoiburua);

        egoeraPicker.ItemsSource = new List<string> { "Aktiboa", "Baja" };
        iragazkiPicker.ItemsSource = new List<string>
            { BatEreEz, IragaziSoldata, IragaziHerria, IragaziLanpostua, IragaziDepartamentua };
        iragazkiPicker.SelectedIndex = 0;

        egoeraIragazkiPicker.ItemsSource = new List<string> { EgoeraGuztiak, EgoeraAktiboak, EgoeraBajakoak };
        egoeraIragazkiPicker.SelectedIndex = 0;

        // Kontratazio-data eta jaiotze-data ezin dira etorkizunekoak izan
        kontratazioDataPicker.MaximumDate = DateTime.Today;
        jaiotzeDataPicker.MaximumDate = DateTime.Today;

        bilaketaTestuLuzea = bilatzaileaEntry.Placeholder;
        berriaTresna = new ToolbarItem { Text = "+ Berria" };
        berriaTresna.Clicked += (s, e) => Berria_Clicked(this, e);
        SizeChanged += (_, _) => Egokitu();
    }

    // ---------- Diseinu moldagarria (mugikorrak) ----------

    /// <summary>
    /// Diseinua orriaren zabaleraren arabera egokitu: pantaila estuetan zutabe bakarra
    /// (zerrenda edo fitxa, ez biak batera), errenkada laburragoak eta formularioak zutabe bakarrean.
    /// </summary>
    public void Egokitu()
    {
        // Menua ezkutuan badago, nabigazio-barra behar da (hanburgesa-botoia eta izenburua)
        bool barra = Diseinua.MenuMugikorra;
        Shell.SetNavBarIsVisible(this, barra);
        izenburuaBlokea.IsVisible = !barra;

        // Nabigazio-barra badago, "+ Berria" botoia bertan (tokia aurrezteko)
        if (barra && !ToolbarItems.Contains(berriaTresna)) ToolbarItems.Add(berriaTresna);
        else if (!barra) ToolbarItems.Remove(berriaTresna);

        bool estua = Diseinua.Estua(this);
        if (estua != estuaZen)
        {
            estuaZen = estua;

            erroa.Padding = estua ? new Thickness(12) : new Thickness(28);
            erroa.RowSpacing = estua ? 12 : 24;
            berriaBtn.Text = estua ? "+ Berria" : "+ Langile berria";

            // Estatistikak: pantaila estuetan txartel txikiak, izen laburrekin eta zenbaki txikiagoekin
            estatistikakGrid.ColumnSpacing = estua ? 6 : 16;
            string[] izenLaburrak = { "Guztiak", "Aktiboak", "Bajak", "Dept." };
            var txartelak = estatistikakGrid.Children.OfType<Border>().ToList();
            for (int i = 0; i < txartelak.Count; i++)
            {
                Diseinua.PaddingaEzarri(txartelak[i], estua ? new Thickness(8, 6) : null);
                if (txartelak[i].Content is not VerticalStackLayout edukia
                    || edukia.Children.ElementAtOrDefault(0) is not Label izena
                    || edukia.Children.ElementAtOrDefault(1) is not Label zenbakia) continue;

                estatistikaIzenak.TryAdd(izena, izena.Text);
                izena.Text = estua && i < izenLaburrak.Length ? izenLaburrak[i] : estatistikaIzenak[izena];
                if (estua) zenbakia.FontSize = 22;
                else zenbakia.ClearValue(Label.FontSizeProperty);
            }

            // Edukia: zerrenda eta fitxa ondoz ondo, edo bakarra
            edukiaGrid.ColumnDefinitions = Diseinua.Zutabeak(estua ? "*" : "3*,2*");
            edukiaGrid.ColumnSpacing = estua ? 0 : 24;
            Grid.SetColumn(eskuinekoPanela, estua ? 0 : 1);

            Diseinua.PaddingaEzarri(zerrendaPanel, estua ? new Thickness(12) : null);
            zerrendaGrid.RowSpacing = estua ? 12 : 18;
            bilaketaGrid.ColumnDefinitions = Diseinua.Zutabeak(estua ? "*,120" : "*,150");
            bilatzaileaEntry.Placeholder = estua ? "Bilatu..." : bilaketaTestuLuzea;
            iragaziGrid.ColumnDefinitions = Diseinua.Zutabeak(estua ? "*,*" : "170,300");
            iragaziGrid.HorizontalOptions = estua ? LayoutOptions.Fill : LayoutOptions.Start;

            // Taula: pantaila estuetan Izena, Soldata eta Egoera soilik (lanpostua eta departamentua izenaren azpian)
            Diseinua.GoiburuaEgokitu(taulaGoiburua, estua, "110,*,*,*,*,110,90", "*,90,80",
                new[] { nanGoiburua, izenaGoiburua, lanpostuaGoiburua, departamentuaGoiburua, herriaGoiburua, soldataGoiburua, egoeraGoiburua },
                new[] { izenaGoiburua, soldataGoiburua, egoeraGoiburua });
            langileZerrenda.ItemTemplate = (DataTemplate)Resources[estua ? "LangileTxantiloiEstua" : "LangileTxantiloiZabala"];

            // Alta-formularioa: bi zutabe edo bat
            Diseinua.Berrantolatu(altaPertsonalGrid, estua ? 1 : null);
            Diseinua.Berrantolatu(altaLanGrid, estua ? 1 : null);

            atzeraXehetasunBtn.IsVisible = estua;
            atzeraAltaBtn.IsVisible = estua;
        }

        PanelakEgokitu();
    }

    /// <summary>
    /// Pantaila estuetan zerrenda edo fitxa/formularioa erakutsi (ez biak batera).
    /// </summary>
    void PanelakEgokitu()
    {
        bool estua = estuaZen == true;
        bool irekita = xehetasunPanel.IsVisible || altaPanel.IsVisible;

        zerrendaPanel.IsVisible = !estua || !irekita;
        eskuinekoPanela.IsVisible = !estua || irekita;
        // Nabigazio-barra badago, izenburua eta "+ Berria" bertan daude: goiburua ez da behar
        goiburuaGrid.IsVisible = !Shell.GetNavBarIsVisible(this) && (!estua || !irekita);
        estatistikakGrid.IsVisible = !estua || !irekita;
    }

    /// <summary>
    /// "‹ Zerrendara" botoia (pantaila estuetan): fitxa itxi eta zerrendara itzuli.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Atzera_Clicked(object sender, EventArgs e)
    {
        unekoa = null;
        editatzen = false;
        // Aukeraketa kendu, langile bera berriro sakatzean fitxa ireki dadin
        langileZerrenda.SelectedItem = null;
        Panelak(false, false);
    }

    /// <summary>
    /// Android-eko atzera botoia: fitxa edo formularioa irekita badago (pantaila estuetan), zerrendara itzuli.
    /// </summary>
    /// <returns>true atzera botoia pantailan bertan kudeatu bada (panela itxi da); false bestela, sistemaren ohiko portaera erabiltzeko.</returns>
    protected override bool OnBackButtonPressed()
    {
        if (estuaZen == true && altaPanel.IsVisible)
        {
            Utzi_Clicked(this, EventArgs.Empty);
            return true;
        }
        if (estuaZen == true && xehetasunPanel.IsVisible)
        {
            Atzera_Clicked(this, EventArgs.Empty);
            return true;
        }
        return base.OnBackButtonPressed();
    }

    /// <summary>
    /// Pantaila agertzean datuak eguneratu; Departamentuak pantailatik etorri bada, langile hori aukeratu.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();

        departamentuPicker.ItemsSource = DatuZerbitzua.Departamentuak.ToList();
        aldaketaPicker.ItemsSource = DatuZerbitzua.Departamentuak.ToList();

        // Herri eta lanpostu berriak azpimenuan agertzeko (aukeraketa mantenduz)
        AzpimenuaEguneratu(true);

        // Departamentuak pantailatik klik bikoitzez etorri bada, langile hori aukeratu
        var l = DatuZerbitzua.AukeratutakoLangilea;
        if (l != null)
        {
            DatuZerbitzua.AukeratutakoLangilea = null;
            bilatzaileaEntry.Text = "";
            // langilea zerrendan ager dadin, bilaketa eta iragazkiak kendu
            egoeraIragazkiPicker.SelectedIndex = 0;
            iragazkiPicker.SelectedIndex = 0;
            Bilatu();
            langileZerrenda.SelectedItem = l;
            Erakutsi(l);
        }
        else
        {
            Bilatu();

            // Langilea ezabatua izan bada edo ez dago zerrendan, panela garbitu
            if (unekoa != null && !DatuZerbitzua.Langileak.Contains(unekoa))
            {
                unekoa = null;
                Panelak(false, false);
            }
        }
    }

    // ---------- Bilaketa eta iragazkia ----------

    /// <summary>
    /// Bilatzailea edo egoera-iragazkia aldatzean berriro bilatu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Bilatu_Aldatuta(object sender, EventArgs e) => Bilatu();

    /// <summary>
    /// Bilatzailea eta iragazki guztiak aplikatu eta zerrenda goiburuko ordenan erakutsi.
    /// </summary>
    void Bilatu()
    {
        string testua = (bilatzaileaEntry.Text ?? "").Trim().ToLower();
        string egoeraIragazkia = egoeraIragazkiPicker.SelectedItem?.ToString() ?? EgoeraGuztiak;
        string iragazkia = iragazkiPicker.SelectedItem?.ToString() ?? BatEreEz;
        string azpimenua = azpimenuaPicker.SelectedItem?.ToString() ?? "";

        // Testua eremuan agertzen den (maiuskulak kontuan hartu gabe)
        bool Dago(string? eremua) => (eremua ?? "").ToLower().Contains(testua);

        // Azpimenuan aukeratutakoarekin bat datorren ("... guztiak" bada, denak)
        bool Bat(string balioa, string guztiak) => azpimenua == "" || azpimenua == guztiak
            || string.Equals(balioa, azpimenua, StringComparison.CurrentCultureIgnoreCase);

        var iragazita = DatuZerbitzua.Langileak.Where(l =>
        {
            // Bilatzaileak eremu guztietan bilatzen du: NAN, izena, abizenak, departamentua, lanpostua eta herria
            bool bilaketa = testua == ""
                || Dago(l.Nan) || Dago(l.Izena) || Dago(l.Abizenak)
                || Dago(l.DepartamentuIzena) || Dago(l.Lanpostua) || Dago(l.Herria);

            // Egoeraren iragazkia: aktiboak, bajakoak edo guztiak
            bool egoera = egoeraIragazkia switch
            {
                EgoeraAktiboak => l.Aktiboa,
                EgoeraBajakoak => !l.Aktiboa,
                _ => true
            };

            // Herria, departamentua edo lanpostua azpimenuan aukeratu bada, langile horiek soilik erakutsi
            bool taldea = iragazkia switch
            {
                IragaziHerria => Bat(l.Herria, HerriGuztiak),
                IragaziDepartamentua => Bat(l.DepartamentuIzena, DepartamentuGuztiak),
                IragaziLanpostua => Bat(l.Lanpostua, LanpostuGuztiak),
                _ => true
            };

            // Soldata aukeratu bada, "slider"-ek markatutako tartean dauden langileak soilik
            bool soldataTartean = iragazkia != IragaziSoldata
                || (l.Soldata >= (decimal)soldataSlidea.Behea && l.Soldata <= (decimal)soldataSlidea.Goia);

            return bilaketa && egoera && taldea && soldataTartean;
        });

        // Ordena taularen goiburuan klik bikoitzez aukeratzen da
        langileZerrenda.ItemsSource = goiburuOrdena.Ordenatu(iragazita, LangileGakoak).ToList();
        Estatistikak();
    }

    // ---------- Iragazi menua ----------

    /// <summary>
    /// Menu nagusia aldatzean azpimenuaren aukerak aldatu eta zerrenda berriro kalkulatu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Iragazkia_Aldatuta(object sender, EventArgs e)
    {
        if (berriztatzen) return;
        AzpimenuaEguneratu(false);
        Bilatu();
    }

    /// <summary>
    /// Azpimenuko aukera aldatzean zerrenda berriro kalkulatu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Azpimenua_Aldatuta(object sender, EventArgs e)
    {
        if (berriztatzen) return;
        Bilatu();
    }

    /// <summary>
    /// Azpimenuaren aukerak menu nagusiaren arabera sortu.
    /// Herria, Lanpostua eta Departamentua aukeratzean, dauden aukera guztiak (errepikatu gabe) agertzen dira.
    /// "balioaMantendu" = true bada, lehen aukeratutakoa berriro aukeratzen da (oraindik existitzen bada).
    /// </summary>
    /// <param name="balioaMantendu">true: lehen aukeratutakoa berriro aukeratzen da (oraindik badago); false: aukerarik gabe.</param>
    void AzpimenuaEguneratu(bool balioaMantendu)
    {
        string lehengoa = balioaMantendu ? (azpimenuaPicker.SelectedItem?.ToString() ?? "") : "";
        string iragazkia = iragazkiPicker.SelectedItem?.ToString() ?? BatEreEz;

        List<string> aukerak = iragazkia switch
        {
            IragaziHerria => new List<string> { HerriGuztiak }.Concat(Aukerak(DatuZerbitzua.Langileak.Select(l => l.Herria))).ToList(),
            IragaziLanpostua => new List<string> { LanpostuGuztiak }.Concat(Aukerak(DatuZerbitzua.Langileak.Select(l => l.Lanpostua))).ToList(),
            IragaziDepartamentua => new List<string> { DepartamentuGuztiak }.Concat(Aukerak(DatuZerbitzua.Departamentuak.Select(d => d.Izena))).ToList(),
            _ => new List<string>()
        };

        berriztatzen = true;
        try
        {
            azpimenuaPicker.ItemsSource = aukerak;
            azpimenuaPicker.SelectedIndex = aukerak.Count == 0 ? -1 : Math.Max(0, aukerak.IndexOf(lehengoa));
            azpimenuaPicker.IsVisible = aukerak.Count > 0;
            soldataTartea.IsVisible = iragazkia == IragaziSoldata;
        }
        finally
        {
            berriztatzen = false;
        }

        if (iragazkia == IragaziSoldata)
            SoldataTarteaPrestatu(balioaMantendu);
    }

    /// <summary>
    /// Tarte-"slider"-aren goiko muga: langileen soldata handiena, 50 €-ra borobilduta.
    /// "balioaMantendu" = true bada, aukeratutako tartea mantentzen da (muga barruan); bestela tarte osoa jartzen da.
    /// </summary>
    /// <param name="balioaMantendu">true: aukeratutako tartea mantentzen da (muga barruan); false: tarte osoa jartzen da.</param>
    void SoldataTarteaPrestatu(bool balioaMantendu)
    {
        decimal handiena = DatuZerbitzua.Langileak.Count == 0 ? 0 : DatuZerbitzua.Langileak.Max(l => l.Soldata);
        double goiMuga = Math.Max(SoldataPausoa, Math.Ceiling((double)handiena / SoldataPausoa) * SoldataPausoa);

        double lehengoMin = soldataSlidea.Behea;
        double lehengoMax = soldataSlidea.Goia;
        bool maximoanZegoen = lehengoMax >= soldataSlidea.Muga;

        soldataSlidea.Pausoa = SoldataPausoa;
        soldataSlidea.Ezarri(
            goiMuga,
            balioaMantendu ? Math.Min(lehengoMin, goiMuga) : 0,
            balioaMantendu && !maximoanZegoen ? Math.Min(lehengoMax, goiMuga) : goiMuga);

        SoldataTestuaEguneratu();
    }

    /// <summary>
    /// Soldata-tartearen testua eguneratu (adib.: 0 € - 2.800 €).
    /// </summary>
    void SoldataTestuaEguneratu()
        => soldataTestua.Text = $"{soldataSlidea.Behea:N0} € - {soldataSlidea.Goia:N0} €";

    /// <summary>
    /// Bolaren bat mugitzean: testua eguneratu eta zerrenda berriro kalkulatu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Soldata_Aldatuta(object? sender, EventArgs e)
    {
        SoldataTestuaEguneratu();
        Bilatu();
    }

    /// <summary>
    /// Azpimenuko aukerak: hutsik ez daudenak, errepikatu gabe eta alfabetikoki.
    /// </summary>
    static IEnumerable<string> Aukerak(IEnumerable<string> balioak) => balioak
        .Select(b => b.Trim())
        .Where(b => b != "")
        .Distinct(StringComparer.CurrentCultureIgnoreCase)
        .OrderBy(b => b, StringComparer.CurrentCultureIgnoreCase);

    /// <summary>
    /// Eskuineko panela: hutsik, xehetasunak edo alta/aldaketa.
    /// </summary>
    /// <param name="xehetasuna">true: langilearen xehetasun-panela erakutsi.</param>
    /// <param name="alta">true: alta/aldaketa formularioa erakutsi.</param>
    void Panelak(bool xehetasuna, bool alta)
    {
        xehetasunPanel.IsVisible = xehetasuna;
        altaPanel.IsVisible = alta;
        hutsaPanel.IsVisible = !xehetasuna && !alta;
        PanelakEgokitu();
    }

    // ---------- Aktiboak eta Bajakoak txartelak ----------

    /// <summary>
    /// Txartelean klik: egoera horretako langileak soilik erakutsi (berriro klik eginez gero, guztiak)
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Aktiboak_Klik(object sender, EventArgs e) => EgoeraTxartelaAukeratu(EgoeraAktiboak);

    /// <summary>
    /// Langile guztiak txartelean klik: aktiboak eta bajakoak erakutsi.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Guztiak_Klik(object sender, EventArgs e) => egoeraIragazkiPicker.SelectedItem = EgoeraGuztiak;

    /// <summary>
    /// Bajakoak txartelean klik: bajan daudenak soilik (berriro klik eginez gero, guztiak).
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Bajakoak_Klik(object sender, EventArgs e) => EgoeraTxartelaAukeratu(EgoeraBajakoak);

    /// <summary>
    /// Egoera-iragazkia txartelaren arabera jarri; aukeratuta bazegoen, guztiak erakutsi.
    /// </summary>
    /// <param name="egoera">Txartelari dagokion egoera (aktiboak edo bajakoak).</param>
    void EgoeraTxartelaAukeratu(string egoera)
    {
        string unekoa = egoeraIragazkiPicker.SelectedItem?.ToString() ?? EgoeraGuztiak;
        // Egoera-iragazkia aldatzean Bilatu() berez exekutatzen da
        egoeraIragazkiPicker.SelectedItem = unekoa == egoera ? EgoeraGuztiak : egoera;
    }

    /// <summary>
    /// Sagua gainean jartzean ertza urdinez markatu, klik egin daitekeela ikusteko.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Txartela_SaguaGainean(object sender, EventArgs e)
    {
        if (sender is Border txartela)
            txartela.Stroke = new SolidColorBrush(Color.FromArgb("#2563EB"));
    }

    /// <summary>
    /// Sagua ateratzean estiloko ertza berreskuratu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Txartela_SaguaKanpoan(object sender, EventArgs e)
    {
        if (sender is Border txartela)
            txartela.ClearValue(Border.StrokeProperty);
    }

    /// <summary>
    /// Goiko txartelen zenbakiak.
    /// </summary>
    void Estatistikak()
    {
        guztiraLabel.Text = DatuZerbitzua.Langileak.Count.ToString();
        aktiboakLabel.Text = DatuZerbitzua.Langileak.Count(l => l.Aktiboa).ToString();
        bajakLabel.Text = DatuZerbitzua.Langileak.Count(l => !l.Aktiboa).ToString();
        departamentuakLabel.Text = DatuZerbitzua.Departamentuak.Count.ToString();
    }

    // ---------- Langilearen datuak ----------

    /// <summary>
    /// Goiburuko ordena aldatzean: zerrenda berriro kalkulatu eta aukeratutako langilea mantendu.
    /// </summary>
    void GoiburuaAldatuta()
    {
        zerrendaBerrantolatzen = true;
        Bilatu();
        if (unekoa != null && DatuZerbitzua.Langileak.Contains(unekoa))
            langileZerrenda.SelectedItem = unekoa;
        Dispatcher.Dispatch(() => zerrendaBerrantolatzen = false);
    }

    /// <summary>
    /// Departamentu-aldaketen historikoa: berrienak lehen, edo goiburuan aukeratutako ordenan.
    /// </summary>
    void HistorikoaErakutsi()
    {
        if (unekoa == null)
        {
            historikoZerrenda.ItemsSource = null;
            return;
        }

        var zerrenda = unekoa.Historikoa.OrderByDescending(a => a.Data);
        historikoZerrenda.ItemsSource = historikoOrdena.Ordenatu(zerrenda, HistorikoGakoak).ToList();
    }

    /// <summary>
    /// Zerrendan langile bat aukeratzean bere fitxa erakutsi.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Langilea_Aukeratuta(object sender, SelectionChangedEventArgs e)
    {
        if (zerrendaBerrantolatzen) return;
        if (e.CurrentSelection.FirstOrDefault() is Langilea l)
            Erakutsi(l);
    }

    /// <summary>
    /// Langilearen fitxa eta departamentu-aldaketen historikoa erakutsi.
    /// </summary>
    /// <param name="l">Fitxan erakutsi beharreko langilea.</param>
    void Erakutsi(Langilea l)
    {
        unekoa = l;
        editatzen = false;
        xehetasunPanel.BindingContext = null;
        xehetasunPanel.BindingContext = l;
        HistorikoaErakutsi();

        // Departamentu-aldaketako aukeratzailean uneko departamentua agertzen da lehenespenez
        aldaketaPicker.SelectedItem = l.Departamentua;
        Panelak(true, false);
    }

    /// <summary>
    /// Departamentuaren ondoko gezia: Departamentuak pantaila ireki langilearen departamentua aukeratuta.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    async void Departamentuak_Clicked(object sender, EventArgs e)
    {
        DatuZerbitzua.AukeratutakoDepartamentua = unekoa?.Departamentua;
        await Shell.Current.GoToAsync("//DepartamentuakPage");
    }

    // ---------- Departamentu-aldaketa ----------

    /// <summary>
    /// Aldatu botoia: langilea aukeratutako departamentu berrira pasa.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    async void AldatuDepartamentua_Clicked(object sender, EventArgs e)
    {
        if (unekoa == null || aldaketaPicker.SelectedItem is not Departamentua berria)
        {
            await DisplayAlertAsync("Abisua", "Aukeratu departamentu berri bat.", "Ados");
            return;
        }

        if (berria == unekoa.Departamentua)
        {
            await DisplayAlertAsync("Abisua", "Langilea departamentu horretan dago jada.", "Ados");
            return;
        }

        var l = unekoa;
        DepartamentuaAldatu(l, berria);

        Bilatu();
        langileZerrenda.SelectedItem = l;
        Erakutsi(l);
    }

    /// <summary>
    /// Departamentua aldatu: historikoan gorde, arduraduna kendu (hala bazen) eta langilea gorde.
    /// </summary>
    /// <param name="l">Departamentuz aldatuko den langilea.</param>
    /// <param name="berria">Langilearen departamentu berria.</param>
    void DepartamentuaAldatu(Langilea l, Departamentua berria)
    {
        var zaharra = l.Departamentua;

        // Historikoan gorde: aurrekoa, berria eta data
        DatuZerbitzua.GehituAldaketa(l, new DepartamentuAldaketa
        {
            AurrekoDepartamentua = l.DepartamentuIzena,
            DepartamentuBerria = berria.Izena,
            Data = DateTime.Now
        });

        // Arduraduna bazen, ez da gehiago izango (arduraduna departamentuan lan egin behar du)
        if (zaharra != null && zaharra.Arduraduna == l)
        {
            zaharra.Arduraduna = null;
            DatuZerbitzua.GordeDepartamentua(zaharra);
        }

        l.Departamentua = berria;
        DatuZerbitzua.GordeLangilea(l);
    }

    // ---------- Ezabatu ----------

    /// <summary>
    /// Ezabatu botoia: baieztatu ondoren langilea eta bere historikoa ezabatu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    async void Ezabatu_Clicked(object sender, EventArgs e)
    {
        if (unekoa == null) return;

        var l = unekoa;
        bool baieztatu = await DisplayAlertAsync("Baieztatu",
            $"Ziur zaude {l.IzenOsoa} ({l.Nan}) langilea ezabatu nahi duzula? Ekintza hau ezin da desegin.",
            "Bai, ezabatu", "Ez");
        if (!baieztatu) return;

        DatuZerbitzua.EzabatuLangilea(l);

        unekoa = null;
        langileZerrenda.SelectedItem = null;
        // Ezabatutako langilearen herria edo lanpostua azpimenutik desagertu daiteke
        AzpimenuaEguneratu(true);
        Bilatu();
        Panelak(false, false);
    }

    // ---------- Alta eta aldaketa ----------

    /// <summary>
    /// Langile berria botoia: formularioa hutsik ireki.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Berria_Clicked(object sender, EventArgs e)
    {
        unekoa = null;
        editatzen = false;
        langileZerrenda.SelectedItem = null;
        altaTitulua.Text = "Langile berria";

        nanEntry.Text = "";
        izenaEntry.Text = "";
        abizenakEntry.Text = "";
        jaiotzeDataPicker.Date = new DateTime(2000, 1, 1);
        emailaEntry.Text = "";
        telefonoaEntry.Text = "";
        herriaEntry.Text = "";
        kontratazioDataPicker.Date = DateTime.Today;
        departamentuPicker.SelectedItem = null;
        lanpostuaEntry.Text = "";
        soldataEntry.Text = "";
        egoeraPicker.SelectedIndex = 0;

        Panelak(false, true);
        EgiaztatuAlta();
    }

    /// <summary>
    /// Aukeratutako langilearen datuak formularioan kargatu aldatzeko.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Editatu_Clicked(object sender, EventArgs e)
    {
        if (unekoa == null) return;

        var l = unekoa;
        editatzen = true;
        altaTitulua.Text = "Langilea editatu";

        nanEntry.Text = l.Nan;
        izenaEntry.Text = l.Izena;
        abizenakEntry.Text = l.Abizenak;
        jaiotzeDataPicker.Date = l.JaiotzeData;
        emailaEntry.Text = l.Emaila;
        telefonoaEntry.Text = l.Telefonoa;
        herriaEntry.Text = l.Herria;
        kontratazioDataPicker.Date = l.KontratazioData;
        departamentuPicker.SelectedItem = l.Departamentua;
        lanpostuaEntry.Text = l.Lanpostua;
        soldataEntry.Text = l.Soldata.ToString("0.##", CultureInfo.InvariantCulture);
        egoeraPicker.SelectedIndex = l.Aktiboa ? 0 : 1;

        Panelak(false, true);
        EgiaztatuAlta();
    }

    /// <summary>
    /// Utzi botoia: formularioa itxi eta aurreko panelera itzuli.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Utzi_Clicked(object sender, EventArgs e)
    {
        editatzen = false;
        Panelak(unekoa != null, false);
    }

    /// <summary>
    /// Formularioko eremu bat aldatzean berriro egiaztatu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    void Alta_Aldatuta(object sender, EventArgs e) => EgiaztatuAlta();

    /// <summary>
    /// Errore-mezua erakutsi (null bada ezkutatu)
    /// </summary>
    /// <param name="etiketa">Errorea erakusteko etiketa.</param>
    /// <param name="errorea">Errore-mezua, edo null ezkutatzeko.</param>
    static void ErroreaErakutsi(Label etiketa, string? errorea)
    {
        etiketa.Text = errorea ?? "";
        etiketa.IsVisible = errorea != null;
    }

    /// <summary>
    /// Nahitaezko eremuak eta baldintzak egiaztatu; Gorde botoia aktibatu edo desaktibatu.
    /// Eremu hutsek ez dute errorerik erakusten (nahitaezkoak dira, baina Gorde desaktibatuta geratzen da).
    /// </summary>
    /// <returns>true Gorde botoia aktibatuta geratu bada (eremu guztiak zuzenak dira); false bestela.</returns>
    bool EgiaztatuAlta()
    {
        string nan = (nanEntry.Text ?? "").Trim();
        string izena = (izenaEntry.Text ?? "").Trim();
        string abizenak = (abizenakEntry.Text ?? "").Trim();
        string emaila = (emailaEntry.Text ?? "").Trim();
        string lanpostua = (lanpostuaEntry.Text ?? "").Trim();

        bool beteta = nan != "" && izena != "" && abizenak != "" && emaila != "" && lanpostua != ""
            && departamentuPicker.SelectedItem != null;

        // NAN: formatua, letra eta bakarra izatea (aldatzen ari den langilea kenduta)
        string? nanErr = nan == "" ? null : Balidazioa.Nan(nan);
        if (nan != "" && nanErr == null)
        {
            string normalizatua = Balidazioa.NanNormalizatu(nan);
            if (DatuZerbitzua.Langileak.Any(l => l != unekoa && l.Nan.Equals(normalizatua, StringComparison.OrdinalIgnoreCase)))
                nanErr = "NAN hori jada existitzen da.";
        }

        string? izenaErr = izena == "" ? null : Balidazioa.Izena(izena);
        string? abizenakErr = abizenak == "" ? null : Balidazioa.Izena(abizenak);
        string? emailaErr = emaila == "" ? null : Balidazioa.Emaila(emaila);
        string? telefonoaErr = Balidazioa.Telefonoa(telefonoaEntry.Text);
        string? lanpostuaErr = lanpostua == "" ? null : Balidazioa.Lanpostua(lanpostua);
        // Herria aukerakoa da: hutsik badago ez du errorerik ematen
        string? herriaErr = Balidazioa.Herria(herriaEntry.Text);
        string? soldataErr = Balidazioa.Soldata(soldataEntry.Text);

        DateTime jaiotzea = jaiotzeDataPicker.Date ?? new DateTime(2000, 1, 1);
        DateTime kontratazioa = kontratazioDataPicker.Date ?? DateTime.Today;
        string? kontratazioErr = Balidazioa.KontratazioData(kontratazioa, jaiotzea);

        string? departamentuErr = DatuZerbitzua.Departamentuak.Count == 0
            ? "Ez dago departamenturik. Sortu bat Departamentuak pantailan."
            : null;

        ErroreaErakutsi(nanErrorea, nanErr);
        ErroreaErakutsi(izenaErrorea, izenaErr);
        ErroreaErakutsi(abizenakErrorea, abizenakErr);
        ErroreaErakutsi(emailaErrorea, emailaErr);
        ErroreaErakutsi(telefonoaErrorea, telefonoaErr);
        ErroreaErakutsi(lanpostuaErrorea, lanpostuaErr);
        ErroreaErakutsi(herriaErrorea, herriaErr);
        ErroreaErakutsi(soldataErrorea, soldataErr);
        ErroreaErakutsi(kontratazioErrorea, kontratazioErr);
        ErroreaErakutsi(departamentuErrorea, departamentuErr);

        bool erroreakDaude = new[]
        {
            nanErr, izenaErr, abizenakErr, emailaErr, telefonoaErr,
            lanpostuaErr, herriaErr, soldataErr, kontratazioErr, departamentuErr
        }.Any(e => e != null);

        gordeBtn.IsEnabled = beteta && !erroreakDaude;
        altaOharra.IsVisible = !gordeBtn.IsEnabled;
        return gordeBtn.IsEnabled;
    }

    /// <summary>
    /// Formularioko datuak langilearen objektuan kopiatu (departamentua izan ezik)
    /// </summary>
    /// <param name="l">Datuak jasoko dituen langilea.</param>
    /// <param name="soldata">Formularioko soldata, zenbaki bihurtuta.</param>
    void EremuakKopiatu(Langilea l, decimal soldata)
    {
        l.Nan = Balidazioa.NanNormalizatu(nanEntry.Text);
        l.Izena = izenaEntry.Text!.Trim();
        l.Abizenak = abizenakEntry.Text!.Trim();
        l.JaiotzeData = jaiotzeDataPicker.Date ?? new DateTime(2000, 1, 1);
        l.Emaila = emailaEntry.Text!.Trim();
        l.Telefonoa = Balidazioa.TelefonoaFormatu(telefonoaEntry.Text);
        l.Herria = (herriaEntry.Text ?? "").Trim();
        l.KontratazioData = kontratazioDataPicker.Date ?? DateTime.Today;
        l.Lanpostua = lanpostuaEntry.Text!.Trim();
        l.Soldata = soldata;
        l.Aktiboa = egoeraPicker.SelectedIndex == 0;
    }

    /// <summary>
    /// Gorde botoia: langilea sortu edo aldatu. Bajan jarri den arduraduna bada, kargutik kendu eta abisatu.
    /// </summary>
    /// <param name="sender">Gertaera piztu duen elementua.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    async void Gorde_Clicked(object sender, EventArgs e)
    {
        if (!EgiaztatuAlta()) return;

        Balidazioa.SoldataIrakurri(soldataEntry.Text, out decimal soldata);
        var departamentua = (Departamentua)departamentuPicker.SelectedItem!;

        Langilea l;
        // Bajagatik arduradunik gabe geratu diren departamentuak (amaieran abisatzeko)
        var arduradunGabekoak = new List<Departamentua>();
        if (editatzen && unekoa != null)
        {
            // Dagoen langilea aldatu
            l = unekoa;
            EremuakKopiatu(l, soldata);

            // Departamentua aldatu bada, historikoan gorde
            if (departamentua != l.Departamentua)
                DepartamentuaAldatu(l, departamentua);
            else
                DatuZerbitzua.GordeLangilea(l);

            // Bajan jarri bada, ezin da departamentuko arduraduna izaten jarraitu:
            // kendu egiten da eta bere izena gordetzen da Departamentuak pantailan abisua erakusteko
            if (!l.Aktiboa)
            {
                foreach (var d in DatuZerbitzua.Departamentuak.Where(d => d.Arduraduna == l).ToList())
                {
                    d.Arduraduna = null;
                    d.ArduradunBajaIzena = l.IzenOsoa;
                    DatuZerbitzua.GordeDepartamentua(d);
                    arduradunGabekoak.Add(d);
                }
            }
        }
        else
        {
            // Langile berria
            l = new Langilea();
            EremuakKopiatu(l, soldata);
            l.Departamentua = departamentua;
            DatuZerbitzua.GordeLangilea(l);
        }

        // Herri edo lanpostu berria azpimenuan ager dadin
        AzpimenuaEguneratu(true);
        Bilatu();
        langileZerrenda.SelectedItem = l;
        Erakutsi(l);

        if (arduradunGabekoak.Count > 0)
        {
            string izenak = string.Join(", ", arduradunGabekoak.Select(d => d.Izena));
            await DisplayAlertAsync("Arduradunik gabe",
                $"{l.IzenOsoa} {izenak} departamentuko arduraduna zen. Bajan jarri denez, arduradun kargutik kendu da.\n\n" +
                "Aukeratu beste langile aktibo bat Departamentuak pantailan.",
                "Ados");
        }
    }
}

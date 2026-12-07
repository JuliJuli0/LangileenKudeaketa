using Microsoft.Maui.Controls.Shapes;

namespace LangileenKudeaketa;

/// <summary>
/// Tarte-"slider"-a: lerro bakar bat bi bolarekin (ezkerrekoa = gutxienekoa, eskuinekoa = gehienekoa).
/// MAUI-k ez dauka horrelakorik, beraz saguaren gertaerekin egin dugu.
/// </summary>
public class TarteSlidea : ContentView
{
    // Kontrolaren neurriak (pixeletan)
    const double BolaTamaina = 22;
    const double LerroAltuera = 4;
    const double KontrolAltuera = 32;

    // Kontrolaren zatiak: edukiontzia, lerroa, aukeratutako tartea eta bi bolak
    readonly AbsoluteLayout kontainerra;
    readonly BoxView bidea;
    readonly BoxView aukeratua;
    readonly Border ezkerBola;
    readonly Border eskuinBola;

    /// <summary>
    /// Goiko muga (beheko muga beti 0 da)
    /// </summary>
    double muga = 100;

    /// <summary>
    /// Gutxienekoa.
    /// </summary>
    double behea;

    /// <summary>
    /// Gehienekoa.
    /// </summary>
    double goia = 100;

    /// <summary>
    /// Sagua sakatuta dagoen bitartean.
    /// </summary>
    bool arrastatzen;

    /// <summary>
    /// true: ezkerreko bola mugitzen ari da; false: eskuinekoa.
    /// </summary>
    bool ezkerrekoaMugitzen;

    /// <summary>
    /// Azken sakatzearen X posizioa (ukipen-arrastea hasteko).
    /// </summary>
    double? azkenPresioaX;

    /// <summary>
    /// Ukipen-arrastea hasi zen X posizioa (null: ez dago arrasterik).
    /// </summary>
    double? hasieraX;

    /// <summary>
    /// Balioak biribiltzeko pausoa.
    /// </summary>
    public double Pausoa { get; set; } = 50;

    /// <summary>
    /// Goiko muga.
    /// </summary>
    public double Muga => muga;

    /// <summary>
    /// Aukeratutako gutxieneko balioa.
    /// </summary>
    public double Behea => behea;

    /// <summary>
    /// Aukeratutako gehieneko balioa.
    /// </summary>
    public double Goia => goia;

    /// <summary>
    /// Erabiltzaileak bolaren bat mugitzean.
    /// </summary>
    public event EventHandler? TarteaAldatu;

    /// <summary>
    /// Kontrola sortu: lerroa, bi bolak eta saguaren gertaerak.
    /// </summary>
    public TarteSlidea()
    {
        bidea = new BoxView { CornerRadius = 2, HeightRequest = LerroAltuera, InputTransparent = true };
        bidea.SetAppThemeColor(BoxView.ColorProperty, Color.FromArgb("#CBD5E1"), Color.FromArgb("#334155"));

        aukeratua = new BoxView
        {
            CornerRadius = 2,
            HeightRequest = LerroAltuera,
            Color = Color.FromArgb("#2563EB"),
            InputTransparent = true
        };

        ezkerBola = BolaSortu();
        eskuinBola = BolaSortu();

        kontainerra = new AbsoluteLayout
        {
            HeightRequest = KontrolAltuera,
            // Ia ikusezina baina saguarekin klik egin daiteke (guztiz gardena bada ez du gertaerarik jasotzen)
            BackgroundColor = Color.FromArgb("#01000000")
        };
        kontainerra.Children.Add(bidea);
        kontainerra.Children.Add(aukeratua);
        kontainerra.Children.Add(ezkerBola);
        kontainerra.Children.Add(eskuinBola);
        kontainerra.SizeChanged += (_, _) => Kokatu();

        var sagua = new PointerGestureRecognizer();
        sagua.PointerPressed += (_, e) =>
        {
            if (e.GetPosition(kontainerra) is not Point p) return;
            azkenPresioaX = p.X;
            arrastatzen = true;
            ezkerrekoaMugitzen = EzkerrekoaHautatu(p.X);
            Mugitu(p.X);
        };
        sagua.PointerMoved += (_, e) =>
        {
            if (!arrastatzen) return;
            if (e.GetPosition(kontainerra) is Point p)
                Mugitu(p.X);
        };
        sagua.PointerReleased += (_, _) => arrastatzen = false;
        sagua.PointerExited += (_, _) => arrastatzen = false;
        kontainerra.GestureRecognizers.Add(sagua);

        // Ukipen-pantailak (mugikorrak): hatza arrastatzean. Hasierako puntua PointerPressed-ek gordetzen du
        var arrastea = new PanGestureRecognizer();
        arrastea.PanUpdated += (_, e) =>
        {
            switch (e.StatusType)
            {
                case GestureStatus.Started:
                    hasieraX = azkenPresioaX;
                    break;
                case GestureStatus.Running:
                    if (hasieraX is double x)
                        Mugitu(x + e.TotalX);
                    break;
                default:
                    hasieraX = null;
                    break;
            }
        };
        kontainerra.GestureRecognizers.Add(arrastea);

        Content = kontainerra;
    }

    /// <summary>
    /// Bola zuri bat sortu, ertz urdinarekin.
    /// </summary>
    static Border BolaSortu() => new Border
    {
        WidthRequest = BolaTamaina,
        HeightRequest = BolaTamaina,
        Padding = 0,
        BackgroundColor = Colors.White,
        Stroke = new SolidColorBrush(Color.FromArgb("#2563EB")),
        StrokeThickness = 2,
        StrokeShape = new Ellipse(),
        InputTransparent = true
    };

    /// <summary>
    /// Balioak kodetik jartzeko (ez du TarteaAldatu gertaerarik jaulkitzen)
    /// </summary>
    /// <param name="mugaBerria">Tartearen goiko muga berria.</param>
    /// <param name="beheaBerria">Aukeratutako tartearen balio txikia.</param>
    /// <param name="goiaBerria">Aukeratutako tartearen balio handia.</param>
    public void Ezarri(double mugaBerria, double beheaBerria, double goiaBerria)
    {
        muga = Math.Max(mugaBerria, Pausoa);
        goia = Math.Clamp(goiaBerria, 0, muga);
        behea = Math.Clamp(beheaBerria, 0, goia);
        Kokatu();
    }

    /// <summary>
    /// Lerroa eta bolak balioen arabera kokatu.
    /// </summary>
    void Kokatu()
    {
        double zabalera = kontainerra.Width;
        // Kontrola oraindik ez bada neurtu, ez dago ezer kokatzeko
        if (zabalera <= BolaTamaina) return;

        double erabilgarria = zabalera - BolaTamaina;
        double xBehea = behea / muga * erabilgarria;
        double xGoia = goia / muga * erabilgarria;
        double yLerroa = (KontrolAltuera - LerroAltuera) / 2;
        double yBola = (KontrolAltuera - BolaTamaina) / 2;

        AbsoluteLayout.SetLayoutBounds(bidea, new Rect(BolaTamaina / 2, yLerroa, erabilgarria, LerroAltuera));
        AbsoluteLayout.SetLayoutBounds(aukeratua, new Rect(BolaTamaina / 2 + xBehea, yLerroa, Math.Max(0, xGoia - xBehea), LerroAltuera));
        AbsoluteLayout.SetLayoutBounds(ezkerBola, new Rect(xBehea, yBola, BolaTamaina, BolaTamaina));
        AbsoluteLayout.SetLayoutBounds(eskuinBola, new Rect(xGoia, yBola, BolaTamaina, BolaTamaina));
    }

    /// <summary>
    /// Klik egindako puntutik gertuen dagoen bola aukeratu (true: ezkerrekoa)
    /// </summary>
    /// <param name="x">Klik egindako posizioa (x ardatzean).</param>
    /// <returns>true ezkerreko bola gertuago badago; false eskuinekoa gertuago badago.</returns>
    bool EzkerrekoaHautatu(double x)
    {
        double erabilgarria = kontainerra.Width - BolaTamaina;
        double xBehea = BolaTamaina / 2 + behea / muga * erabilgarria;
        double xGoia = BolaTamaina / 2 + goia / muga * erabilgarria;

        double distantziaBehea = Math.Abs(x - xBehea);
        double distantziaGoia = Math.Abs(x - xGoia);

        // Bi bolak toki berean badaude, noranzkoaren arabera: ezkerrera -> ezkerrekoa
        if (distantziaBehea == distantziaGoia) return x < xBehea;
        return distantziaBehea < distantziaGoia;
    }

    /// <summary>
    /// Aukeratutako bola x posiziora eraman (biribilduta eta bestea gainditu gabe)
    /// </summary>
    /// <param name="x">Bola eraman beharreko posizioa (x ardatzean).</param>
    void Mugitu(double x)
    {
        double erabilgarria = kontainerra.Width - BolaTamaina;
        if (erabilgarria <= 0) return;

        double balioa = (x - BolaTamaina / 2) / erabilgarria * muga;
        balioa = Math.Round(balioa / Pausoa) * Pausoa;
        balioa = Math.Clamp(balioa, 0, muga);

        double beheaBerria = behea;
        double goiaBerria = goia;
        if (ezkerrekoaMugitzen)
            beheaBerria = Math.Min(balioa, goia);
        else
            goiaBerria = Math.Max(balioa, behea);

        if (beheaBerria == behea && goiaBerria == goia) return;

        behea = beheaBerria;
        goia = goiaBerria;
        Kokatu();
        TarteaAldatu?.Invoke(this, EventArgs.Empty);
    }
}

using SQLite;

namespace LangileenKudeaketa;

/// <summary>
/// Departamentuaren datuak (Departamentua taula)
/// </summary>
public class Departamentua
{
    /// <summary>
    /// Identifikadorea (datu-baseak automatikoki sortzen du).
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// Departamentuaren kodea (bakarra).
    /// </summary>
    [Unique]
    public string Kodea { get; set; } = "";

    /// <summary>
    /// Departamentuaren izena.
    /// </summary>
    public string Izena { get; set; } = "";

    /// <summary>
    /// Departamentuaren kokapena (aukerakoa).
    /// </summary>
    public string Kokapena { get; set; } = "";

    /// <summary>
    /// Arduradunaren identifikadorea datu-basean (arduradunik ez badago, null).
    /// </summary>
    public int? ArduradunaId { get; set; }

    /// <summary>
    /// Arduraduna bajan jarri denean bere izena gordetzen da, berri bat aukeratu arte abisua erakusteko.
    /// </summary>
    public string? ArduradunBajaIzena { get; set; }

    /// <summary>
    /// Arduraduna (departamentuko langile aktibo bat).
    /// </summary>
    [Ignore]
    public Langilea? Arduraduna { get; set; }

    /// <summary>
    /// true: arduraduna bajan jarri delako kendu da eta oraindik ez da berririk aukeratu.
    /// </summary>
    [Ignore]
    public bool ArduradunaFaltaDa => Arduraduna == null && !string.IsNullOrEmpty(ArduradunBajaIzena);

    /// <summary>
    /// Arduradunaren izena taulan erakusteko ("-" arduradunik ez badago, edo abisua bajagatik kendu bada).
    /// </summary>
    [Ignore]
    public string ArduradunaIzena => Arduraduna?.IzenOsoa ?? (ArduradunaFaltaDa ? "⚠ Aukeratu berria" : "-");

    /// <summary>
    /// Departamentuan esleituta dauden langile kopurua.
    /// </summary>
    [Ignore]
    public int LangileKopurua => DatuZerbitzua.Langileak.Count(l => l.Departamentua == this);

    /// <summary>
    /// "Picker"-etan departamentuaren izena erakusteko.
    /// </summary>
    /// <returns>Departamentuaren izena.</returns>
    public override string ToString() => Izena;
}

/// <summary>
/// Langilearen datuak (Langilea taula)
/// </summary>
public class Langilea
{
    /// <summary>
    /// Identifikadorea (datu-baseak automatikoki sortzen du).
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// NAN edo NIE zenbakia (bakarra).
    /// </summary>
    [Unique]
    public string Nan { get; set; } = "";

    /// <summary>
    /// Langilearen izena.
    /// </summary>
    public string Izena { get; set; } = "";

    /// <summary>
    /// Langilearen abizenak.
    /// </summary>
    public string Abizenak { get; set; } = "";

    /// <summary>
    /// Jaiotze-data.
    /// </summary>
    public DateTime JaiotzeData { get; set; }

    /// <summary>
    /// Helbide elektronikoa.
    /// </summary>
    public string Emaila { get; set; } = "";

    /// <summary>
    /// Telefonoa (aukerakoa).
    /// </summary>
    public string Telefonoa { get; set; } = "";

    /// <summary>
    /// Bizilekua (aukerakoa).
    /// </summary>
    public string Herria { get; set; } = "";

    /// <summary>
    /// Kontratazio-data (ezin da etorkizunekoa izan).
    /// </summary>
    public DateTime KontratazioData { get; set; }

    /// <summary>
    /// Lanpostua.
    /// </summary>
    public string Lanpostua { get; set; } = "";

    /// <summary>
    /// Departamentuaren identifikadorea datu-basean.
    /// </summary>
    public int DepartamentuaId { get; set; }

    /// <summary>
    /// Soldata eurotan (ezin da negatiboa izan).
    /// </summary>
    public decimal Soldata { get; set; }

    /// <summary>
    /// true: aktiboa; false: bajan.
    /// </summary>
    public bool Aktiboa { get; set; } = true;

    /// <summary>
    /// Langilearen departamentua (memorian lotuta).
    /// </summary>
    [Ignore]
    public Departamentua? Departamentua { get; set; }

    /// <summary>
    /// Departamentu-aldaketen historikoa.
    /// </summary>
    [Ignore]
    public List<DepartamentuAldaketa> Historikoa { get; } = new();

    /// <summary>
    /// Egoera testu gisa: "Aktiboa" edo "Baja".
    /// </summary>
    [Ignore]
    public string Egoera => Aktiboa ? "Aktiboa" : "Baja";

    /// <summary>
    /// Izena eta abizenak elkarrekin.
    /// </summary>
    [Ignore]
    public string IzenOsoa => $"{Izena} {Abizenak}";

    /// <summary>
    /// Departamentuaren izena (departamenturik ez badu, hutsik).
    /// </summary>
    [Ignore]
    public string DepartamentuIzena => Departamentua?.Izena ?? "";

    /// <summary>
    /// Herria hutsik badago, "-" erakusten da pantailan.
    /// </summary>
    [Ignore]
    public string HerriaTestua => string.IsNullOrWhiteSpace(Herria) ? "-" : Herria;

    /// <summary>
    /// Izenaren eta abizenaren lehen letrak (fitxako "avatar"-erako).
    /// </summary>
    [Ignore]
    public string Inizialak
    {
        get
        {
            string a = Izena.Length > 0 ? Izena.Substring(0, 1) : "";
            string b = Abizenak.Length > 0 ? Abizenak.Substring(0, 1) : "";
            return (a + b).ToUpper();
        }
    }

    /// <summary>
    /// Langilea testu gisa: NAN eta izen osoa.
    /// </summary>
    /// <returns>Langilearen NAN eta izen osoa ("NAN - Izena Abizenak").</returns>
    public override string ToString() => $"{Nan} - {IzenOsoa}";
}

/// <summary>
/// Departamentu-aldaketa baten erregistroa (DepartamentuAldaketa taula)
/// </summary>
public class DepartamentuAldaketa
{
    /// <summary>
    /// Identifikadorea (datu-baseak automatikoki sortzen du).
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// Aldaketa egin duen langilearen identifikadorea.
    /// </summary>
    public int LangileaId { get; set; }

    /// <summary>
    /// Aurreko departamentuaren izena.
    /// </summary>
    public string AurrekoDepartamentua { get; set; } = "";

    /// <summary>
    /// Departamentu berriaren izena.
    /// </summary>
    public string DepartamentuBerria { get; set; } = "";

    /// <summary>
    /// Aldaketaren data eta ordua.
    /// </summary>
    public DateTime Data { get; set; }
}

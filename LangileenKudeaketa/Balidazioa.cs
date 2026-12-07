using System.Globalization;
using System.Text.RegularExpressions;

namespace LangileenKudeaketa;

/// <summary>
/// Datuen egiaztapenak. Metodo guztiek errore-mezua itzultzen dute, edo null datua zuzena bada.
/// </summary>
public static class Balidazioa
{
    /// <summary>
    /// NAN-aren letra kalkulatzeko taula (zenbakia % 23)
    /// </summary>
    const string NanLetrak = "TRWAGMYFPDXBNJZSQVHLCKE";

    // Formatuak egiaztatzeko adierazpen erregularrak (behin konpilatuta, azkarrago egiaztatzeko)
    static readonly Regex NanErregexa = new(@"^[0-9]{8}[A-Z]$", RegexOptions.Compiled);
    static readonly Regex NieErregexa = new(@"^[XYZ][0-9]{7}[A-Z]$", RegexOptions.Compiled);
    static readonly Regex EmailErregexa = new(@"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)*\.[A-Za-z]{2,}$", RegexOptions.Compiled);
    static readonly Regex IzenaErregexa = new(@"^\p{L}[\p{L} '.\-]*$", RegexOptions.Compiled);
    static readonly Regex KodeaErregexa = new(@"^[A-Za-z0-9\-]{2,10}$", RegexOptions.Compiled);
    static readonly Regex TelefonoaErregexa = new(@"^(\+34|0034)?([6-9][0-9]{8})$", RegexOptions.Compiled);

    // Soldataren goiko muga eta kontratazio-datan eskatzen den gutxieneko adina
    public const decimal GehienezkoSoldata = 1_000_000m;
    public const int GutxienezkoAdina = 16;

    // ---------- NAN ----------

    /// <summary>
    /// Zuriuneak eta gidoiak kendu eta letra larrietan jarri.
    /// </summary>
    /// <param name="testua">Normalizatu beharreko testua (null izan daiteke).</param>
    /// <returns>Zuriunerik eta gidoirik gabeko testua, letra larrietan.</returns>
    public static string NanNormalizatu(string? testua)
        => (testua ?? "").Replace(" ", "").Replace("-", "").Trim().ToUpperInvariant();

    /// <summary>
    /// NAN (8 zenbaki + letra) edo NIE (X/Y/Z + 7 zenbaki + letra) egiaztatu, letra barne.
    /// </summary>
    /// <param name="testua">Egiaztatu beharreko NAN edo NIE zenbakia.</param>
    /// <returns>Errore-mezua, edo null datua zuzena bada.</returns>
    public static string? Nan(string? testua)
    {
        string n = NanNormalizatu(testua);
        bool nan = NanErregexa.IsMatch(n);
        bool nie = NieErregexa.IsMatch(n);

        if (!nan && !nie)
            return "NAN formatu okerra: 8 zenbaki eta letra bat izan behar ditu (adib.: 12345678Z). NIE ere onartzen da (adib.: X1234567L).";

        string zenbakia = n.Substring(0, n.Length - 1);
        if (nie)
            zenbakia = "XYZ".IndexOf(zenbakia[0]).ToString(CultureInfo.InvariantCulture) + zenbakia.Substring(1);

        int hondarra = int.Parse(zenbakia, CultureInfo.InvariantCulture) % 23;
        char zuzena = NanLetrak[hondarra];

        if (n[n.Length - 1] != zuzena)
            return $"NAN-aren letra okerra: zenbaki horri dagokion letra {zuzena} da.";

        return null;
    }

    // ---------- Telefonoa ----------

    /// <summary>
    /// Telefonotik zuriuneak, puntuak, gidoiak eta parentesiak kendu.
    /// </summary>
    /// <param name="testua">Telefono-zenbakia, nahi bezala idatzita.</param>
    /// <returns>Zuriunerik, punturik, gidoirik eta parentesirik gabeko telefonoa.</returns>
    static string TelefonoaGarbitu(string? testua)
        => Regex.Replace(testua ?? "", @"[\s.\-()]", "");

    /// <summary>
    /// Telefonoa aukerakoa da, baina betetzen bada formatu zuzena izan behar du.
    /// </summary>
    /// <param name="testua">Egiaztatu beharreko telefonoa (hutsik utz daiteke).</param>
    /// <returns>Errore-mezua, edo null telefonoa zuzena (edo hutsik) bada.</returns>
    public static string? Telefonoa(string? testua)
    {
        string t = TelefonoaGarbitu(testua);
        if (t == "") return null;

        return TelefonoaErregexa.IsMatch(t)
            ? null
            : "Telefono-zenbaki okerra: 9 zenbaki izan behar ditu, 6, 7, 8 edo 9 zifrarekin hasita (adib.: 612 345 678 edo +34 612 345 678).";
    }

    /// <summary>
    /// Telefonoa formatu garbian gordetzeko: 612 345 678 (aurrizkia badago: +34 612 345 678)
    /// </summary>
    /// <param name="testua">Formatu beharreko telefonoa.</param>
    /// <returns>Telefonoa formatu garbian (adib.: 612 345 678); formatu okerra bada, jatorrizko testua (muturretako zuriunerik gabe).</returns>
    public static string TelefonoaFormatu(string? testua)
    {
        var m = TelefonoaErregexa.Match(TelefonoaGarbitu(testua));
        if (!m.Success) return (testua ?? "").Trim();

        string n = m.Groups[2].Value;
        string aurrizkia = m.Groups[1].Success ? "+34 " : "";
        return $"{aurrizkia}{n.Substring(0, 3)} {n.Substring(3, 3)} {n.Substring(6, 3)}";
    }

    // ---------- Emaila, izenak eta testuak ----------

    /// <summary>
    /// Emailaren formatua egiaztatu (gehienez 80 karaktere).
    /// </summary>
    /// <param name="testua">Egiaztatu beharreko emaila.</param>
    /// <returns>Errore-mezua, edo null datua zuzena bada.</returns>
    public static string? Emaila(string? testua)
    {
        string e = (testua ?? "").Trim();
        if (e.Length > 80 || !EmailErregexa.IsMatch(e))
            return "Emaila okerra (adib.: izena@enpresa.eus).";
        return null;
    }

    /// <summary>
    /// Izena eta abizenak: letrak, zuriuneak, apostrofoa, puntua eta gidoia soilik.
    /// </summary>
    /// <param name="testua">Egiaztatu beharreko izena edo abizenak.</param>
    /// <returns>Errore-mezua, edo null datua zuzena bada.</returns>
    public static string? Izena(string? testua)
    {
        string s = (testua ?? "").Trim();
        if (s.Length < 2) return "Gutxienez 2 karaktere behar ditu.";
        if (s.Length > 60) return "Gehienez 60 karaktere izan ditzake.";
        if (!IzenaErregexa.IsMatch(s)) return "Letrak soilik erabili (zenbakirik edo ikur berezirik gabe).";
        return null;
    }

    /// <summary>
    /// Herria aukerakoa da, baina betetzen bada letrak soilik izan behar ditu.
    /// </summary>
    /// <param name="testua">Egiaztatu beharreko herria (hutsik utz daiteke).</param>
    /// <returns>Errore-mezua, edo null herria zuzena (edo hutsik) bada.</returns>
    public static string? Herria(string? testua)
    {
        string s = (testua ?? "").Trim();
        if (s == "") return null;
        if (s.Length < 2) return "Gutxienez 2 karaktere behar ditu.";
        if (s.Length > 60) return "Gehienez 60 karaktere izan ditzake.";
        if (!IzenaErregexa.IsMatch(s)) return "Letrak soilik erabili (zenbakirik edo ikur berezirik gabe).";
        return null;
    }

    /// <summary>
    /// Lanpostuaren luzera egiaztatu (2-60 karaktere).
    /// </summary>
    /// <param name="testua">Egiaztatu beharreko lanpostua.</param>
    /// <returns>Errore-mezua, edo null datua zuzena bada.</returns>
    public static string? Lanpostua(string? testua)
    {
        string s = (testua ?? "").Trim();
        if (s.Length < 2) return "Gutxienez 2 karaktere behar ditu.";
        if (s.Length > 60) return "Gehienez 60 karaktere izan ditzake.";
        return null;
    }

    // ---------- Soldata ----------

    /// <summary>
    /// Komaz edo puntuz idatzitako zenbakia irakurri; hutsik badago 0 da.
    /// </summary>
    /// <param name="testua">Idatzitako soldata (koma edo puntu hamartarrarekin).</param>
    /// <param name="soldata">Irakurritako zenbakia (irteerako parametroa); hutsik edo okerra bada, 0.</param>
    /// <returns>true testua zenbaki zuzena edo hutsik badago; false bestela.</returns>
    public static bool SoldataIrakurri(string? testua, out decimal soldata)
    {
        soldata = 0;
        string s = (testua ?? "").Trim().Replace(',', '.');
        if (s == "") return true;

        return decimal.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out soldata);
    }

    /// <summary>
    /// Soldata egiaztatu: zenbakia, ez negatiboa eta muga gainditu gabe.
    /// </summary>
    /// <param name="testua">Egiaztatu beharreko soldata.</param>
    /// <returns>Errore-mezua, edo null datua zuzena bada.</returns>
    public static string? Soldata(string? testua)
    {
        if (!SoldataIrakurri(testua, out decimal s))
            return "Soldata zenbaki bat izan behar da (adib.: 1850 edo 1850,50).";
        if (s < 0)
            return "Soldata ezin da negatiboa izan.";
        if (s > GehienezkoSoldata)
            return "Soldata handiegia da (gehienez 1.000.000 €).";
        return null;
    }

    // ---------- Datak ----------

    /// <summary>
    /// Kontratazio-data egiaztatu: ez etorkizunekoa eta langileak gutxieneko adina izanda.
    /// </summary>
    /// <param name="kontratazioa">Egiaztatu beharreko kontratazio-data.</param>
    /// <param name="jaiotzea">Langilearen jaiotze-data (gutxieneko adina kalkulatzeko).</param>
    /// <returns>Errore-mezua, edo null datua zuzena bada.</returns>
    public static string? KontratazioData(DateTime kontratazioa, DateTime jaiotzea)
    {
        if (kontratazioa.Date > DateTime.Today)
            return "Kontratazio-data ezin da etorkizunekoa izan.";
        if (kontratazioa.Date < jaiotzea.Date.AddYears(GutxienezkoAdina))
            return $"Langileak gutxienez {GutxienezkoAdina} urte izan behar ditu kontratazio-datan.";
        return null;
    }

    // ---------- Departamentuak ----------

    /// <summary>
    /// Departamentuaren kodea zuriunerik gabe eta letra larrietan jarri.
    /// </summary>
    /// <param name="testua">Departamentuaren kodea.</param>
    /// <returns>Kodea zuriunerik gabe eta letra larrietan.</returns>
    public static string KodeaNormalizatu(string? testua) => (testua ?? "").Trim().ToUpperInvariant();

    /// <summary>
    /// Departamentuaren kodearen formatua egiaztatu (2-10 karaktere).
    /// </summary>
    /// <param name="testua">Egiaztatu beharreko departamentu-kodea.</param>
    /// <returns>Errore-mezua, edo null datua zuzena bada.</returns>
    public static string? DepartamentuKodea(string? testua)
    {
        string k = KodeaNormalizatu(testua);
        if (!KodeaErregexa.IsMatch(k))
            return "Kodeak 2-10 karaktere izan behar ditu: letrak, zenbakiak edo gidoia (adib.: INF edo HR-01).";
        return null;
    }

    /// <summary>
    /// Departamentuaren izenaren luzera egiaztatu (2-60 karaktere).
    /// </summary>
    /// <param name="testua">Egiaztatu beharreko departamentu-izena.</param>
    /// <returns>Errore-mezua, edo null datua zuzena bada.</returns>
    public static string? DepartamentuIzena(string? testua)
    {
        string s = (testua ?? "").Trim();
        if (s.Length < 2) return "Gutxienez 2 karaktere behar ditu.";
        if (s.Length > 60) return "Gehienez 60 karaktere izan ditzake.";
        return null;
    }

    /// <summary>
    /// Kokapena aukerakoa da; gehienez 60 karaktere.
    /// </summary>
    /// <param name="testua">Egiaztatu beharreko kokapena (hutsik utz daiteke).</param>
    /// <returns>Errore-mezua, edo null datua zuzena bada.</returns>
    public static string? Kokapena(string? testua)
    {
        if ((testua ?? "").Trim().Length > 60) return "Gehienez 60 karaktere izan ditzake.";
        return null;
    }
}

using SQLite;

namespace LangileenKudeaketa;

/// <summary>
/// SQLite datu-base lokala. Datuak memorian ere gordetzen dira pantailek erabiltzeko.
/// </summary>
public static class DatuZerbitzua
{
    /// <summary>
    /// SQLite datu-basearekiko konexioa.
    /// </summary>
    static readonly SQLiteConnection db;

    /// <summary>
    /// Memorian kargatutako departamentu guztiak.
    /// </summary>
    public static List<Departamentua> Departamentuak { get; } = new();

    /// <summary>
    /// Memorian kargatutako langile guztiak.
    /// </summary>
    public static List<Langilea> Langileak { get; } = new();

    /// <summary>
    /// Pantaila batetik bestera aukeraketa pasatzeko.
    /// </summary>
    public static Langilea? AukeratutakoLangilea { get; set; }

    /// <summary>
    /// Langileak pantailatik Departamentuak pantailara pasatzen den departamentua.
    /// </summary>
    public static Departamentua? AukeratutakoDepartamentua { get; set; }

    /// <summary>
    /// Datu-basea ireki, taulak sortu (ez badaude) eta datuak memorian kargatu.
    /// </summary>
    static DatuZerbitzua()
    {
        string bidea = Path.Combine(Microsoft.Maui.Storage.FileSystem.AppDataDirectory, "langileak.db3");
        db = new SQLiteConnection(bidea);

        db.CreateTable<Departamentua>();
        db.CreateTable<Langilea>();
        db.CreateTable<DepartamentuAldaketa>();

        Kargatu();

        // Datu-basea hutsik badago, adibide-datuak sartu
        if (Departamentuak.Count == 0 && Langileak.Count == 0)
            AdibideDatuak();
    }

    /// <summary>
    /// Lehen aldiz irekitzean probak egiteko datuak (NAN guztiak baliozkoak dira)
    /// </summary>
    static void AdibideDatuak()
    {
        var inf = new Departamentua { Kodea = "INF", Izena = "Informatika", Kokapena = "Bilbo, 2. solairua" };
        var giz = new Departamentua { Kodea = "GIZ", Izena = "Giza baliabideak", Kokapena = "Bilbo, 1. solairua" };
        var sal = new Departamentua { Kodea = "SAL", Izena = "Salmentak", Kokapena = "Donostia" };
        var kon = new Departamentua { Kodea = "KON", Izena = "Kontabilitatea", Kokapena = "Bilbo, 1. solairua" };
        foreach (var d in new[] { inf, giz, sal, kon })
            GordeDepartamentua(d);

        Langilea Sortu(string nan, string izena, string abizenak, DateTime jaio, string email, string tel,
                       DateTime kontratazioa, string lanpostua, Departamentua dep, decimal soldata, bool aktiboa = true, string herria = "")
        {
            var l = new Langilea
            {
                Nan = nan, Izena = izena, Abizenak = abizenak, JaiotzeData = jaio, Emaila = email,
                Telefonoa = tel, Herria = herria, KontratazioData = kontratazioa, Lanpostua = lanpostua,
                Departamentua = dep, Soldata = soldata, Aktiboa = aktiboa
            };
            GordeLangilea(l);
            return l;
        }

        var ane = Sortu("12345678Z", "Ane", "Etxeberria Goikoetxea", new DateTime(1990, 3, 14), "ane.etxeberria@enpresa.eus", "612 345 678", new DateTime(2015, 9, 1), "Sistema-administraria", inf, 2450m, herria: "Bilbo");
        Sortu("23456789D", "Jon", "Agirre Mendizabal", new DateTime(1994, 7, 2), "jon.agirre@enpresa.eus", "623 456 789", new DateTime(2019, 2, 11), "Garatzailea", inf, 2100m, herria: "Barakaldo");
        Sortu("34567890V", "Maite", "Zubiria Larrea", new DateTime(1985, 11, 23), "maite.zubiria@enpresa.eus", "634 567 890", new DateTime(2012, 5, 7), "Giza baliabideen arduraduna", giz, 2600m, herria: "Getxo");
        Sortu("45678901G", "Unai", "Ortiz de Zarate", new DateTime(1998, 1, 30), "unai.ortiz@enpresa.eus", "+34 645 678 901", new DateTime(2022, 10, 3), "Aholkularia", giz, 1900m, herria: "Bilbo");
        var iker = Sortu("56789012B", "Iker", "Garmendia Sagarna", new DateTime(1988, 6, 9), "iker.garmendia@enpresa.eus", "656 789 012", new DateTime(2014, 4, 15), "Salmenta-burua", sal, 2800m, herria: "Donostia");
        Sortu("67890123B", "Leire", "Uriarte Bengoetxea", new DateTime(1996, 9, 17), "leire.uriarte@enpresa.eus", "667 890 123", new DateTime(2021, 1, 18), "Saltzailea", sal, 1850m, herria: "Irun");
        Sortu("78901234X", "Mikel", "Arana Olaizola", new DateTime(1980, 12, 5), "mikel.arana@enpresa.eus", "", new DateTime(2008, 3, 3), "Saltzailea", sal, 2000m, false, "Eibar");
        var nerea = Sortu("89012345E", "Nerea", "Lasa Iturbe", new DateTime(1992, 4, 28), "nerea.lasa@enpresa.eus", "689 012 345", new DateTime(2017, 6, 12), "Kontulari nagusia", kon, 2350m, herria: "Barakaldo");
        Sortu("90123456A", "Asier", "Beitia Urrutia", new DateTime(1999, 8, 21), "asier.beitia@enpresa.eus", "690 123 456", new DateTime(2023, 9, 4), "Laguntzailea", kon, 1700m, herria: "Getxo");

        // Arduradunak (departamentuko langileen artean)
        inf.Arduraduna = ane;
        sal.Arduraduna = iker;
        kon.Arduraduna = nerea;
        foreach (var d in new[] { inf, sal, kon })
            GordeDepartamentua(d);
    }

    /// <summary>
    /// Datu-basetik datuak irakurri eta erreferentziak lotu.
    /// </summary>
    static void Kargatu()
    {
        Departamentuak.AddRange(db.Table<Departamentua>().ToList());
        Langileak.AddRange(db.Table<Langilea>().ToList());
        var aldaketak = db.Table<DepartamentuAldaketa>().ToList().OrderBy(a => a.Data).ToList();

        foreach (var l in Langileak)
        {
            // Herria zutabea gehitu aurretik sortutako langileek balio hutsa (null) izan dezakete
            l.Herria = l.Herria ?? "";
            l.Departamentua = Departamentuak.FirstOrDefault(d => d.Id == l.DepartamentuaId);
            l.Historikoa.AddRange(aldaketak.Where(a => a.LangileaId == l.Id));
        }

        foreach (var d in Departamentuak)
            d.Arduraduna = Langileak.FirstOrDefault(l => l.Id == d.ArduradunaId);
    }

    /// <summary>
    /// Departamentua txertatu (berria bada) edo eguneratu.
    /// </summary>
    /// <param name="d">Gorde beharreko departamentua.</param>
    public static void GordeDepartamentua(Departamentua d)
    {
        d.ArduradunaId = d.Arduraduna?.Id;

        if (d.Id == 0)
        {
            db.Insert(d);
            Departamentuak.Add(d);
        }
        else
        {
            db.Update(d);
        }
    }

    /// <summary>
    /// Departamentua datu-basetik eta memoriatik ezabatu.
    /// </summary>
    /// <param name="d">Ezabatu beharreko departamentua.</param>
    public static void EzabatuDepartamentua(Departamentua d)
    {
        db.Delete(d);
        Departamentuak.Remove(d);
    }

    /// <summary>
    /// Langilea txertatu (berria bada) edo eguneratu.
    /// </summary>
    /// <param name="l">Gorde beharreko langilea.</param>
    public static void GordeLangilea(Langilea l)
    {
        l.DepartamentuaId = l.Departamentua?.Id ?? 0;

        if (l.Id == 0)
        {
            db.Insert(l);
            Langileak.Add(l);
        }
        else
        {
            db.Update(l);
        }
    }

    /// <summary>
    /// Langilea ezabatu: arduraduna bazen departamentutik kendu eta bere historikoa ere ezabatu.
    /// </summary>
    /// <param name="l">Ezabatu beharreko langilea.</param>
    public static void EzabatuLangilea(Langilea l)
    {
        foreach (var d in Departamentuak.Where(d => d.Arduraduna == l).ToList())
        {
            d.Arduraduna = null;
            GordeDepartamentua(d);
        }

        db.Execute("DELETE FROM DepartamentuAldaketa WHERE LangileaId = ?", l.Id);
        db.Delete(l);
        Langileak.Remove(l);
    }

    /// <summary>
    /// Departamentu-aldaketa historikoan gorde.
    /// </summary>
    /// <param name="l">Departamentuz aldatu den langilea.</param>
    /// <param name="a">Gorde beharreko aldaketaren erregistroa.</param>
    public static void GehituAldaketa(Langilea l, DepartamentuAldaketa a)
    {
        a.LangileaId = l.Id;
        db.Insert(a);
        l.Historikoa.Add(a);
    }
}

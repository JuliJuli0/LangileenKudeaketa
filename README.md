# Langileen kudeaketa

Enpresa bateko langileak eta departamentuak kudeatzeko mahaigaineko aplikazioa, **.NET MAUI** eta **C#** erabilita egina.

**Ikasgaia:** Interfazeen Garapena
**Ariketa:** 11. Enpresa bateko langileen kudeaketa

---

## Ezaugarriak

### Langileak pantaila
- Langileen zerrenda eta aukeratutako langilearen fitxa: NAN, izena, abizenak, jaiotze-data, emaila, telefonoa, kontratazio-data, lanpostua, departamentua, soldata eta egoera.
- Departamentuaren ondoko botoiak Departamentuak pantaila irekitzen du, departamentu hori aukeratuta.
- Bilatzaileak eremu guztietan bilatzen du (NAN, izena, abizenak, departamentua, lanpostua eta herria).
- Iragazkiak: egoera (aktiboak, bajakoak edo guztiak), herria, lanpostua, departamentua eta soldata-tartea.
- Taulen goiburuan klik bikoitza eginez, zutabe bakoitzaren arabera A-Z / Z-A ordenatzen da.
- Goiko txarteletan (Langile guztiak, Aktiboak, Bajakoak) klik eginez zerrenda iragazten da.

### Langileen alta eta aldaketa
- Nahitaezko eremuak: NAN, izena, abizenak, emaila, kontratazio-data, departamentua eta lanpostua.
- NAN-a ezin da errepikatu, eta haren letra egiaztatzen da (NIE ere onartzen da).
- Departamentua zerrenda batetik aukeratzen da; ezin da testurik idatzi.
- Soldata ezin da negatiboa izan, eta kontratazio-data ezin da etorkizunekoa izan.
- Gorde botoia desaktibatuta dago nahitaezko eremu guztiak ondo bete arte.

### Departamentu-aldaketak
- Langilearen departamentua alda daiteke, eta aldaketa bakoitza historikoan gordetzen da (aurreko departamentua, berria eta data).
- Historikoa langilearen fitxan kontsulta daiteke.

### Departamentuak pantaila
- Departamentuak gehitu, aldatu eta ezabatu daitezke.
- Departamentuaren kodeak bakarra izan behar du.
- Langileak esleituta dituen departamentua ezin da ezabatu.
- Arduraduna departamentu horretako langile aktiboen artean aukeratzen da.
- Arduraduna bajan jartzen bada, kargutik kentzen da eta abisua gorriz erakusten da, beste bat aukeratu arte.
- Departamentuko langile baten gainean klik bikoitza eginez, Langileak pantaila irekitzen da langile hori aukeratuta.

---

## Teknologiak

| Osagaia | Bertsioa |
|---|---|
| .NET / .NET MAUI | 10 |
| Hizkuntza | C# |
| Datu-basea | SQLite (`sqlite-net-pcl`) |
| Plataforma | Windows 10/11 |
| Garapen-ingurunea | Visual Studio Community (.NET MAUI lan-kargarekin) |

---

## Exekutatzeko

1. Klonatu biltegia:
   ```bash
   git clone https://github.com/<erabiltzailea>/interfazeen-garapena-langileen-kudeaketa.git
   ```
2. Ireki `LangileenKudeaketa.slnx` Visual Studion.
3. Aukeratu **Windows Machine** eta sakatu **F5**.

Lehen aldiz exekutatzean, datu-basea adibide-datuekin sortzen da automatikoki.

---

## Proiektuaren egitura

```
LangileenKudeaketa/
├── LangileenKudeaketa.slnx         Soluzioa
└── LangileenKudeaketa/
    ├── App.xaml                    Kolore eta estilo orokorrak
    ├── AppShell.xaml               Nabigazio-menua
    ├── LangileakPage.xaml          Langileak pantaila
    ├── DepartamentuakPage.xaml     Departamentuak pantaila
    ├── Eredua.cs                   Datu-ereduak (Langilea, Departamentua, DepartamentuAldaketa)
    ├── DatuZerbitzua.cs            SQLite datu-basea eta datuen kudeaketa
    ├── Balidazioa.cs               Eremuen egiaztapenak (NAN, emaila, telefonoa...)
    ├── GoiburuOrdena.cs            Taulen goiburuetan klik bikoitzez ordenatzea
    ├── TarteSlidea.cs              Soldata-tartea aukeratzeko kontrola
    ├── Platforms/Windows/          Windowseko konfigurazioa
    └── Resources/                  Ikonoa eta abioko irudia
```

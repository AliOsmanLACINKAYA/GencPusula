using System.Text;

namespace GencPusula.Web.Models;

public static class KonumBolgeleri
{
    public const string TurkiyeGeneli = "Türkiye Geneli";
    public const string Online = "Online";

    private static readonly Dictionary<string, string> Iller = new()
    {
        ["adana"] = "Adana",
        ["adiyaman"] = "Adıyaman",
        ["afyon"] = "Afyonkarahisar",
        ["afyonkarahisar"] = "Afyonkarahisar",
        ["agri"] = "Ağrı",
        ["aksaray"] = "Aksaray",
        ["amasya"] = "Amasya",
        ["ankara"] = "Ankara",
        ["antalya"] = "Antalya",
        ["ardahan"] = "Ardahan",
        ["artvin"] = "Artvin",
        ["aydin"] = "Aydın",
        ["balikesir"] = "Balıkesir",
        ["bartin"] = "Bartın",
        ["batman"] = "Batman",
        ["bayburt"] = "Bayburt",
        ["bilecik"] = "Bilecik",
        ["bingol"] = "Bingöl",
        ["bitlis"] = "Bitlis",
        ["bolu"] = "Bolu",
        ["burdur"] = "Burdur",
        ["bursa"] = "Bursa",
        ["canakkale"] = "Çanakkale",
        ["cankiri"] = "Çankırı",
        ["corum"] = "Çorum",
        ["denizli"] = "Denizli",
        ["diyarbakir"] = "Diyarbakır",
        ["duzce"] = "Düzce",
        ["edirne"] = "Edirne",
        ["elazig"] = "Elazığ",
        ["erzincan"] = "Erzincan",
        ["erzurum"] = "Erzurum",
        ["eskisehir"] = "Eskişehir",
        ["gaziantep"] = "Gaziantep",
        ["giresun"] = "Giresun",
        ["gumushane"] = "Gümüşhane",
        ["hakkari"] = "Hakkari",
        ["hatay"] = "Hatay",
        ["igdir"] = "Iğdır",
        ["isparta"] = "Isparta",
        ["istanbul"] = "İstanbul",
        ["izmir"] = "İzmir",
        ["kahramanmaras"] = "Kahramanmaraş",
        ["maras"] = "Kahramanmaraş",
        ["karabuk"] = "Karabük",
        ["karaman"] = "Karaman",
        ["kars"] = "Kars",
        ["kastamonu"] = "Kastamonu",
        ["kayseri"] = "Kayseri",
        ["kirikkale"] = "Kırıkkale",
        ["kirklareli"] = "Kırklareli",
        ["kirsehir"] = "Kırşehir",
        ["kilis"] = "Kilis",
        ["kocaeli"] = "Kocaeli",
        ["konya"] = "Konya",
        ["kutahya"] = "Kütahya",
        ["malatya"] = "Malatya",
        ["manisa"] = "Manisa",
        ["mardin"] = "Mardin",
        ["mersin"] = "Mersin",
        ["icel"] = "Mersin",
        ["mugla"] = "Muğla",
        ["mus"] = "Muş",
        ["nevsehir"] = "Nevşehir",
        ["nigde"] = "Niğde",
        ["ordu"] = "Ordu",
        ["osmaniye"] = "Osmaniye",
        ["rize"] = "Rize",
        ["sakarya"] = "Sakarya",
        ["samsun"] = "Samsun",
        ["siirt"] = "Siirt",
        ["sinop"] = "Sinop",
        ["sivas"] = "Sivas",
        ["sanliurfa"] = "Şanlıurfa",
        ["urfa"] = "Şanlıurfa",
        ["sirnak"] = "Şırnak",
        ["tekirdag"] = "Tekirdağ",
        ["tokat"] = "Tokat",
        ["trabzon"] = "Trabzon",
        ["tunceli"] = "Tunceli",
        ["usak"] = "Uşak",
        ["van"] = "Van",
        ["yalova"] = "Yalova",
        ["yozgat"] = "Yozgat",
        ["zonguldak"] = "Zonguldak",
    };

    private static readonly Dictionary<string, string> Ilceler = new()
    {
        ["beyoglu"] = "İstanbul",
        ["besiktas"] = "İstanbul",
        ["uskudar"] = "İstanbul",
        ["sisli"] = "İstanbul",
        ["kadikoy"] = "İstanbul",
        ["basaksehir"] = "İstanbul",
        ["fatih"] = "İstanbul",
        ["umraniye"] = "İstanbul",
        ["atasehir"] = "İstanbul",
        ["avcilar"] = "İstanbul",
        ["bagcilar"] = "İstanbul",
        ["bahcelievler"] = "İstanbul",
        ["bakirkoy"] = "İstanbul",
        ["bayrampasa"] = "İstanbul",
        ["beylikduzu"] = "İstanbul",
        ["buyukcekmece"] = "İstanbul",
        ["catalca"] = "İstanbul",
        ["cekmekoy"] = "İstanbul",
        ["esenler"] = "İstanbul",
        ["esenyurt"] = "İstanbul",
        ["eyupsultan"] = "İstanbul",
        ["gaziosmanpasa"] = "İstanbul",
        ["gungoren"] = "İstanbul",
        ["kagithane"] = "İstanbul",
        ["kartal"] = "İstanbul",
        ["kucukcekmece"] = "İstanbul",
        ["maltepe"] = "İstanbul",
        ["pendik"] = "İstanbul",
        ["sancaktepe"] = "İstanbul",
        ["sariyer"] = "İstanbul",
        ["silivri"] = "İstanbul",
        ["sultanbeyli"] = "İstanbul",
        ["sultangazi"] = "İstanbul",
        ["tuzla"] = "İstanbul",
        ["zeytinburnu"] = "İstanbul",
        ["sile"] = "İstanbul",
        ["adalar"] = "İstanbul",
        ["cankaya"] = "Ankara",
        ["kecioren"] = "Ankara",
        ["mamak"] = "Ankara",
        ["etimesgut"] = "Ankara",
        ["sincan"] = "Ankara",
        ["yenimahalle"] = "Ankara",
        ["altindag"] = "Ankara",
        ["pursaklar"] = "Ankara",
        ["golbasi"] = "Ankara",
        ["konak"] = "İzmir",
        ["karsiyaka"] = "İzmir",
        ["bornova"] = "İzmir",
        ["buca"] = "İzmir",
        ["gaziemir"] = "İzmir",
        ["balcova"] = "İzmir",
        ["narlidere"] = "İzmir",
        ["guzelbahce"] = "İzmir",
        ["cesme"] = "İzmir",
        ["urla"] = "İzmir",
        ["menderes"] = "İzmir",
        ["torbali"] = "İzmir",
        ["bergama"] = "İzmir",
        ["menemen"] = "İzmir",
        ["aliaga"] = "İzmir",
        ["foca"] = "İzmir",
        ["dikili"] = "İzmir",
        ["seferihisar"] = "İzmir",
        ["kemalpasa"] = "İzmir",
        ["odemis"] = "İzmir",
        ["tire"] = "İzmir",
        ["osmangazi"] = "Bursa",
        ["nilufer"] = "Bursa",
        ["yildirim"] = "Bursa",
        ["mudanya"] = "Bursa",
        ["gemlik"] = "Bursa",
        ["inegol"] = "Bursa",
        ["iznik"] = "Bursa",
        ["mustafakemalpasa"] = "Bursa",
        ["karacabey"] = "Bursa",
        ["orhangazi"] = "Bursa",
        ["gebze"] = "Kocaeli",
        ["izmit"] = "Kocaeli",
        ["darica"] = "Kocaeli",
        ["golcuk"] = "Kocaeli",
        ["korfez"] = "Kocaeli",
        ["kartepe"] = "Kocaeli",
        ["basiskele"] = "Kocaeli",
        ["cayirova"] = "Kocaeli",
        ["dilovasi"] = "Kocaeli",
        ["kandira"] = "Kocaeli",
        ["karamursel"] = "Kocaeli",
        ["akyazi"] = "Sakarya",
        ["adapazari"] = "Sakarya",
        ["serdivan"] = "Sakarya",
        ["hendek"] = "Sakarya",
        ["karasu"] = "Sakarya",
        ["geyve"] = "Sakarya",
        ["pamukova"] = "Sakarya",
        ["sapanca"] = "Sakarya",
        ["erenler"] = "Sakarya",
        ["corlu"] = "Tekirdağ",
        ["cerkezkoy"] = "Tekirdağ",
        ["malkara"] = "Tekirdağ",
        ["hayrabolu"] = "Tekirdağ",
        ["muratli"] = "Tekirdağ",
        ["saray"] = "Tekirdağ",
        ["suleymanpasa"] = "Tekirdağ",
        ["kapakli"] = "Tekirdağ",
        ["ergene"] = "Tekirdağ",
        ["marmaraereglisi"] = "Tekirdağ",
        ["muratpasa"] = "Antalya",
        ["kepez"] = "Antalya",
        ["konyaalti"] = "Antalya",
        ["alanya"] = "Antalya",
        ["manavgat"] = "Antalya",
        ["kumluca"] = "Antalya",
        ["finike"] = "Antalya",
        ["kas"] = "Antalya",
        ["serik"] = "Antalya",
        ["kemer"] = "Antalya",
        ["gazipasa"] = "Antalya",
        ["aksu"] = "Antalya",
        ["dosemealti"] = "Antalya",
        ["kayapinar"] = "Diyarbakır",
        ["baglar"] = "Diyarbakır",
        ["sur"] = "Diyarbakır",
    };

    private static readonly HashSet<string> OzelBolgeAnahtarlari = new()
    {
        "online", "remote", "uzaktan", "internet", "cevrimici"
    };

    public static string Normalle(string? ham)
    {
        if (string.IsNullOrWhiteSpace(ham)) return TurkiyeGeneli;

        var parcalar = ham.Split([',', ';', '/', '|', '(', ')', '[', ']'], StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim())
            .Where(p => p.Length > 0)
            .Select(p => (Ham: p, Anahtar: Sadele(p)))
            .Where(x => x.Anahtar.Length > 0 && x.Anahtar is not ("tumu" or "tum" or "hepsi" or "all"))
            .ToList();

        if (parcalar.Count == 0) return TurkiyeGeneli;

        foreach (var (_, anahtar) in parcalar)
        {
            if (Iller.TryGetValue(anahtar, out var il)) return il;
        }

        foreach (var (_, anahtar) in parcalar)
        {
            if (OzelBolgeAnahtarlari.Contains(anahtar)) return Online;
            if (anahtar is "turkiyegeneli" or "turkiye" or "turkey") return TurkiyeGeneli;
        }

        foreach (var (_, anahtar) in parcalar)
        {
            if (Ilceler.TryGetValue(anahtar, out var il)) return il;
        }

        var ilk = parcalar[0].Ham;
        return char.ToUpper(ilk[0], new System.Globalization.CultureInfo("tr-TR")) + ilk[1..];
    }

    public static string? IlAdi(string? ham)
    {
        if (string.IsNullOrWhiteSpace(ham)) return null;
        return Iller.TryGetValue(Sadele(ham), out var il) ? il : null;
    }

    public static string Sadele(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return string.Empty;
        var sb = new StringBuilder(metin.Length);
        foreach (var ch in metin.Trim().ToLowerInvariant())
        {
            if (char.IsWhiteSpace(ch) || ch is '-' or '_' or '.') continue;
            sb.Append(ch switch
            {
                'ı' or 'İ' or 'i' => 'i',
                'ş' => 's',
                'ğ' => 'g',
                'ü' => 'u',
                'ö' => 'o',
                'ç' => 'c',
                'â' => 'a',
                'î' => 'i',
                'û' => 'u',
                _ => ch
            });
        }
        return sb.ToString();
    }
}

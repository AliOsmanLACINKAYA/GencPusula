namespace GencPusula.Web.ViewModels
{
    public class UygunlukGorunumu
    {
        public string Etiket { get; }
        public string RozetSinifi { get; }

        private UygunlukGorunumu(string etiket, string rozetSinifi)
        {
            Etiket = etiket;
            RozetSinifi = rozetSinifi;
        }

        public static UygunlukGorunumu Olustur(string? durum) => durum switch
        {
            "Uygun" => new UygunlukGorunumu("Uygun", "bg-success"),
            "SartKarsilanmiyor" => new UygunlukGorunumu("Şart Karşılanmıyor", "bg-danger"),
            _ => new UygunlukGorunumu("Bilgi Eksik", "bg-warning text-dark")
        };
    }
}

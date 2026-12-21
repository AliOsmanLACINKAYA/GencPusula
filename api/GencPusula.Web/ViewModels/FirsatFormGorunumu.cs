using GencPusula.Web.Models;

namespace GencPusula.Web.ViewModels
{
    public class FirsatFormGorunumu
    {
        public Firsat Firsat { get; set; } = new();
        public List<string> Kategoriler { get; set; } = new();
        public string FormId { get; set; } = "firsatFormu";
        public string FormAction { get; set; } = string.Empty;
        public string KaydetMetni { get; set; } = "Kaydet";
        public string? VazgecUrl { get; set; }
    }
}

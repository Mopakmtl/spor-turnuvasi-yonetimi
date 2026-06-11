using System.ComponentModel.DataAnnotations;

namespace TurnuvaYonetimi.Models
{
    public class Takim
    {
        public int Id { get; set; }
        [Required, StringLength(100)] public string Ad { get; set; }
        public string? LogoUrl { get; set; }
        public int KurulusYili { get; set; }
        public int Puan { get; set; }
        public int Galibiyet { get; set; }
        public int Beraberlik { get; set; }
        public int Maglubiyet { get; set; }

        public ICollection<Oyuncu> Oyuncular { get; set; } = new List<Oyuncu>();
        public ICollection<Mac> EvSahibiMaclar { get; set; } = new List<Mac>();
        public ICollection<Mac> DeplasmanMaclar { get; set; } = new List<Mac>();
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TurnuvaYonetimi.Models
{
    public class Oyuncu
    {
        public int Id { get; set; }
        [Required, StringLength(100)] public string AdSoyad { get; set; }
        public int Yas { get; set; }
        [StringLength(50)] public string Mevki { get; set; }
        public int TakimId { get; set; }
        public int FormaNo { get; set; }

        [ForeignKey("TakimId")]
        public Takim? Takim { get; set; }
    }
}

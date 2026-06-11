using System.ComponentModel.DataAnnotations.Schema;

namespace TurnuvaYonetimi.Models
{
    public class Mac
    {
        public int Id { get; set; }
        public int EvSahibiTakimId { get; set; }
        public int DeplasmanTakimId { get; set; }
        public int? EvSahibiSkor { get; set; }
        public int? DeplasmanSkor { get; set; }
        public DateTime MacTarihi { get; set; }
        public int Hafta { get; set; }
        public bool OynandiMi { get; set; }

        [ForeignKey("EvSahibiTakimId")]
        public Takim? EvSahibiTakim { get; set; }
        [ForeignKey("DeplasmanTakimId")]
        public Takim? DeplasmanTakim { get; set; }
    }
}

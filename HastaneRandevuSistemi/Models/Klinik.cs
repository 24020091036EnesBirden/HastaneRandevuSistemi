namespace HastaneRandevuSistemi.Models
{
    public class Klinik
    {
        public int ID { get; set; }
        public string KlinikAdı { get; set; } = string.Empty;
        public int KatNo { get; set; }
        public string? Uzmanlık { get; set; }
    }
}
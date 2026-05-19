namespace HastaneRandevuSistemi.Models
{
    public class Doktor
    {
        public int ID { get; set; }
        public int KlinikID { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string? Unvan { get; set; }

        // Arayüzde kliniğin adını da göstermek istersek diye bu mülkü ekliyoruz
        public string KlinikAdı { get; set; } = string.Empty;
    }
}
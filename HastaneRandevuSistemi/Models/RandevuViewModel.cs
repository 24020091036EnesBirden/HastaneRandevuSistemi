using System;

namespace HastaneRandevuSistemi.Models
{
    public class RandevuViewModel
    {
        // Doktor Bilgileri (Ekranda göstermek için)
        public int DoktorID { get; set; }
        public string DoktorAdSoyad { get; set; } = string.Empty;
        public string KlinikAdı { get; set; } = string.Empty;

        // Formdan Gelecek Hasta Bilgileri
        public string TCKimlik { get; set; } = string.Empty;
        public string HastaAdSoyad { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string KanGrubu { get; set; } = string.Empty;

        // Formdan Gelecek Randevu Bilgileri
        public DateTime RandevuTarihi { get; set; } = DateTime.Now;
        public string Şikayet { get; set; } = string.Empty;
    }
}
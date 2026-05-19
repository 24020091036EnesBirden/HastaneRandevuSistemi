using System;

namespace HastaneRandevuSistemi.Models
{
    public class GecmisRandevuViewModel
    {
        public int RandevuID { get; set; }
        public string DoktorAdSoyad { get; set; } = string.Empty;
        public string KlinikAdı { get; set; } = string.Empty;
        public DateTime RandevuTarihi { get; set; }
        public string? Şikayet { get; set; }

        // Reçete Bilgileri (İlişkili tablodan gelecek)
        public string? İlaçListesi { get; set; }
        public string? KullanımTalimatı { get; set; }
    }
}
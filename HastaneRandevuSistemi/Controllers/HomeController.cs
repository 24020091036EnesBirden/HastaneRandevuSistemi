using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using HastaneRandevuSistemi.Models;

namespace HastaneRandevuSistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString;

        public HomeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // EKRAN 1: Klinik Listesi (Ana Sayfa)
        public IActionResult Index()
        {
            List<Klinik> klinikListesi = new List<Klinik>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT ID, KlinikAdı, KatNo, Uzmanlık FROM Klinikler";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            klinikListesi.Add(new Klinik
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                KlinikAdı = reader["KlinikAdı"].ToString()!,
                                KatNo = Convert.ToInt32(reader["KatNo"]),
                                Uzmanlık = reader["Uzmanlık"]?.ToString()
                            });
                        }
                    }
                }
            }
            return View(klinikListesi);
        }

        // EKRAN 2: Seçilen Kliniğe Ait Doktorların Listesi
        public IActionResult DoktorSecimi(int clinicId)
        {
            List<Doktor> doktorListesi = new List<Doktor>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT d.ID, d.KlinikID, d.AdSoyad, d.Unvan, k.KlinikAdı 
                                 FROM Doktorlar d 
                                 INNER JOIN Klinikler k ON d.KlinikID = k.ID 
                                 WHERE d.KlinikID = @klinikParametresi";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@klinikParametresi", clinicId);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            doktorListesi.Add(new Doktor
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                KlinikID = Convert.ToInt32(reader["KlinikID"]),
                                AdSoyad = reader["AdSoyad"].ToString()!,
                                Unvan = reader["Unvan"]?.ToString(),
                                KlinikAdı = reader["KlinikAdı"].ToString()!
                            });
                        }
                    }
                }
            }

            if (doktorListesi.Count > 0)
            {
                ViewBag.KlinikAdi = doktorListesi[0].KlinikAdı;
            }
            else
            {
                ViewBag.KlinikAdi = "Seçilen Klinik";
            }

            return View(doktorListesi);
        }

        // EKRAN 3 (GET): Randevu Oluşturma Form Ekranı
        public IActionResult RandevuOlustur(int docId)
        {
            RandevuViewModel model = new RandevuViewModel();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT d.ID, d.AdSoyad, k.KlinikAdı 
                                 FROM Doktorlar d 
                                 INNER JOIN Klinikler k ON d.KlinikID = k.ID 
                                 WHERE d.ID = @docParam";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@docParam", docId);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.DoktorID = Convert.ToInt32(reader["ID"]);
                            model.DoktorAdSoyad = reader["AdSoyad"].ToString()!;
                            model.KlinikAdı = reader["KlinikAdı"].ToString()!;
                        }
                    }
                }
            }
            return View(model);
        }

        // EKRAN 3 (POST): Form Verilerini Veritabanına Kaydetme
        [HttpPost]
        public IActionResult RandevuKaydet(RandevuViewModel gelenVeri)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                int hastaId = 0;

                string hastaKontrolQuery = "SELECT ID FROM Hastalar WHERE TCKimlik = @tc";
                using (SqlCommand cmdKontrol = new SqlCommand(hastaKontrolQuery, conn))
                {
                    cmdKontrol.Parameters.AddWithValue("@tc", gelenVeri.TCKimlik ?? "");
                    object result = cmdKontrol.ExecuteScalar();

                    if (result != null)
                    {
                        hastaId = Convert.ToInt32(result);
                    }
                }

                if (hastaId == 0)
                {
                    string hastaInsertQuery = @"INSERT INTO Hastalar (TCKimlik, AdSoyad, Telefon, KanGrubu) 
                                                OUTPUT INSERTED.ID 
                                                VALUES (@tc, @ad, @tel, @kan)";

                    using (SqlCommand cmdHastaEkle = new SqlCommand(hastaInsertQuery, conn))
                    {
                        cmdHastaEkle.Parameters.AddWithValue("@tc", gelenVeri.TCKimlik ?? "");
                        cmdHastaEkle.Parameters.AddWithValue("@ad", gelenVeri.HastaAdSoyad ?? "");
                        cmdHastaEkle.Parameters.AddWithValue("@tel", gelenVeri.Telefon ?? "");
                        cmdHastaEkle.Parameters.AddWithValue("@kan", gelenVeri.KanGrubu ?? "");

                        hastaId = (int)cmdHastaEkle.ExecuteScalar();
                    }
                }

                string randevuInsertQuery = @"INSERT INTO Randevular (HastaID, DoktorID, RandevuTarihi, Şikayet) 
                                              VALUES (@hastaId, @doktorId, @tarih, @sikayet)";

                using (SqlCommand cmdRandevuEkle = new SqlCommand(randevuInsertQuery, conn))
                {
                    cmdRandevuEkle.Parameters.AddWithValue("@hastaId", hastaId);
                    cmdRandevuEkle.Parameters.AddWithValue("@doktorId", gelenVeri.DoktorID);
                    cmdRandevuEkle.Parameters.AddWithValue("@tarih", gelenVeri.RandevuTarihi);
                    cmdRandevuEkle.Parameters.AddWithValue("@sikayet", (object)gelenVeri.Şikayet ?? DBNull.Value);

                    cmdRandevuEkle.ExecuteNonQuery();
                }
            }

            TempData["BasariMesaji"] = "Randevunuz başarıyla oluşturulmuştur!";
            return RedirectToAction("Index");
        }

        // EKRAN 4: Hasta Randevu Geçmişi Arama ve Listeleme Sayfası
        public IActionResult HastaGecmisi(string tcKimlik)
        {
            List<GecmisRandevuViewModel> gecmisListesi = new List<GecmisRandevuViewModel>();
            ViewBag.ArananTC = tcKimlik;

            if (string.IsNullOrEmpty(tcKimlik))
            {
                return View(gecmisListesi); // TC girilmediyse boş liste dönsün
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // ÇOKLU TABLO BAĞLANTISI (JOIN): Randevular, Hastalar, Doktorlar, Klinikler ve Reçeteler tablolarını birbirine bağlıyoruz
                string query = @"SELECT r.ID AS RandevuID, r.RandevuTarihi, r.Şikayet, 
                                        d.AdSoyad AS DoktorAdı, k.KlinikAdı, 
                                        rec.İlaçListesi, rec.KullanımTalimatı
                                 FROM Randevular r
                                 INNER JOIN Hastalar h ON r.HastaID = h.ID
                                 INNER JOIN Doktorlar d ON r.DoktorID = d.ID
                                 INNER JOIN Klinikler k ON d.KlinikID = k.ID
                                 LEFT JOIN Reçeteler rec ON r.ID = rec.RandevuID
                                 WHERE h.TCKimlik = @tcParam
                                 ORDER BY r.RandevuTarihi DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tcParam", tcKimlik);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            gecmisListesi.Add(new GecmisRandevuViewModel
                            {
                                RandevuID = Convert.ToInt32(reader["RandevuID"]),
                                RandevuTarihi = Convert.ToDateTime(reader["RandevuTarihi"]),
                                Şikayet = reader["Şikayet"]?.ToString(),
                                DoktorAdSoyad = reader["DoktorAdı"].ToString()!,
                                KlinikAdı = reader["KlinikAdı"].ToString()!,
                                İlaçListesi = reader["İlaçListesi"]?.ToString(),
                                KullanımTalimatı = reader["KullanımTalimatı"]?.ToString()
                            });
                        }
                    }
                }
            }

            return View(gecmisListesi);
        }
    }
}
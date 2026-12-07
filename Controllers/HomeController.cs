using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KararMate.Controllers
{
    public class HomeController : Controller
    {
        // =======================================================
        // ANA SAYFA
        // =======================================================

        public IActionResult Index()
        {
            return View();
        }


        // =======================================================
        // NASIL ÇALIÞIR
        // =======================================================

        public IActionResult NasilCalisir()
        {
            return View();
        }


        // =======================================================
        // KARAR OLUÞTURMA
        // =======================================================

        public IActionResult KararOlustur(string? tur)
        {
            // Kullanýcý kategori seçmediyse varsayýlan olarak
            // kendi kararýný oluþturma seçeneði kullanýlýr.
            if (string.IsNullOrEmpty(tur))
            {
                tur = "Kendi Kararým";
            }


            // Bilgisayar seçildiyse artýk normal kriter ekranýna
            // gitmiyoruz.
            //
            // Önce kullanýcýya bilgisayarý ne amaçla kullanacaðýný
            // soracaðýmýz özel ekrana gidiyoruz.
            if (tur == "Bilgisayar")
            {
                return RedirectToAction("BilgisayarProfil");
            }


            // Seçilen karar türünü View'a gönder.
            ViewBag.KararTuru = tur;


            // Diðer kategoriler için hazýr kriterler.
            ViewBag.Kriterler = tur switch
            {
                "Staj" => new List<string>
                {
                    "Öðrenme Fýrsatý",
                    "Maaþ",
                    "Ulaþým",
                    "Çalýþma Ortamý"
                },

                "Telefon" => new List<string>
                {
                    "Fiyat",
                    "Kamera",
                    "Pil Ömrü",
                    "Performans"
                },

                "Kurs" => new List<string>
                {
                    "Fiyat",
                    "Eðitim Ýçeriði",
                    "Eðitim Süresi",
                    "Eðitmen Kalitesi"
                },

                "Ürün" => new List<string>
                {
                    "Fiyat",
                    "Kalite",
                    "Kullaným Kolaylýðý",
                    "Dayanýklýlýk"
                },

                _ => new List<string>()
            };


            return View();
        }


        // =======================================================
        // GENEL KARAR SÝSTEMÝ - SEÇENEKLER
        // =======================================================

        [HttpPost]
        public IActionResult Secenekler(
            string kararTuru,
            string kararBasligi,
            List<string> kriterAdlari,
            List<int> kriterAgirlari)
        {
            if (kriterAdlari == null || kriterAdlari.Count == 0)
            {
                return Content("Kriter bulunamadý.");
            }


            if (kriterAgirlari == null || kriterAgirlari.Count == 0)
            {
                return Content("Kriter aðýrlýklarý bulunamadý.");
            }


            ViewBag.KararTuru = kararTuru;
            ViewBag.KararBasligi = kararBasligi;
            ViewBag.KriterAdlari = kriterAdlari;
            ViewBag.KriterAgirlari = kriterAgirlari;


            return View();
        }


        // =======================================================
        // GENEL KARAR SÝSTEMÝ - SONUÇ
        // =======================================================

        [HttpPost]
        public IActionResult Sonuc()
        {
            var form = Request.Form;


            // Karar bilgileri
            string kararTuru = form["kararTuru"].ToString();
            string kararBasligi = form["kararBasligi"].ToString();


            // Kriterler
            List<string> kriterAdlari =
                form["kriterAdlari"].ToList();

            List<int> kriterAgirlari =
                form["kriterAgirlari"]
                    .Select(x => int.Parse(x))
                    .ToList();


            // Seçenekler
            List<string> secenekAdlari =
                form["secenekAdlari"].ToList();


            // Puanlar
            List<int> puanlar =
                form["puanlar"]
                    .Select(x => int.Parse(x))
                    .ToList();


            if (kriterAdlari.Count == 0)
            {
                return Content("Kriter bulunamadý.");
            }


            if (kriterAgirlari.Count != kriterAdlari.Count)
            {
                return Content("Kriter ve aðýrlýk sayýsý uyuþmuyor.");
            }


            if (secenekAdlari.Count == 0)
            {
                return Content("En az bir seçenek eklenmelidir.");
            }


            int kriterSayisi = kriterAdlari.Count;

            int beklenenPuanSayisi =
                secenekAdlari.Count * kriterSayisi;


            if (puanlar.Count != beklenenPuanSayisi)
            {
                return Content(
                    $"Puan sayýsý uyuþmuyor. Beklenen: {beklenenPuanSayisi}, Gelen: {puanlar.Count}"
                );
            }


            List<double> toplamPuanlar =
                new List<double>();


            for (int i = 0; i < secenekAdlari.Count; i++)
            {
                double toplam = 0;


                for (int j = 0; j < kriterSayisi; j++)
                {
                    int puanIndex =
                        (i * kriterSayisi) + j;

                    double agirlik =
                        kriterAgirlari[j] / 100.0;

                    double puan =
                        puanlar[puanIndex];

                    toplam += puan * agirlik;
                }


                toplamPuanlar.Add(
                    Math.Round(toplam, 2)
                );
            }


            double enYuksekPuan =
                toplamPuanlar.Max();


            int kazananIndex =
                toplamPuanlar.IndexOf(enYuksekPuan);


            ViewBag.KararTuru = kararTuru;
            ViewBag.KararBasligi = kararBasligi;
            ViewBag.KriterAdlari = kriterAdlari;
            ViewBag.KriterAgirlari = kriterAgirlari;
            ViewBag.SecenekAdlari = secenekAdlari;
            ViewBag.ToplamPuanlar = toplamPuanlar;
            ViewBag.KazananIndex = kazananIndex;
            ViewBag.Kazanan = secenekAdlari[kazananIndex];
            ViewBag.EnYuksekPuan = enYuksekPuan;


            return View();
        }


        // =======================================================
        // BÝLGÝSAYAR PROFÝLÝ
        //
        // Kullanýcý burada bilgisayarý ne amaçla kullanacaðýný,
        // istediði markayý, bilgisayar türünü ve bütçesini seçer.
        // =======================================================

        [HttpGet]
        public IActionResult BilgisayarProfil()
        {
            // Marka seçenekleri
            ViewBag.Markalar = new List<string>
            {
                "Marka fark etmez",
                "Lenovo",
                "ASUS",
                "HP",
                "Acer",
                "MSI",
                "Dell"
            };


            // Kullaným amaçlarý
            ViewBag.KullanimAlanlari = new List<string>
            {
                "Oyun",
                "Yazýlým geliþtirme",
                "Ofis / günlük kullaným",
                "Eðitim",
                "Tasarým / grafik",
                "Video düzenleme"
            };


            // Bilgisayar türleri
            ViewBag.BilgisayarTurleri = new List<string>
            {
                "Fark etmez",
                "Oyun bilgisayarý",
                "Ofis bilgisayarý",
                "Ýnce ve hafif"
            };


            return View();
        }


        // =======================================================
        // BÝLGÝSAYAR PROFÝLÝ - SONUÇ
        // =======================================================

        [HttpPost]
        public IActionResult BilgisayarProfil(
            List<string> kullanimAmaclari,
            string marka,
            string bilgisayarTuru,
            int butce,
            string oncelik)
        {
            // Hiç kullaným amacý seçilmediyse
            // genel kullaným kabul ediyoruz.
            if (kullanimAmaclari == null ||
                kullanimAmaclari.Count == 0)
            {
                kullanimAmaclari = new List<string>
                {
                    "Ofis / günlük kullaným"
                };
            }


            // ===================================================
            // SÝSTEMDEKÝ ÖRNEK BÝLGÝSAYARLAR
            //
            // Bugün yetiþmesi için gerçek maðaza baðlantýsý
            // kullanmýyoruz.
            //
            // Bunlar sistemin karar motorunu göstermek için
            // oluþturulmuþ örnek cihazlardýr.
            // ===================================================

            List<BilgisayarAday> bilgisayarlar =
                new List<BilgisayarAday>
                {
                    new BilgisayarAday
                    {
                        Ad = "Lenovo Legion Pro",
                        Marka = "Lenovo",
                        Tur = "Oyun bilgisayarý",
                        Fiyat = 55000,
                        Oyun = 10,
                        Yazilim = 9,
                        Ofis = 7,
                        Tasarim = 9,
                        Video = 9,
                        Egitim = 8,
                        Tasinabilirlik = 5,
                        GenelPerformans = 10
                    },

                    new BilgisayarAday
                    {
                        Ad = "ASUS TUF Gaming",
                        Marka = "ASUS",
                        Tur = "Oyun bilgisayarý",
                        Fiyat = 48000,
                        Oyun = 9,
                        Yazilim = 9,
                        Ofis = 7,
                        Tasarim = 8,
                        Video = 8,
                        Egitim = 8,
                        Tasinabilirlik = 6,
                        GenelPerformans = 9
                    },

                    new BilgisayarAday
                    {
                        Ad = "Lenovo IdeaPad",
                        Marka = "Lenovo",
                        Tur = "Ofis bilgisayarý",
                        Fiyat = 30000,
                        Oyun = 4,
                        Yazilim = 8,
                        Ofis = 9,
                        Tasarim = 6,
                        Video = 5,
                        Egitim = 9,
                        Tasinabilirlik = 9,
                        GenelPerformans = 7
                    },

                    new BilgisayarAday
                    {
                        Ad = "HP Pavilion",
                        Marka = "HP",
                        Tur = "Ofis bilgisayarý",
                        Fiyat = 33000,
                        Oyun = 5,
                        Yazilim = 8,
                        Ofis = 9,
                        Tasarim = 7,
                        Video = 6,
                        Egitim = 9,
                        Tasinabilirlik = 8,
                        GenelPerformans = 8
                    },

                    new BilgisayarAday
                    {
                        Ad = "MSI Modern",
                        Marka = "MSI",
                        Tur = "Ýnce ve hafif",
                        Fiyat = 42000,
                        Oyun = 6,
                        Yazilim = 8,
                        Ofis = 9,
                        Tasarim = 8,
                        Video = 7,
                        Egitim = 9,
                        Tasinabilirlik = 10,
                        GenelPerformans = 8
                    },

                    new BilgisayarAday
                    {
                        Ad = "Acer Aspire",
                        Marka = "Acer",
                        Tur = "Ýnce ve hafif",
                        Fiyat = 28000,
                        Oyun = 4,
                        Yazilim = 7,
                        Ofis = 9,
                        Tasarim = 6,
                        Video = 5,
                        Egitim = 9,
                        Tasinabilirlik = 9,
                        GenelPerformans = 7
                    }
                };


            // ===================================================
            // PUANLAMA
            // ===================================================

            List<BilgisayarSonuc> sonuclar =
                new List<BilgisayarSonuc>();


            foreach (var bilgisayar in bilgisayarlar)
            {
                double puan = 0;


                // ------------------------------------------------
                // 1. KULLANIM AMACI
                //
                // En önemli bölüm.
                // Kullanýcýnýn seçtiði amaçlara göre puan hesaplanýr.
                // ------------------------------------------------

                double kullanimPuani = 0;


                foreach (string amac in kullanimAmaclari)
                {
                    kullanimPuani += amac switch
                    {
                        "Oyun" => bilgisayar.Oyun,
                        "Yazýlým geliþtirme" => bilgisayar.Yazilim,
                        "Ofis / günlük kullaným" => bilgisayar.Ofis,
                        "Eðitim" => bilgisayar.Egitim,
                        "Tasarým / grafik" => bilgisayar.Tasarim,
                        "Video düzenleme" => bilgisayar.Video,
                        _ => 0
                    };
                }


                kullanimPuani =
                    kullanimPuani / kullanimAmaclari.Count;


                // Kullaným amacý toplam puanýn %40'ý
                puan += kullanimPuani * 4;


                // ------------------------------------------------
                // 2. BÜTÇE
                //
                // Bütçe içinde kalýyorsa daha yüksek puan.
                // ------------------------------------------------

                double butcePuani;

                if (bilgisayar.Fiyat <= butce)
                {
                    butcePuani = 10;
                }
                else
                {
                    double fark =
                        bilgisayar.Fiyat - butce;

                    if (fark <= 5000)
                    {
                        butcePuani = 7;
                    }
                    else if (fark <= 10000)
                    {
                        butcePuani = 4;
                    }
                    else
                    {
                        butcePuani = 1;
                    }
                }


                // Bütçenin etkisi %20
                puan += butcePuani * 2;


                // ------------------------------------------------
                // 3. MARKA
                // ------------------------------------------------

                double markaPuani;

                if (marka == "Marka fark etmez")
                {
                    markaPuani = 10;
                }
                else if (bilgisayar.Marka == marka)
                {
                    markaPuani = 10;
                }
                else
                {
                    markaPuani = 5;
                }


                // Markanýn etkisi %15
                puan += markaPuani * 1.5;


                // ------------------------------------------------
                // 4. BÝLGÝSAYAR TÜRÜ
                // ------------------------------------------------

                double turPuani;

                if (bilgisayarTuru == "Fark etmez")
                {
                    turPuani = 10;
                }
                else if (bilgisayar.Tur == bilgisayarTuru)
                {
                    turPuani = 10;
                }
                else
                {
                    turPuani = 4;
                }


                // Türün etkisi %15
                puan += turPuani * 1.5;


                // ------------------------------------------------
                // 5. KULLANICI ÖNCELÝÐÝ
                // ------------------------------------------------

                if (oncelik == "Performans")
                {
                    puan += bilgisayar.GenelPerformans * 0.5;
                }
                else if (oncelik == "Taþýnabilirlik")
                {
                    puan += bilgisayar.Tasinabilirlik * 0.5;
                }
                else
                {
                    puan += bilgisayar.GenelPerformans * 0.25;
                    puan += bilgisayar.Tasinabilirlik * 0.25;
                }


                // Puaný 100 üzerinden göstermek için
                // normalleþtiriyoruz.
                double finalPuan =
                    Math.Round(
                        Math.Min(puan, 100),
                        1
                    );


                // ------------------------------------------------
                // NEDEN ÖNERÝLDÝ?
                // ------------------------------------------------

                string neden;


                if (bilgisayar.Fiyat <= butce &&
                    bilgisayarTuru != "Fark etmez" &&
                    bilgisayar.Tur == bilgisayarTuru)
                {
                    neden =
                        "Bütçenize uygun ve tercih ettiðiniz bilgisayar türüyle eþleþiyor.";
                }
                else if (kullanimPuani >= 8)
                {
                    neden =
                        "Seçtiðiniz kullaným amaçlarýnda güçlü bir uyumluluk gösteriyor.";
                }
                else if (marka != "Marka fark etmez" &&
                         bilgisayar.Marka == marka)
                {
                    neden =
                        "Tercih ettiðiniz markayla eþleþiyor.";
                }
                else
                {
                    neden =
                        "Genel kriterlerinize göre dengeli bir seçenek.";
                }


                sonuclar.Add(
                    new BilgisayarSonuc
                    {
                        Bilgisayar = bilgisayar,
                        Puan = finalPuan,
                        Neden = neden
                    }
                );
            }


            // En yüksek puanlý bilgisayar üstte olacak.
            sonuclar =
                sonuclar
                    .OrderByDescending(x => x.Puan)
                    .ToList();


            // Sonuç sayfasýna gönderilecek bilgiler.
            ViewBag.KullanimAmaclari = kullanimAmaclari;
            ViewBag.Marka = marka;
            ViewBag.BilgisayarTuru = bilgisayarTuru;
            ViewBag.Butce = butce;
            ViewBag.Oncelik = oncelik;
            ViewBag.Sonuclar = sonuclar;


            return View("BilgisayarSonuc");
        }


        // =======================================================
        // BÝLGÝSAYAR ADAYI SINIFI
        // =======================================================

        public class BilgisayarAday
        {
            public string Ad { get; set; } = "";

            public string Marka { get; set; } = "";

            public string Tur { get; set; } = "";

            public int Fiyat { get; set; }

            public int Oyun { get; set; }

            public int Yazilim { get; set; }

            public int Ofis { get; set; }

            public int Tasarim { get; set; }

            public int Video { get; set; }

            public int Egitim { get; set; }

            public int Tasinabilirlik { get; set; }

            public int GenelPerformans { get; set; }
        }


        // =======================================================
        // BÝLGÝSAYAR SONUÇ SINIFI
        // =======================================================

        public class BilgisayarSonuc
        {
            public BilgisayarAday Bilgisayar { get; set; }
                = new BilgisayarAday();

            public double Puan { get; set; }

            public string Neden { get; set; } = "";
        }
    }
}
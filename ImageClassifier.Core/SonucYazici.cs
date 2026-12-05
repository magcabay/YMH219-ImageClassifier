using System.Globalization;
using System.Text;

namespace ImageClassifier.Core
{
    // Tahmin sonuçlarını CSV dosyasına yazar
    public static class SonucYazici
    {
        // Türkçe Excel sütunları ';' ile ayırdığı için ayraç noktalı virgül
        public static void CsvKaydet(List<TahminSonucu> sonuclar, string dosyaYolu)
        {
            CultureInfo tr = CultureInfo.GetCultureInfo("tr-TR");

            using StreamWriter yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true));
            yazici.WriteLine("Dosya;Tahmin;Güven (%);Tüm skorlar;Hata");

            foreach (TahminSonucu s in sonuclar)
            {
                string skorlar = string.Join(" | ",
                    s.Skorlar.Select(k => TahminSonucu.GorunenAd(k.Etiket) + "=" + (k.Olasilik * 100).ToString("F2", tr)));

                yazici.WriteLine(string.Join(";",
                    Kacir(s.DosyaYolu),
                    Kacir(TahminSonucu.GorunenAd(s.Etiket)),
                    s.Basarili ? (s.Guven * 100).ToString("F2", tr) : "",
                    Kacir(skorlar),
                    Kacir(s.HataMesaji ?? "")));
            }
        }

        private static string Kacir(string metin)
        {
            return "\"" + metin.Replace("\"", "\"\"") + "\"";
        }
    }
}

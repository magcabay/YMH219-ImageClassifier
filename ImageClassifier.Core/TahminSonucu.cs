namespace ImageClassifier.Core
{
    // Bir kategorinin olasılığı
    public class SinifSkoru
    {
        public string Etiket { get; }
        public float Olasilik { get; }

        public SinifSkoru(string etiket, float olasilik)
        {
            Etiket = etiket;
            Olasilik = olasilik;
        }
    }

    // Arayüzün kullandığı sonuç: tahmin + bütün sınıfların skorları
    public class TahminSonucu
    {
        // bu değerin altındaki tahminler "emin değil" sayılır
        public const float GuvenEsigi = 0.60f;

        public string DosyaYolu { get; }
        public List<SinifSkoru> Skorlar { get; } // en yüksek skor başta
        public string HataMesaji { get; }

        public string Etiket => Basarili ? Skorlar[0].Etiket : "";
        public float Guven => Basarili ? Skorlar[0].Olasilik : 0;
        public bool Basarili => HataMesaji == null;
        public bool EminDegil => Basarili && Guven < GuvenEsigi;

        public TahminSonucu(string dosyaYolu, List<SinifSkoru> skorlar)
        {
            DosyaYolu = dosyaYolu;
            Skorlar = skorlar.OrderByDescending(s => s.Olasilik).ToList();
        }

        // toplu tahminde okunamayan dosyalar listeden kaybolmasın diye
        public TahminSonucu(string dosyaYolu, string hataMesaji)
        {
            DosyaYolu = dosyaYolu;
            Skorlar = new List<SinifSkoru>();
            HataMesaji = hataMesaji;
        }

        // klasör adları ASCII; ekranda Türkçe karakterli gösteriyoruz
        public static string GorunenAd(string etiket)
        {
            return etiket == "Ucgen" ? "Üçgen" : etiket;
        }
    }
}

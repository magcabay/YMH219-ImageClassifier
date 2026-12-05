using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Core
{
    // Kaydedilmiş modeli yükler ve tahmin alır (modelin tüketilmesi)
    public class GoruntuSiniflandirici : IDisposable
    {
        private readonly PredictionEngine<GoruntuVerisi, ModelCiktisi> motor;

        public List<string> Etiketler { get; }

        public GoruntuSiniflandirici(string modelYolu)
        {
            if (!File.Exists(modelYolu))
                throw new FileNotFoundException("Model dosyası bulunamadı. Önce modeli eğitin.", modelYolu);

            try
            {
                MLContext ml = MlOrtami.Olustur();
                ITransformer model = ml.Model.Load(modelYolu, out _);
                motor = ml.Model.CreatePredictionEngine<GoruntuVerisi, ModelCiktisi>(model);
                Etiketler = EtiketleriOku(motor.OutputSchema);
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                throw new InvalidDataException("Model dosyası bozuk veya uyumsuz. Modeli yeniden eğitin.\n\n" + ex.Message, ex);
            }
        }

        public TahminSonucu Tahmin(string dosyaYolu)
        {
            if (!File.Exists(dosyaYolu))
                throw new FileNotFoundException("Görüntü dosyası bulunamadı: " + dosyaYolu, dosyaYolu);

            if (!VeriSetiOkuyucu.GecerliGoruntuMu(dosyaYolu))
                throw new InvalidDataException("Dosya geçerli bir görüntü değil veya bozuk: " + Path.GetFileName(dosyaYolu));

            ModelCiktisi cikti = motor.Predict(new GoruntuVerisi { DosyaYolu = Path.GetFullPath(dosyaYolu) });

            List<SinifSkoru> skorlar = Etiketler
                .Select((etiket, i) => new SinifSkoru(etiket, cikti.Skorlar[i]))
                .ToList();

            return new TahminSonucu(dosyaYolu, skorlar);
        }

        // klasördeki bütün görüntüleri tahmin eder; bozuk dosya diğerlerini durdurmaz
        public List<TahminSonucu> TopluTahmin(string klasor)
        {
            List<TahminSonucu> sonuclar = new List<TahminSonucu>();
            foreach (string dosya in VeriSetiOkuyucu.GoruntuDosyalari(klasor))
            {
                try
                {
                    sonuclar.Add(Tahmin(dosya));
                }
                catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException)
                {
                    sonuclar.Add(new TahminSonucu(dosya, ex.Message));
                }
            }
            return sonuclar;
        }

        // Score dizisinin hangi sırada hangi kategoriye ait olduğu modelin şemasında yazıyor
        private static List<string> EtiketleriOku(DataViewSchema sema)
        {
            VBuffer<ReadOnlyMemory<char>> adlar = default;
            sema["Score"].GetSlotNames(ref adlar);
            return adlar.DenseValues().Select(a => a.ToString()).ToList();
        }

        public void Dispose()
        {
            motor.Dispose();
        }
    }
}

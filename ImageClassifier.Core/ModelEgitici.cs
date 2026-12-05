using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Image;

namespace ImageClassifier.Core
{
    // Eğitim bittiğinde arayüze gösterilen özet
    public class EgitimRaporu
    {
        public int KategoriSayisi { get; set; }
        public int EgitimAdedi { get; set; }
        public int TestAdedi { get; set; }
        public double? TestDogrulugu { get; set; } // test klasörü yoksa null
        public TimeSpan Sure { get; set; }
    }

    // ResNet18 (önceden eğitilmiş ONNX modeli) ile özellik çıkarıp üstüne çok sınıflı sınıflandırıcı eğitir
    public class ModelEgitici
    {
        public EgitimRaporu Egit(string egitimKlasoru, string testKlasoru, string modelYolu)
        {
            DateTime baslangic = DateTime.Now;
            List<GoruntuVerisi> egitimVerisi = VeriSetiOkuyucu.EtiketliVeriOku(egitimKlasoru);

            int kategoriSayisi = egitimVerisi.Select(v => v.Etiket).Distinct().Count();
            if (kategoriSayisi < 2)
                throw new InvalidOperationException("Eğitim için en az iki kategori klasörü ve içlerinde görüntü olmalı.");

            MLContext ml = MlOrtami.Olustur();
            IDataView veri = ml.Data.ShuffleRows(ml.Data.LoadFromEnumerable(egitimVerisi), seed: 219);

            var hazirlik = ml.Transforms.Conversion.MapValueToKey("LabelKey", "Label")
                // 1) dosyadan görüntüyü oku, 2) 224x224 yap, 3) piksel dizisine çevir
                .Append(ml.Transforms.LoadImages("Resim", "", nameof(GoruntuVerisi.DosyaYolu)))
                .Append(ml.Transforms.ResizeImages("Resim", 224, 224, "Resim", ImageResizingEstimator.ResizingKind.Fill))
                .Append(ml.Transforms.ExtractPixels("Pikseller", "Resim"))
                // 4) ResNet18 her görüntüyü 512 sayılık bir özellik vektörüne indirger
                .Append(ml.Transforms.DnnFeaturizeImage("Features",
                    secici => secici.ModelSelector.ResNet18(ml, secici.OutputColumn, secici.InputColumn),
                    "Pikseller"))
                .AppendCacheCheckpoint(ml);

            var boruHatti = hazirlik
                // 5) asıl eğitilen kısım: özelliklerden kategoriyi öğrenen sınıflandırıcı
                .Append(ml.MulticlassClassification.Trainers.LbfgsMaximumEntropy("LabelKey", "Features"))
                .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel", "PredictedLabel"));

            ITransformer model = boruHatti.Fit(veri);

            EgitimRaporu rapor = new EgitimRaporu
            {
                KategoriSayisi = kategoriSayisi,
                EgitimAdedi = egitimVerisi.Count
            };

            if (Directory.Exists(testKlasoru))
            {
                // eğitimde görülmeyen etiketler ölçüme katılmaz
                HashSet<string> bilinen = egitimVerisi.Select(v => v.Etiket).ToHashSet();
                List<GoruntuVerisi> testVerisi = VeriSetiOkuyucu.EtiketliVeriOku(testKlasoru)
                    .Where(v => bilinen.Contains(v.Etiket)).ToList();

                if (testVerisi.Count > 0)
                {
                    IDataView tahminler = model.Transform(ml.Data.LoadFromEnumerable(testVerisi));
                    MulticlassClassificationMetrics olcum = ml.MulticlassClassification.Evaluate(tahminler, "LabelKey");
                    rapor.TestAdedi = testVerisi.Count;
                    rapor.TestDogrulugu = olcum.MicroAccuracy;
                }
            }

            string klasor = Path.GetDirectoryName(Path.GetFullPath(modelYolu));
            Directory.CreateDirectory(klasor);

            // yarım kalan bir yazma eski modeli bozmasın diye önce geçici dosya
            string gecici = modelYolu + ".tmp";
            ml.Model.Save(model, veri.Schema, gecici);
            File.Move(gecici, modelYolu, true);

            rapor.Sure = DateTime.Now - baslangic;
            return rapor;
        }
    }
}

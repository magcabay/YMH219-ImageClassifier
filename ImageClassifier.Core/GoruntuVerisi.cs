using Microsoft.ML.Data;

namespace ImageClassifier.Core
{
    // Modele giren tek bir örnek: görüntünün yolu ve (eğitimde) etiketi
    public class GoruntuVerisi
    {
        public string DosyaYolu { get; set; } = "";

        [ColumnName("Label")]
        public string Etiket { get; set; } = "";
    }

    // Modelin Predict çıktısı
    public class ModelCiktisi
    {
        [ColumnName("PredictedLabel")]
        public string TahminEdilenEtiket { get; set; }

        [ColumnName("Score")]
        public float[] Skorlar { get; set; }
    }
}

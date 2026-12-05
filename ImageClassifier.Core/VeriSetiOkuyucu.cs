using SkiaSharp;

namespace ImageClassifier.Core
{
    // Klasör yapısından etiketli veri okur: <kök>/<KategoriAdı>/*.png
    public static class VeriSetiOkuyucu
    {
        private static readonly string[] Uzantilar = { ".png", ".jpg", ".jpeg", ".bmp" };

        public static List<string> GoruntuDosyalari(string klasor)
        {
            if (!Directory.Exists(klasor))
                throw new DirectoryNotFoundException("Klasör bulunamadı: " + klasor);

            return Directory.EnumerateFiles(klasor)
                .Where(d => Uzantilar.Contains(Path.GetExtension(d).ToLowerInvariant()))
                .OrderBy(d => d)
                .ToList();
        }

        public static List<GoruntuVerisi> EtiketliVeriOku(string kokKlasor)
        {
            if (!Directory.Exists(kokKlasor))
                throw new DirectoryNotFoundException("Veri seti klasörü bulunamadı: " + kokKlasor);

            List<GoruntuVerisi> veriler = new List<GoruntuVerisi>();

            // her alt klasör bir kategori
            foreach (string klasor in Directory.EnumerateDirectories(kokKlasor).OrderBy(k => k))
            {
                string etiket = Path.GetFileName(klasor);
                foreach (string dosya in GoruntuDosyalari(klasor))
                {
                    if (GecerliGoruntuMu(dosya))
                        veriler.Add(new GoruntuVerisi { DosyaYolu = Path.GetFullPath(dosya), Etiket = etiket });
                }
            }

            return veriler;
        }

        // uzantısı doğru ama içi bozuk dosyaları yakalamak için görüntüyü gerçekten çözmeyi deniyoruz
        public static bool GecerliGoruntuMu(string dosyaYolu)
        {
            try
            {
                using SKBitmap resim = SKBitmap.Decode(dosyaYolu);
                return resim != null && resim.Width > 0 && resim.Height > 0;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                return false;
            }
        }
    }
}

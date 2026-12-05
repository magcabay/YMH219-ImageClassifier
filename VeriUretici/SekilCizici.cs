using SkiaSharp;

namespace VeriUretici
{
    // Rastgele renk, boyut, konum ve açıyla tek bir şekil çizen sınıf
    public class SekilCizici
    {
        private const int Boyut = 224; // ResNet18 giriş boyutu
        private readonly Random rastgele;

        public SekilCizici(int tohum)
        {
            rastgele = new Random(tohum); // aynı tohum aynı veri setini üretir
        }

        public void Ciz(string kategori, string dosyaYolu)
        {
            using SKBitmap resim = new SKBitmap(Boyut, Boyut);
            using SKCanvas tuval = new SKCanvas(resim);

            // açık renkli arka plan, koyu renkli şekil: şekil her zaman seçilebilsin
            tuval.Clear(RastgeleRenk(180, 256));

            using SKPaint boya = new SKPaint
            {
                Color = RastgeleRenk(0, 150),
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            };

            float yaricap = rastgele.Next(40, 90);
            float x = rastgele.Next((int)yaricap, Boyut - (int)yaricap);
            float y = rastgele.Next((int)yaricap, Boyut - (int)yaricap);

            tuval.Translate(x, y);
            tuval.RotateDegrees(rastgele.Next(0, 360));

            switch (kategori)
            {
                case "Daire":
                    tuval.DrawCircle(0, 0, yaricap, boya);
                    break;
                case "Kare":
                    CokgenCiz(tuval, boya, 4, yaricap);
                    break;
                case "Ucgen":
                    CokgenCiz(tuval, boya, 3, yaricap);
                    break;
                default:
                    throw new ArgumentException("Bilinmeyen kategori: " + kategori);
            }

            tuval.ResetMatrix();
            GurultuEkle(tuval);

            using SKImage goruntu = SKImage.FromBitmap(resim);
            using SKData veri = goruntu.Encode(SKEncodedImageFormat.Png, 100);
            using FileStream akis = File.Create(dosyaYolu);
            veri.SaveTo(akis);
        }

        private static void CokgenCiz(SKCanvas tuval, SKPaint boya, int kenar, float yaricap)
        {
            using SKPath yol = new SKPath();
            for (int i = 0; i < kenar; i++)
            {
                double aci = 2 * Math.PI * i / kenar;
                float px = (float)(yaricap * Math.Cos(aci));
                float py = (float)(yaricap * Math.Sin(aci));
                if (i == 0) yol.MoveTo(px, py);
                else yol.LineTo(px, py);
            }
            yol.Close();
            tuval.DrawPath(yol, boya);
        }

        // modelin yalnızca tertemiz görüntülere alışmaması için küçük noktalar
        private void GurultuEkle(SKCanvas tuval)
        {
            using SKPaint boya = new SKPaint();
            for (int i = 0; i < 150; i++)
            {
                boya.Color = RastgeleRenk(0, 256);
                tuval.DrawCircle(rastgele.Next(Boyut), rastgele.Next(Boyut), 1, boya);
            }
        }

        private SKColor RastgeleRenk(int alt, int ust)
        {
            return new SKColor((byte)rastgele.Next(alt, ust), (byte)rastgele.Next(alt, ust), (byte)rastgele.Next(alt, ust));
        }
    }
}

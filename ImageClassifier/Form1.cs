using ImageClassifier.Core;

namespace ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly string veriSetiKlasoru = Path.Combine(AppContext.BaseDirectory, "VeriSeti");
        private readonly string modelYolu = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-ImageClassifier", "model.zip");

        private GoruntuSiniflandirici siniflandirici;
        private List<TahminSonucu> sonuclar = new List<TahminSonucu>();
        private bool mesgul;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!File.Exists(modelYolu))
                lblDurum.Text = "Henüz model yok. Önce \"Modeli Eğit\" düğmesine basın.";
            else
                ModeliYukle();

            DugmeleriAyarla();
        }

        private void ModeliYukle()
        {
            siniflandirici?.Dispose();
            siniflandirici = null;

            try
            {
                siniflandirici = new GoruntuSiniflandirici(modelYolu);
                lblDurum.Text = "Model yüklendi. Kategoriler: " +
                                string.Join(", ", siniflandirici.Etiketler.Select(TahminSonucu.GorunenAd));
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException)
            {
                lblDurum.Text = "Model yüklenemedi.";
                HataGoster(ex.Message);
            }
        }

        private async void btnEgit_Click(object sender, EventArgs e)
        {
            MesgulAyarla(true, "Model eğitiliyor, lütfen bekleyin...");
            try
            {
                // eğitim uzun sürdüğü için arayüz donmasın diye arka planda
                EgitimRaporu rapor = await Task.Run(() => new ModelEgitici().Egit(
                    Path.Combine(veriSetiKlasoru, "Egitim"), Path.Combine(veriSetiKlasoru, "Test"), modelYolu));

                ModeliYukle();

                string dogruluk = rapor.TestDogrulugu.HasValue
                    ? $"%{rapor.TestDogrulugu.Value * 100:F1} ({rapor.TestAdedi} test görüntüsü)"
                    : "ölçülemedi (test klasörü yok)";

                MessageBox.Show(this,
                    $"Eğitim tamamlandı.\n\nKategori sayısı: {rapor.KategoriSayisi}\n" +
                    $"Eğitim görüntüsü: {rapor.EgitimAdedi}\nTest doğruluğu: {dogruluk}\n" +
                    $"Süre: {rapor.Sure.TotalSeconds:F1} saniye (CPU)",
                    "Model Eğitimi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Eğitim başarısız.";
                HataGoster("Model eğitilemedi:\n" + ex.Message);
            }
            finally
            {
                MesgulAyarla(false, null);
            }
        }

        private async void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            using OpenFileDialog pencere = new OpenFileDialog
            {
                Title = "Sınıflandırılacak görüntüyü seçin",
                Filter = "Görüntü dosyaları|*.png;*.jpg;*.jpeg;*.bmp|Tüm dosyalar|*.*",
                InitialDirectory = Path.Combine(veriSetiKlasoru, "Test")
            };

            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            string dosya = pencere.FileName;
            MesgulAyarla(true, "Tahmin ediliyor...");
            try
            {
                TahminSonucu sonuc = await Task.Run(() => siniflandirici.Tahmin(dosya));
                SonucListesiniDoldur(new List<TahminSonucu> { sonuc });
                lblDurum.Text = "Tahmin tamamlandı: " + Path.GetFileName(dosya);
            }
            catch (Exception ex)
            {
                SonucuTemizle();
                lblDurum.Text = "Tahmin yapılamadı.";
                HataGoster(ex.Message);
            }
            finally
            {
                MesgulAyarla(false, null);
            }
        }

        private async void btnToplu_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog pencere = new FolderBrowserDialog
            {
                Description = "Görüntülerin bulunduğu klasörü seçin",
                UseDescriptionForTitle = true,
                InitialDirectory = Path.Combine(veriSetiKlasoru, "Test")
            };

            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            string klasor = pencere.SelectedPath;
            MesgulAyarla(true, "Klasör tahmin ediliyor...");
            try
            {
                List<TahminSonucu> liste = await Task.Run(() => siniflandirici.TopluTahmin(klasor));
                if (liste.Count == 0)
                {
                    lblDurum.Text = "Klasörde görüntü yok.";
                    HataGoster("Seçilen klasörde png, jpg veya bmp dosyası bulunamadı.");
                    return;
                }

                SonucListesiniDoldur(liste);
                int hatali = liste.Count(s => !s.Basarili);
                lblDurum.Text = $"{liste.Count - hatali} görüntü tahmin edildi, {hatali} dosya okunamadı.";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Toplu tahmin yapılamadı.";
                HataGoster(ex.Message);
            }
            finally
            {
                MesgulAyarla(false, null);
            }
        }

        private void btnCsv_Click(object sender, EventArgs e)
        {
            using SaveFileDialog pencere = new SaveFileDialog
            {
                Filter = "CSV dosyası|*.csv",
                FileName = "tahminler.csv"
            };

            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                SonucYazici.CsvKaydet(sonuclar, pencere.FileName);
                lblDurum.Text = "Sonuçlar kaydedildi: " + pencere.FileName;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                HataGoster("Dosya kaydedilemedi:\n" + ex.Message);
            }
        }

        private void SonucListesiniDoldur(List<TahminSonucu> liste)
        {
            sonuclar = liste;
            SonucuTemizle();

            lstSonuclar.BeginUpdate();
            lstSonuclar.Items.Clear();
            foreach (TahminSonucu s in liste)
            {
                string tahmin = s.Basarili ? TahminSonucu.GorunenAd(s.Etiket) : "Okunamadı";
                string guven = s.Basarili ? $"%{s.Guven * 100:F1}" : "-";
                lstSonuclar.Items.Add(new ListViewItem(new[] { Path.GetFileName(s.DosyaYolu), tahmin, guven }) { Tag = s });
            }
            lstSonuclar.EndUpdate();

            lstSonuclar.Items[0].Selected = true;
            SonucGoster(liste[0]);
        }

        private void lstSonuclar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSonuclar.SelectedItems.Count > 0)
                SonucGoster((TahminSonucu)lstSonuclar.SelectedItems[0].Tag);
        }

        // seçili sonucu görüntüsü ve bütün sınıf skorlarıyla gösterir
        private void SonucGoster(TahminSonucu sonuc)
        {
            SonucuTemizle();

            if (!sonuc.Basarili)
            {
                lblSonuc.Text = "Okunamadı";
                lblGuven.Text = sonuc.HataMesaji;
                return;
            }

            GoruntuGoster(sonuc.DosyaYolu);

            lblSonuc.Text = "Tahmin: " + TahminSonucu.GorunenAd(sonuc.Etiket);
            lblSonuc.ForeColor = sonuc.EminDegil ? Color.DarkOrange : Color.DarkGreen;
            lblGuven.Text = $"Güven: %{sonuc.Guven * 100:F1}" +
                            (sonuc.EminDegil ? "\nModel emin değil; görüntü bilinen kategorilerden olmayabilir." : "");

            foreach (SinifSkoru skor in sonuc.Skorlar)
                lstSkorlar.Items.Add(new ListViewItem(new[] { TahminSonucu.GorunenAd(skor.Etiket), $"%{skor.Olasilik * 100:F2}" }));
        }

        private void GoruntuGoster(string dosyaYolu)
        {
            try
            {
                // dosya kilitli kalmasın diye kopyasını gösteriyoruz
                using FileStream akis = File.OpenRead(dosyaYolu);
                using Image resim = Image.FromStream(akis);
                picGoruntu.Image = new Bitmap(resim);
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException)
            {
                lblDurum.Text = "Görüntü gösterilemedi: " + ex.Message;
            }
        }

        private void SonucuTemizle()
        {
            picGoruntu.Image?.Dispose();
            picGoruntu.Image = null;
            lblSonuc.Text = "Tahmin: -";
            lblSonuc.ForeColor = SystemColors.ControlText;
            lblGuven.Text = "Güven: -";
            lstSkorlar.Items.Clear();
        }

        private void MesgulAyarla(bool deger, string durum)
        {
            mesgul = deger;
            UseWaitCursor = deger;
            if (durum != null) lblDurum.Text = durum;
            DugmeleriAyarla();
        }

        private void DugmeleriAyarla()
        {
            btnEgit.Enabled = !mesgul;
            btnGoruntuSec.Enabled = !mesgul && siniflandirici != null;
            btnToplu.Enabled = !mesgul && siniflandirici != null;
            btnCsv.Enabled = !mesgul && sonuclar.Count > 0;
            lstSonuclar.Enabled = !mesgul;
        }

        private void HataGoster(string mesaj)
        {
            MessageBox.Show(this, mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // eğitim/tahmin sürerken kapatılırsa model dosyası ve motor yarıda kalmasın
            if (mesgul && e.CloseReason == CloseReason.UserClosing)
                e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}

namespace ImageClassifier
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                siniflandirici?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnEgit = new Button();
            btnGoruntuSec = new Button();
            btnToplu = new Button();
            btnCsv = new Button();
            picGoruntu = new PictureBox();
            lblSonuc = new Label();
            lblGuven = new Label();
            lstSkorlar = new ListView();
            colSinif = new ColumnHeader();
            colOlasilik = new ColumnHeader();
            lstSonuclar = new ListView();
            colDosya = new ColumnHeader();
            colTahmin = new ColumnHeader();
            colGuven = new ColumnHeader();
            durumCubugu = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
            durumCubugu.SuspendLayout();
            SuspendLayout();
            //
            // btnEgit
            //
            btnEgit.Location = new Point(12, 12);
            btnEgit.Name = "btnEgit";
            btnEgit.Size = new Size(140, 34);
            btnEgit.Text = "Modeli Eğit";
            btnEgit.Click += btnEgit_Click;
            //
            // btnGoruntuSec
            //
            btnGoruntuSec.Location = new Point(158, 12);
            btnGoruntuSec.Name = "btnGoruntuSec";
            btnGoruntuSec.Size = new Size(140, 34);
            btnGoruntuSec.Text = "Görüntü Seç...";
            btnGoruntuSec.Click += btnGoruntuSec_Click;
            //
            // btnToplu
            //
            btnToplu.Location = new Point(304, 12);
            btnToplu.Name = "btnToplu";
            btnToplu.Size = new Size(160, 34);
            btnToplu.Text = "Klasörü Tahmin Et...";
            btnToplu.Click += btnToplu_Click;
            //
            // btnCsv
            //
            btnCsv.Location = new Point(470, 12);
            btnCsv.Name = "btnCsv";
            btnCsv.Size = new Size(160, 34);
            btnCsv.Text = "Sonuçları Kaydet...";
            btnCsv.Click += btnCsv_Click;
            //
            // picGoruntu
            //
            picGoruntu.BorderStyle = BorderStyle.FixedSingle;
            picGoruntu.Location = new Point(12, 58);
            picGoruntu.Name = "picGoruntu";
            picGoruntu.Size = new Size(320, 320);
            picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            picGoruntu.TabStop = false;
            //
            // lblSonuc
            //
            lblSonuc.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSonuc.Location = new Point(346, 58);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(412, 44);
            lblSonuc.Text = "Tahmin: -";
            //
            // lblGuven
            //
            lblGuven.Location = new Point(348, 106);
            lblGuven.Name = "lblGuven";
            lblGuven.Size = new Size(410, 44);
            lblGuven.Text = "Güven: -";
            //
            // lstSkorlar
            //
            lstSkorlar.Columns.AddRange(new ColumnHeader[] { colSinif, colOlasilik });
            lstSkorlar.FullRowSelect = true;
            lstSkorlar.Location = new Point(348, 158);
            lstSkorlar.Name = "lstSkorlar";
            lstSkorlar.Size = new Size(410, 220);
            lstSkorlar.View = View.Details;
            colSinif.Text = "Sınıf";
            colSinif.Width = 220;
            colOlasilik.Text = "Olasılık";
            colOlasilik.Width = 150;
            //
            // lstSonuclar
            //
            lstSonuclar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstSonuclar.Columns.AddRange(new ColumnHeader[] { colDosya, colTahmin, colGuven });
            lstSonuclar.FullRowSelect = true;
            lstSonuclar.Location = new Point(12, 390);
            lstSonuclar.MultiSelect = false;
            lstSonuclar.Name = "lstSonuclar";
            lstSonuclar.Size = new Size(746, 160);
            lstSonuclar.View = View.Details;
            lstSonuclar.SelectedIndexChanged += lstSonuclar_SelectedIndexChanged;
            colDosya.Text = "Dosya";
            colDosya.Width = 360;
            colTahmin.Text = "Tahmin";
            colTahmin.Width = 220;
            colGuven.Text = "Güven";
            colGuven.Width = 130;
            //
            // durumCubugu
            //
            durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum });
            durumCubugu.Name = "durumCubugu";
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(770, 580);
            Controls.Add(btnEgit);
            Controls.Add(btnGoruntuSec);
            Controls.Add(btnToplu);
            Controls.Add(btnCsv);
            Controls.Add(picGoruntu);
            Controls.Add(lblSonuc);
            Controls.Add(lblGuven);
            Controls.Add(lstSkorlar);
            Controls.Add(lstSonuclar);
            Controls.Add(durumCubugu);
            MinimumSize = new Size(786, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ML.NET Görüntü Sınıflandırıcı";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
            durumCubugu.ResumeLayout(false);
            durumCubugu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEgit;
        private Button btnGoruntuSec;
        private Button btnToplu;
        private Button btnCsv;
        private PictureBox picGoruntu;
        private Label lblSonuc;
        private Label lblGuven;
        private ListView lstSkorlar;
        private ColumnHeader colSinif;
        private ColumnHeader colOlasilik;
        private ListView lstSonuclar;
        private ColumnHeader colDosya;
        private ColumnHeader colTahmin;
        private ColumnHeader colGuven;
        private StatusStrip durumCubugu;
        private ToolStripStatusLabel lblDurum;
    }
}

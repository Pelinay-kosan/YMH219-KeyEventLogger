using System.Text;

namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        private readonly List<TusKaydi> _kayitlar = new List<TusKaydi>();
        private bool _kayitAktif = true;

        private Label _lblDurum = null!;
        private Label _lblOzet = null!;
        private ListBox _lstKayitlar = null!;
        private Button _btnBaslat = null!;
        private Button _btnDurdur = null!;
        private Button _btnTemizle = null!;
        private Button _btnTxtKaydet = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuKur();
            DurumGuncelle();
        }

        private void ArayuzuKur()
        {
            Text = "Key Event Logger - YMH219";
            ClientSize = new Size(760, 480);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            _lblDurum = new Label
            {
                Location = new Point(16, 14),
                Size = new Size(440, 28),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            _lblOzet = new Label
            {
                Text = "Toplam Kayıt: 0",
                Location = new Point(470, 16),
                Size = new Size(270, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            _btnBaslat = new Button
            {
                Text = "Başlat",
                Location = new Point(16, 52),
                Size = new Size(110, 34)
            };
            _btnBaslat.Click += (_, _) =>
            {
                _kayitAktif = true;
                DurumGuncelle();
            };

            _btnDurdur = new Button
            {
                Text = "Durdur",
                Location = new Point(136, 52),
                Size = new Size(110, 34)
            };
            _btnDurdur.Click += (_, _) =>
            {
                _kayitAktif = false;
                DurumGuncelle();
            };

            _btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(256, 52),
                Size = new Size(110, 34)
            };
            _btnTemizle.Click += (_, _) =>
            {
                _kayitlar.Clear();
                _lstKayitlar.Items.Clear();
                DurumGuncelle();
            };

            _btnTxtKaydet = new Button
            {
                Text = ".TXT Kaydet",
                Location = new Point(376, 52),
                Size = new Size(130, 34)
            };
            _btnTxtKaydet.Click += BtnTxtKaydet_Click;

            _lstKayitlar = new ListBox
            {
                Location = new Point(16, 100),
                Size = new Size(728, 360),
                Font = new Font("Consolas", 9.5f),
                HorizontalScrollbar = true
            };

            Controls.AddRange(new Control[]
            {
                _lblDurum, _lblOzet,
                _btnBaslat, _btnDurdur, _btnTemizle, _btnTxtKaydet,
                _lstKayitlar
            });

            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!_kayitAktif)
            {
                return;
            }

            KayitEkle("KeyDown", e.KeyCode.ToString(), e.KeyValue);
        }

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            if (!_kayitAktif)
            {
                return;
            }

            KayitEkle("KeyUp", e.KeyCode.ToString(), e.KeyValue);
        }

        private void KayitEkle(string olayTipi, string tusAdi, int tusKodu)
        {
            var kayit = new TusKaydi
            {
                Zaman = DateTime.Now,
                OlayTipi = olayTipi,
                TusAdi = tusAdi,
                TusKodu = tusKodu
            };

            _kayitlar.Add(kayit);
            string satir = kayit.SatirFormatinda();
            _lstKayitlar.Items.Add(satir);
            _lstKayitlar.TopIndex = Math.Max(0, _lstKayitlar.Items.Count - 1);
            DurumGuncelle();
        }

        private void BtnTxtKaydet_Click(object? sender, EventArgs e)
        {
            if (_kayitlar.Count == 0)
            {
                MessageBox.Show(
                    "Kaydedilecek tuş kaydı bulunmuyor.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Kayıtları .TXT Olarak Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"KeyEventLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
                DefaultExt = "txt"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var writer = new StreamWriter(dialog.FileName, false, Encoding.UTF8);
                    foreach (var kayit in _kayitlar)
                    {
                        writer.WriteLine(kayit.SatirFormatinda());
                    }

                    MessageBox.Show(
                        "Kayıtlar başarıyla .txt dosyasına aktarıldı.",
                        "Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Dosya kaydedilirken hata oluştu: {ex.Message}",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void DurumGuncelle()
        {
            if (_kayitAktif)
            {
                _lblDurum.Text = "Durum: AKTİF (Yalnızca pencere odaktayken kaydediliyor)";
                _lblDurum.ForeColor = Color.DarkGreen;
            }
            else
            {
                _lblDurum.Text = "Durum: DURDURULDU";
                _lblDurum.ForeColor = Color.Firebrick;
            }

            _btnBaslat.Enabled = !_kayitAktif;
            _btnDurdur.Enabled = _kayitAktif;
            _lblOzet.Text = $"Toplam Kayıt: {_kayitlar.Count}";
        }
    }
}

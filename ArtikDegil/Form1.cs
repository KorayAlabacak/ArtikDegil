using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ArtikDegil
{
    public partial class Form1 : Form
    {
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label lblDurum;

        private TextBox txtIsletmeAdi, txtIlce, txtGidaAdi, txtStok;
        private ComboBox cmbIsletmeTuru, cmbKategori;
        private Button btnIlanEkle;
        private ListBox lstIsletmeIlanlari;

        private ComboBox cmbFiltreKategori;
        private TextBox txtArama, txtRezerveAdet, txtOnayKodu;
        private Button btnFiltrele, btnRezerveEt, btnTeslimAl;
        private ListBox lstGonulluIlanlar;

        Gonullu aktifGonullu = new Gonullu("Koray Alabacak", "Bornova");

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            this.Load += Form1_Load;
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Artık Değil - Yerel Gıda Kurtarma Ağı";
            this.Size = new Size(820, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            tabControl1 = new TabControl
            {
                Location = new Point(12, 12),
                Size = new Size(780, 465)
            };

            tabPage1 = new TabPage("Bağışçı İşletme Paneli") { BackColor = Color.White };
            tabPage2 = new TabPage("Gönüllü / İhtiyaç Sahibi") { BackColor = Color.White };

            tabControl1.TabPages.Add(tabPage1);
            tabControl1.TabPages.Add(tabPage2);
            this.Controls.Add(tabControl1);

            lblDurum = new Label
            {
                Location = new Point(12, 485),
                Size = new Size(780, 28),
                Text = "Sistem Hazır",
                ForeColor = Color.FromArgb(40, 50, 60),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lblDurum);

            tabPage1.Controls.Add(new Label { Text = "İşletme Adı:", Location = new Point(20, 20), AutoSize = true });
            txtIsletmeAdi = new TextBox { Location = new Point(20, 42), Width = 260 };
            tabPage1.Controls.Add(txtIsletmeAdi);

            tabPage1.Controls.Add(new Label { Text = "İlçe:", Location = new Point(20, 75), AutoSize = true });
            txtIlce = new TextBox { Location = new Point(20, 97), Width = 260 };
            tabPage1.Controls.Add(txtIlce);

            tabPage1.Controls.Add(new Label { Text = "İşletme Türü:", Location = new Point(20, 130), AutoSize = true });
            cmbIsletmeTuru = new ComboBox { Location = new Point(20, 152), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbIsletmeTuru.Items.AddRange(new string[] { "Restoran", "Fırın", "Market" });
            tabPage1.Controls.Add(cmbIsletmeTuru);

            tabPage1.Controls.Add(new Label { Text = "Gıda Adı:", Location = new Point(20, 185), AutoSize = true });
            txtGidaAdi = new TextBox { Location = new Point(20, 207), Width = 260 };
            tabPage1.Controls.Add(txtGidaAdi);

            tabPage1.Controls.Add(new Label { Text = "Kategori:", Location = new Point(20, 240), AutoSize = true });
            cmbKategori = new ComboBox { Location = new Point(20, 262), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbKategori.Items.AddRange(new string[] { "Unlu Mamul", "Sıcak Yemek", "Sebze-Meyve", "Süt Ürünleri" });
            tabPage1.Controls.Add(cmbKategori);

            tabPage1.Controls.Add(new Label { Text = "Stok Adedi:", Location = new Point(20, 295), AutoSize = true });
            txtStok = new TextBox { Location = new Point(20, 317), Width = 260 };
            tabPage1.Controls.Add(txtStok);

            btnIlanEkle = new Button
            {
                Text = "İlanı Yayınla",
                Location = new Point(20, 360),
                Size = new Size(260, 38),
                BackColor = Color.FromArgb(46, 160, 67),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnIlanEkle.FlatAppearance.BorderSize = 0;
            btnIlanEkle.Click += btnIlanEkle_Click;
            tabPage1.Controls.Add(btnIlanEkle);

            tabPage1.Controls.Add(new Label { Text = "Yayınlanan İlanlar:", Location = new Point(310, 20), AutoSize = true });
            lstIsletmeIlanlari = new ListBox { Location = new Point(310, 42), Size = new Size(440, 356) };
            tabPage1.Controls.Add(lstIsletmeIlanlari);

            tabPage2.Controls.Add(new Label { Text = "Kategori:", Location = new Point(20, 15), AutoSize = true });
            cmbFiltreKategori = new ComboBox { Location = new Point(20, 37), Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiltreKategori.Items.AddRange(new string[] { "Tümü", "Unlu Mamul", "Sıcak Yemek", "Sebze-Meyve", "Süt Ürünleri" });
            tabPage2.Controls.Add(cmbFiltreKategori);

            tabPage2.Controls.Add(new Label { Text = "Gıda veya İlçe Ara:", Location = new Point(225, 15), AutoSize = true });
            txtArama = new TextBox { Location = new Point(225, 37), Width = 370 };
            tabPage2.Controls.Add(txtArama);

            btnFiltrele = new Button
            {
                Text = "Filtrele",
                Location = new Point(610, 35),
                Size = new Size(140, 29),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnFiltrele.FlatAppearance.BorderSize = 0;
            btnFiltrele.Click += btnFiltrele_Click;
            tabPage2.Controls.Add(btnFiltrele);

            tabPage2.Controls.Add(new Label { Text = "Aktif Gıda İlanları:", Location = new Point(20, 75), AutoSize = true });
            lstGonulluIlanlar = new ListBox { Location = new Point(20, 97), Size = new Size(730, 195) };
            tabPage2.Controls.Add(lstGonulluIlanlar);

            GroupBox grpRezervasyon = new GroupBox
            {
                Text = "Rezervasyon İşlemi",
                Location = new Point(20, 305),
                Size = new Size(355, 110)
            };
            grpRezervasyon.Controls.Add(new Label { Text = "Alınacak Adet:", Location = new Point(15, 28), AutoSize = true });
            txtRezerveAdet = new TextBox { Location = new Point(15, 52), Width = 95, Text = "1" };
            grpRezervasyon.Controls.Add(txtRezerveAdet);

            btnRezerveEt = new Button
            {
                Text = "Rezerve Et ve Kod Al",
                Location = new Point(125, 48),
                Size = new Size(210, 34),
                BackColor = Color.FromArgb(46, 160, 67),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRezerveEt.FlatAppearance.BorderSize = 0;
            btnRezerveEt.Click += btnRezerveEt_Click;
            grpRezervasyon.Controls.Add(btnRezerveEt);
            tabPage2.Controls.Add(grpRezervasyon);

            GroupBox grpTeslim = new GroupBox
            {
                Text = "Teslim Alma Onayı",
                Location = new Point(395, 305),
                Size = new Size(355, 110)
            };
            grpTeslim.Controls.Add(new Label { Text = "Onay Kodu:", Location = new Point(15, 28), AutoSize = true });
            txtOnayKodu = new TextBox { Location = new Point(15, 52), Width = 125 };
            grpTeslim.Controls.Add(txtOnayKodu);

            btnTeslimAl = new Button
            {
                Text = "Teslim Almayı Onayla",
                Location = new Point(155, 48),
                Size = new Size(185, 34),
                BackColor = Color.FromArgb(13, 148, 136),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTeslimAl.FlatAppearance.BorderSize = 0;
            btnTeslimAl.Click += btnTeslimAl_Click;
            grpTeslim.Controls.Add(btnTeslimAl);
            tabPage2.Controls.Add(grpTeslim);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbIsletmeTuru.SelectedIndex = 0;
            cmbKategori.SelectedIndex = 0;
            cmbFiltreKategori.SelectedIndex = 0;

            ListeleriGuncelle();
            lblDurum.Text = "Hoş geldiniz: " + aktifGonullu.BilgiOzeti();
        }

        private void ListeleriGuncelle()
        {
            lstIsletmeIlanlari.Items.Clear();
            foreach (GidaIlani ilan in VeriYoneticisi.Ilanlar)
            {
                lstIsletmeIlanlari.Items.Add(ilan);
            }

            string seciliKategori = cmbFiltreKategori.SelectedItem?.ToString() ?? "Tümü";
            List<GidaIlani> filtrelenmis = VeriYoneticisi.Filtrele(seciliKategori, txtArama.Text);

            lstGonulluIlanlar.Items.Clear();
            foreach (GidaIlani ilan in filtrelenmis)
            {
                lstGonulluIlanlar.Items.Add(ilan);
            }
        }

        private void btnIlanEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIsletmeAdi.Text) || string.IsNullOrWhiteSpace(txtGidaAdi.Text))
                {
                    MessageBox.Show("Lütfen işletme adı ve gıda adını boş bırakmayın!", "Uyarı");
                    return;
                }

                int stok = Convert.ToInt32(txtStok.Text);
                Isletme yeniIsletme = new Isletme(txtIsletmeAdi.Text, txtIlce.Text, cmbIsletmeTuru.Text);
                GidaIlani yeniIlan = new GidaIlani(VeriYoneticisi.SonId++, txtGidaAdi.Text, cmbKategori.Text, stok, yeniIsletme);

                VeriYoneticisi.Ilanlar.Add(yeniIlan);
                ListeleriGuncelle();

                foreach (Control nesne in tabPage1.Controls)
                {
                    if (nesne is TextBox)
                        nesne.Text = "";
                }

                MessageBox.Show("Gıda ilanı başarıyla yayınlandı!", "Başarılı");
            }
            catch (FormatException)
            {
                MessageBox.Show("Stok miktarı sadece sayı olmalıdır!", "Hata");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kapsülleme Hatası");
            }
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            ListeleriGuncelle();
        }

        private void btnRezerveEt_Click(object sender, EventArgs e)
        {
            if (lstGonulluIlanlar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen listeden bir gıda ilanı seçin.", "Uyarı");
                return;
            }

            try
            {
                GidaIlani seciliIlan = (GidaIlani)lstGonulluIlanlar.SelectedItem;
                int adet = Convert.ToInt32(txtRezerveAdet.Text);

                string onayKodu = seciliIlan.RezerveEt(adet);
                ListeleriGuncelle();

                txtOnayKodu.Text = onayKodu;
                lblDurum.Text = $"Rezervasyon başarılı! Onay Kodunuz: {onayKodu}";
                MessageBox.Show($"Gıda rezerve edildi!\nİşletmeye göstereceğiniz Onay Kodu: {onayKodu}", "Rezervasyon Onaylandı");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            string girilenKod = txtOnayKodu.Text.Trim();

            if (string.IsNullOrEmpty(girilenKod))
            {
                MessageBox.Show("Lütfen onay kodunu girin.", "Uyarı");
                return;
            }

            GidaIlani bulunanIlan = null;

            foreach (GidaIlani ilan in VeriYoneticisi.Ilanlar)
            {
                if (ilan.TeslimAl(girilenKod))
                {
                    bulunanIlan = ilan;
                    break;
                }
            }

            if (bulunanIlan != null)
            {
                aktifGonullu.KurtarilanPaketSayisi++;
                lblDurum.Text = "Teslim alındı! " + aktifGonullu.BilgiOzeti();
                txtOnayKodu.Text = "";
                MessageBox.Show($"{bulunanIlan.GidaAdi} başarıyla teslim alındı. İsrafı önlediğiniz için teşekkürler!", "SKA 2 & 12");
            }
            else
            {
                MessageBox.Show("Geçersiz veya kullanılmış onay kodu!", "Doğrulama Hatası");
            }
        }
    }
}
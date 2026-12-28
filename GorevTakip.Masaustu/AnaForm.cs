using GorevTakip.Core.Arayuzler;
using GorevTakip.Core.Hatalar;
using GorevTakip.Core.Modeller;
using GorevTakip.Core.Servisler;

namespace GorevTakip.Masaustu
{
    public class AnaForm : Form
    {
        private readonly VeriDeposu _depo;
        private Proje _proje;
        private readonly string? _acilisUyarisi;

        // Üst özet kart değer etiketleri
        private Label _lblBaslik = null!;
        private Label _lblVeriYolu = null!;
        private Label _lblKartCalisan = null!;
        private Label _lblKartToplamIs = null!;
        private Label _lblKartDevam = null!;
        private Label _lblKartTamam = null!;
        private Label _lblKartGeciken = null!;

        // Sekme 1: İş Kalemleri
        private ComboBox _cmbFiltreTur = null!;
        private ComboBox _cmbFiltreDurum = null!;
        private Label _lblFiltreOzet = null!;
        private DataGridView _dgvIsler = null!;
        private Label _lblSeciliIsOzet = null!;
        private ComboBox _cmbAtanacakCalisan = null!;
        private ComboBox _cmbYeniIsTuru = null!;
        private TextBox _txtYeniIsBaslik = null!;
        private TextBox _txtYeniIsAciklama = null!;
        private Label _lblOncelik = null!;
        private ComboBox _cmbOncelik = null!;
        private CheckBox _chkKritik = null!;
        private Label _lblKonu = null!;
        private TextBox _txtKonu = null!;

        // Sekme 2: Çalışanlar
        private DataGridView _dgvCalisanlar = null!;
        private DataGridView _dgvCalisanIsleri = null!;
        private TextBox _txtYeniCalisanAd = null!;
        private TextBox _txtYeniCalisanUnvan = null!;

        // Sekme 3: Gecikenler Raporu
        private Label _lblGecikenOzet = null!;
        private DataGridView _dgvGecikenler = null!;

        // Sekme 4: Arama (IAranabilir)
        private TextBox _txtArama = null!;
        private Label _lblAramaOzet = null!;
        private DataGridView _dgvAramaSonuclari = null!;

        public AnaForm()
        {
            _depo = new VeriDeposu();
            _proje = _depo.YukleVeyaVarsayilanOlustur(out _acilisUyarisi);

            ArayuzuOlustur();
            TurAlanlariniGuncelle();
            EkraniYenile();

            Shown += AnaForm_Shown;
            FormClosing += AnaForm_FormClosing;
        }

        private void ArayuzuOlustur()
        {
            Text = $"{_proje.Ad} — Görev ve Proje Takip Sistemi";
            Size = new Size(1180, 740);
            MinimumSize = new Size(960, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.FromArgb(241, 245, 249);

            TableLayoutPanel anaDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
            anaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            anaDuzen.Controls.Add(UstBaslikPaneliniOlustur(), 0, 0);
            anaDuzen.Controls.Add(OzetKartlariniOlustur(), 0, 1);

            TabControl sekmeler = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(14, 6),
                Margin = new Padding(12, 4, 12, 12)
            };

            TabPage tabIsler = new TabPage("İş Kalemleri") { BackColor = Color.White, Padding = new Padding(10) };
            tabIsler.Controls.Add(IsKalemleriSekmesiniOlustur());

            TabPage tabCalisanlar = new TabPage("Çalışanlar") { BackColor = Color.White, Padding = new Padding(10) };
            tabCalisanlar.Controls.Add(CalisanlarSekmesiniOlustur());

            TabPage tabGecikenler = new TabPage("Gecikenler Raporu") { BackColor = Color.White, Padding = new Padding(10) };
            tabGecikenler.Controls.Add(GecikenlerSekmesiniOlustur());

            TabPage tabArama = new TabPage("Arama (IAranabilir)") { BackColor = Color.White, Padding = new Padding(10) };
            tabArama.Controls.Add(AramaSekmesiniOlustur());

            sekmeler.TabPages.Add(tabIsler);
            sekmeler.TabPages.Add(tabCalisanlar);
            sekmeler.TabPages.Add(tabGecikenler);
            sekmeler.TabPages.Add(tabArama);

            anaDuzen.Controls.Add(sekmeler, 0, 2);
            Controls.Add(anaDuzen);
        }

        private Control UstBaslikPaneliniOlustur()
        {
            Panel ustPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(16, 10, 16, 10),
                Margin = new Padding(0)
            };

            TableLayoutPanel duzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            Panel solPanel = new Panel { Dock = DockStyle.Fill };
            _lblBaslik = new Label
            {
                Text = $"{_proje.Ad} — Görev ve Proje Takip Sistemi",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 2)
            };
            _lblVeriYolu = new Label
            {
                Text = $"Ortak Veri Dosyası: {_depo.DosyaYolu}",
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 8.2F),
                AutoSize = true,
                Location = new Point(1, 29)
            };
            solPanel.Controls.Add(_lblBaslik);
            solPanel.Controls.Add(_lblVeriYolu);

            Button btnYenile = new Button
            {
                Text = "JSON'dan Yenile",
                Dock = DockStyle.Right,
                Width = 148,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 4, 0, 4)
            };
            btnYenile.FlatAppearance.BorderColor = Color.FromArgb(100, 116, 139);
            btnYenile.Click += BtnYenile_Click;

            Panel sagPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 4) };
            sagPanel.Controls.Add(btnYenile);

            duzen.Controls.Add(solPanel, 0, 0);
            duzen.Controls.Add(sagPanel, 1, 0);
            ustPanel.Controls.Add(duzen);
            return ustPanel;
        }

        private Control OzetKartlariniOlustur()
        {
            TableLayoutPanel kartPaneli = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Padding = new Padding(12, 8, 12, 4)
            };

            for (int i = 0; i < 5; i++)
            {
                kartPaneli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            }

            kartPaneli.Controls.Add(KartOlustur("Çalışan", Color.FromArgb(37, 99, 235), out _lblKartCalisan), 0, 0);
            kartPaneli.Controls.Add(KartOlustur("Toplam İş", Color.FromArgb(51, 65, 85), out _lblKartToplamIs), 1, 0);
            kartPaneli.Controls.Add(KartOlustur("Devam Eden", Color.FromArgb(202, 138, 4), out _lblKartDevam), 2, 0);
            kartPaneli.Controls.Add(KartOlustur("Tamamlanan", Color.FromArgb(22, 163, 74), out _lblKartTamam), 3, 0);
            kartPaneli.Controls.Add(KartOlustur("Geciken", Color.FromArgb(220, 38, 38), out _lblKartGeciken), 4, 0);

            return kartPaneli;
        }

        private Control KartOlustur(string baslik, Color vurguRengi, out Label degerEtiketi)
        {
            Panel kart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(4),
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel serit = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = vurguRengi
            };

            Label lblBaslik = new Label
            {
                Text = baslik,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(14, 10)
            };

            degerEtiketi = new Label
            {
                Text = "0",
                ForeColor = vurguRengi,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(12, 27)
            };

            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(degerEtiketi);
            kart.Controls.Add(serit);
            return kart;
        }

        private Control IsKalemleriSekmesiniOlustur()
        {
            TableLayoutPanel duzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));

            // Sol taraf: Filtre çubuğu + İş tablosu + ToString() özet çubuğu
            TableLayoutPanel solDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(0, 0, 8, 0)
            };
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            FlowLayoutPanel filtreCubugu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(6, 6, 6, 4),
                Margin = new Padding(0, 0, 0, 4)
            };

            Label lblTurFiltre = new Label
            {
                Text = "Tür:",
                AutoSize = true,
                Margin = new Padding(2, 5, 4, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            _cmbFiltreTur = new ComboBox
            {
                Width = 112,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 1, 10, 0)
            };
            _cmbFiltreTur.Items.AddRange(new object[] { "Tümü", "Görev", "Hata Kaydı", "Araştırma" });
            _cmbFiltreTur.SelectedIndex = 0;

            Label lblDurumFiltre = new Label
            {
                Text = "Durum:",
                AutoSize = true,
                Margin = new Padding(2, 5, 4, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            _cmbFiltreDurum = new ComboBox
            {
                Width = 118,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 1, 10, 0)
            };
            _cmbFiltreDurum.Items.AddRange(new object[] { "Tümü", "Yapilacak", "DevamEdiyor", "Tamamlandi", "Gecikenler" });
            _cmbFiltreDurum.SelectedIndex = 0;

            _cmbFiltreTur.SelectedIndexChanged += (s, e) => IsTablosunuGuncelle();
            _cmbFiltreDurum.SelectedIndexChanged += (s, e) => IsTablosunuGuncelle();

            Button btnFiltreTemizle = new Button
            {
                Text = "Temizle",
                Width = 82,
                Height = 26,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 1, 12, 0)
            };
            btnFiltreTemizle.FlatAppearance.BorderSize = 0;
            btnFiltreTemizle.Click += BtnFiltreTemizle_Click;

            _lblFiltreOzet = new Label
            {
                AutoSize = true,
                Margin = new Padding(0, 5, 0, 0),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Text = "Gösterilen: 0 / 0"
            };

            filtreCubugu.Controls.Add(lblTurFiltre);
            filtreCubugu.Controls.Add(_cmbFiltreTur);
            filtreCubugu.Controls.Add(lblDurumFiltre);
            filtreCubugu.Controls.Add(_cmbFiltreDurum);
            filtreCubugu.Controls.Add(btnFiltreTemizle);
            filtreCubugu.Controls.Add(_lblFiltreOzet);

            _dgvIsler = TabloOlustur();
            _dgvIsler.Columns.Add("Id", "ID");
            _dgvIsler.Columns.Add("Tur", "Tür");
            _dgvIsler.Columns.Add("Baslik", "Başlık");
            _dgvIsler.Columns.Add("Detay", "Detay");
            _dgvIsler.Columns.Add("Durum", "Durum");
            _dgvIsler.Columns.Add("SonTarih", "Son Tarih");
            _dgvIsler.Columns.Add("Atanan", "Atanan");
            _dgvIsler.Columns.Add("Gecikme", "Gecikme");
            _dgvIsler.Columns["Id"].Width = 48;
            _dgvIsler.Columns["Tur"].Width = 86;
            _dgvIsler.Columns["Baslik"].FillWeight = 26;
            _dgvIsler.Columns["Detay"].FillWeight = 17;
            _dgvIsler.Columns["Durum"].Width = 96;
            _dgvIsler.Columns["SonTarih"].Width = 86;
            _dgvIsler.Columns["Atanan"].Width = 115;
            _dgvIsler.Columns["Gecikme"].Width = 76;
            _dgvIsler.SelectionChanged += DgvIsler_SelectionChanged;

            _lblSeciliIsOzet = new Label
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(51, 65, 85),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8, 6, 8, 6),
                Font = new Font("Segoe UI", 8.5F),
                Text = "Detayını görmek için tablodan bir iş kalemi seçin."
            };

            solDuzen.Controls.Add(filtreCubugu, 0, 0);
            solDuzen.Controls.Add(_dgvIsler, 0, 1);
            solDuzen.Controls.Add(_lblSeciliIsOzet, 0, 2);

            // Sağ taraf: Seçili İş İşlemleri + Yeni İş Kalemi Ekle
            TableLayoutPanel sagDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            sagDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 152));
            sagDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            GroupBox grpIslemler = new GroupBox
            {
                Text = "Seçili İş İşlemleri",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            TableLayoutPanel islemDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };
            islemDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            islemDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            islemDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            islemDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            _cmbAtanacakCalisan = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Button btnAta = ButonOlustur("Seçili İşi Ata", Color.FromArgb(37, 99, 235));
            btnAta.Click += BtnAta_Click;

            Button btnTamamla = ButonOlustur("Seçili İşi Tamamla", Color.FromArgb(22, 163, 74));
            btnTamamla.Click += BtnTamamla_Click;

            islemDuzen.Controls.Add(new Label { Text = "Atanacak Çalışan:", AutoSize = true, Margin = new Padding(0, 0, 0, 2) }, 0, 0);
            islemDuzen.Controls.Add(_cmbAtanacakCalisan, 0, 1);
            islemDuzen.Controls.Add(btnAta, 0, 2);
            islemDuzen.Controls.Add(btnTamamla, 0, 3);
            grpIslemler.Controls.Add(islemDuzen);

            GroupBox grpYeniIs = new GroupBox
            {
                Text = "Yeni İş Kalemi Ekle",
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                Margin = new Padding(0, 8, 0, 0)
            };

            TableLayoutPanel yeniIsDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9
            };
            for (int i = 0; i < 8; i++)
            {
                yeniIsDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            yeniIsDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _cmbYeniIsTuru = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbYeniIsTuru.Items.AddRange(new object[] { "Görev", "Hata Kaydı", "Araştırma" });
            _cmbYeniIsTuru.SelectedIndex = 0;
            _cmbYeniIsTuru.SelectedIndexChanged += (s, e) => TurAlanlariniGuncelle();

            _txtYeniIsBaslik = new TextBox { Dock = DockStyle.Fill };
            _txtYeniIsAciklama = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 54, ScrollBars = ScrollBars.Vertical };

            _lblOncelik = new Label { Text = "Öncelik (Teslim Süresi):", AutoSize = true, Margin = new Padding(0, 6, 0, 2) };
            _cmbOncelik = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbOncelik.Items.AddRange(new object[] { "1 - Düşük (14 gün)", "2 - Orta (7 gün)", "3 - Yüksek (3 gün)" });
            _cmbOncelik.SelectedIndex = 1;

            _chkKritik = new CheckBox { Text = "Kritik hata mı? (Kritikse 1 gün, değilse 3 gün)", AutoSize = true, Margin = new Padding(0, 8, 0, 4) };

            _lblKonu = new Label { Text = "Araştırma Konusu:", AutoSize = true, Margin = new Padding(0, 6, 0, 2) };
            _txtKonu = new TextBox { Dock = DockStyle.Fill };

            Panel dinamikAlanPaneli = new Panel { Dock = DockStyle.Top, Height = 56, Margin = new Padding(0, 2, 0, 4) };
            _lblOncelik.Location = new Point(0, 2);
            _cmbOncelik.SetBounds(0, 22, 290, 26);
            _cmbOncelik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _chkKritik.Location = new Point(2, 16);
            _lblKonu.Location = new Point(0, 2);
            _txtKonu.SetBounds(0, 22, 290, 26);
            _txtKonu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dinamikAlanPaneli.Controls.Add(_lblOncelik);
            dinamikAlanPaneli.Controls.Add(_cmbOncelik);
            dinamikAlanPaneli.Controls.Add(_chkKritik);
            dinamikAlanPaneli.Controls.Add(_lblKonu);
            dinamikAlanPaneli.Controls.Add(_txtKonu);

            Button btnYeniIsEkle = ButonOlustur("İş Kalemi Ekle", Color.FromArgb(15, 118, 110));
            btnYeniIsEkle.Height = 36;
            btnYeniIsEkle.Dock = DockStyle.Top;
            btnYeniIsEkle.Click += BtnYeniIsEkle_Click;

            yeniIsDuzen.Controls.Add(new Label { Text = "Tür:", AutoSize = true, Margin = new Padding(0, 0, 0, 2) }, 0, 0);
            yeniIsDuzen.Controls.Add(_cmbYeniIsTuru, 0, 1);
            yeniIsDuzen.Controls.Add(new Label { Text = "Başlık:", AutoSize = true, Margin = new Padding(0, 6, 0, 2) }, 0, 2);
            yeniIsDuzen.Controls.Add(_txtYeniIsBaslik, 0, 3);
            yeniIsDuzen.Controls.Add(new Label { Text = "Açıklama:", AutoSize = true, Margin = new Padding(0, 6, 0, 2) }, 0, 4);
            yeniIsDuzen.Controls.Add(_txtYeniIsAciklama, 0, 5);
            yeniIsDuzen.Controls.Add(dinamikAlanPaneli, 0, 6);
            yeniIsDuzen.Controls.Add(btnYeniIsEkle, 0, 7);
            grpYeniIs.Controls.Add(yeniIsDuzen);

            sagDuzen.Controls.Add(grpIslemler, 0, 0);
            sagDuzen.Controls.Add(grpYeniIs, 0, 1);

            duzen.Controls.Add(solDuzen, 0, 0);
            duzen.Controls.Add(sagDuzen, 1, 0);
            return duzen;
        }

        private Control CalisanlarSekmesiniOlustur()
        {
            TableLayoutPanel duzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));

            TableLayoutPanel solDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(0, 0, 8, 0)
            };
            solDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            solDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            _dgvCalisanlar = TabloOlustur();
            _dgvCalisanlar.Columns.Add("Id", "ID");
            _dgvCalisanlar.Columns.Add("AdSoyad", "Ad Soyad");
            _dgvCalisanlar.Columns.Add("Unvan", "Ünvan");
            _dgvCalisanlar.Columns.Add("ToplamIs", "Toplam İş");
            _dgvCalisanlar.Columns.Add("AktifIs", "Aktif İş (Limit: 5)");
            _dgvCalisanlar.Columns["Id"].Width = 55;
            _dgvCalisanlar.Columns["ToplamIs"].Width = 90;
            _dgvCalisanlar.Columns["AktifIs"].Width = 120;
            _dgvCalisanlar.SelectionChanged += DgvCalisanlar_SelectionChanged;

            _dgvCalisanIsleri = TabloOlustur();
            _dgvCalisanIsleri.Columns.Add("Id", "ID");
            _dgvCalisanIsleri.Columns.Add("Tur", "Tür");
            _dgvCalisanIsleri.Columns.Add("Baslik", "Başlık");
            _dgvCalisanIsleri.Columns.Add("Durum", "Durum");
            _dgvCalisanIsleri.Columns.Add("SonTarih", "Son Tarih");
            _dgvCalisanIsleri.Columns["Id"].Width = 55;
            _dgvCalisanIsleri.Columns["Tur"].Width = 95;
            _dgvCalisanIsleri.Columns["Durum"].Width = 105;
            _dgvCalisanIsleri.Columns["SonTarih"].Width = 95;

            solDuzen.Controls.Add(new Label { Text = "Tüm Çalışanlar:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 0, 0, 4) }, 0, 0);
            solDuzen.Controls.Add(_dgvCalisanlar, 0, 1);
            solDuzen.Controls.Add(new Label { Text = "Seçili Çalışana Atanmış İşler:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 8, 0, 4) }, 0, 2);
            solDuzen.Controls.Add(_dgvCalisanIsleri, 0, 3);

            GroupBox grpYeniCalisan = new GroupBox
            {
                Text = "Yeni Çalışan Ekle",
                Dock = DockStyle.Top,
                Height = 200,
                Padding = new Padding(12)
            };

            TableLayoutPanel formDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5
            };
            formDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            formDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            formDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

            _txtYeniCalisanAd = new TextBox { Dock = DockStyle.Fill };
            _txtYeniCalisanUnvan = new TextBox { Dock = DockStyle.Fill };

            Button btnCalisanEkle = ButonOlustur("Çalışan Ekle", Color.FromArgb(37, 99, 235));
            btnCalisanEkle.Click += BtnCalisanEkle_Click;

            formDuzen.Controls.Add(new Label { Text = "Ad Soyad:", AutoSize = true, Margin = new Padding(0, 0, 0, 2) }, 0, 0);
            formDuzen.Controls.Add(_txtYeniCalisanAd, 0, 1);
            formDuzen.Controls.Add(new Label { Text = "Ünvan:", AutoSize = true, Margin = new Padding(0, 4, 0, 2) }, 0, 2);
            formDuzen.Controls.Add(_txtYeniCalisanUnvan, 0, 3);
            formDuzen.Controls.Add(btnCalisanEkle, 0, 4);
            grpYeniCalisan.Controls.Add(formDuzen);

            Panel sagPanel = new Panel { Dock = DockStyle.Fill };
            sagPanel.Controls.Add(grpYeniCalisan);

            duzen.Controls.Add(solDuzen, 0, 0);
            duzen.Controls.Add(sagPanel, 1, 0);
            return duzen;
        }

        private Control GecikenlerSekmesiniOlustur()
        {
            TableLayoutPanel duzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _lblGecikenOzet = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(185, 28, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _dgvGecikenler = TabloOlustur();
            _dgvGecikenler.Columns.Add("Id", "ID");
            _dgvGecikenler.Columns.Add("Tur", "Tür");
            _dgvGecikenler.Columns.Add("Baslik", "Başlık");
            _dgvGecikenler.Columns.Add("SonTarih", "Son Tarih");
            _dgvGecikenler.Columns.Add("GecikenGun", "Geciken Gün");
            _dgvGecikenler.Columns.Add("Atanan", "Atanan Çalışan");
            _dgvGecikenler.Columns.Add("Durum", "Durum");
            _dgvGecikenler.Columns["Id"].Width = 55;
            _dgvGecikenler.Columns["Tur"].Width = 100;
            _dgvGecikenler.Columns["SonTarih"].Width = 100;
            _dgvGecikenler.Columns["GecikenGun"].Width = 100;
            _dgvGecikenler.Columns["Atanan"].Width = 150;
            _dgvGecikenler.Columns["Durum"].Width = 110;

            duzen.Controls.Add(_lblGecikenOzet, 0, 0);
            duzen.Controls.Add(_dgvGecikenler, 0, 1);
            return duzen;
        }

        private Control AramaSekmesiniOlustur()
        {
            TableLayoutPanel duzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            TableLayoutPanel aramaCubugu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            aramaCubugu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            aramaCubugu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));

            _txtArama = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 8, 6),
                PlaceholderText = "Ad, ünvan, başlık, açıklama veya araştırma konusu..."
            };
            _txtArama.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    AramaYap();
                }
            };

            Button btnAra = ButonOlustur("Ara", Color.FromArgb(37, 99, 235));
            btnAra.Margin = new Padding(0, 4, 0, 4);
            btnAra.Click += (s, e) => AramaYap();

            aramaCubugu.Controls.Add(_txtArama, 0, 0);
            aramaCubugu.Controls.Add(btnAra, 1, 0);

            _lblAramaOzet = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(71, 85, 105),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "Arama yapmak için metin girip Ara butonuna basın."
            };

            _dgvAramaSonuclari = TabloOlustur();
            _dgvAramaSonuclari.Columns.Add("KayitTuru", "Kayıt Türü");
            _dgvAramaSonuclari.Columns.Add("Bilgi", "Sonuç (ToString)");
            _dgvAramaSonuclari.Columns["KayitTuru"].Width = 115;

            duzen.Controls.Add(aramaCubugu, 0, 0);
            duzen.Controls.Add(_lblAramaOzet, 0, 1);
            duzen.Controls.Add(_dgvAramaSonuclari, 0, 2);
            return duzen;
        }

        private DataGridView TabloOlustur()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(226, 232, 240),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Padding = new Padding(4)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Padding = new Padding(3),
                    SelectionBackColor = Color.FromArgb(219, 234, 254),
                    SelectionForeColor = Color.FromArgb(15, 23, 42)
                }
            };
        }

        private Button ButonOlustur(string metin, Color arkaPlan)
        {
            Button buton = new Button
            {
                Text = metin,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = arkaPlan,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 3, 0, 3)
            };
            buton.FlatAppearance.BorderSize = 0;
            return buton;
        }

        private void TurAlanlariniGuncelle()
        {
            string seciliTur = _cmbYeniIsTuru.SelectedItem?.ToString() ?? "Görev";

            bool gorevMu = seciliTur == "Görev";
            bool hataMi = seciliTur == "Hata Kaydı";
            bool arastirmaMi = seciliTur == "Araştırma";

            _lblOncelik.Visible = gorevMu;
            _cmbOncelik.Visible = gorevMu;
            _chkKritik.Visible = hataMi;
            _lblKonu.Visible = arastirmaMi;
            _txtKonu.Visible = arastirmaMi;
        }

        private void EkraniYenile()
        {
            // Üst başlık ve özet kartları
            _lblBaslik.Text = $"{_proje.Ad} — Görev ve Proje Takip Sistemi";
            _lblVeriYolu.Text = $"Ortak Veri Dosyası: {_depo.DosyaYolu}";

            int devamEden = 0;
            int tamamlanan = 0;
            foreach (IsKalemi isKalemi in _proje.IsKalemleri)
            {
                if (isKalemi.Durum == IsDurumu.DevamEdiyor)
                {
                    devamEden++;
                }
                else if (isKalemi.Durum == IsDurumu.Tamamlandi)
                {
                    tamamlanan++;
                }
            }

            List<IsKalemi> gecikenler = _proje.GecikenleriGetir();

            _lblKartCalisan.Text = _proje.Calisanlar.Count.ToString();
            _lblKartToplamIs.Text = _proje.IsKalemleri.Count.ToString();
            _lblKartDevam.Text = devamEden.ToString();
            _lblKartTamam.Text = tamamlanan.ToString();
            _lblKartGeciken.Text = gecikenler.Count.ToString();

            // İş kalemleri tablosu
            IsTablosunuGuncelle();

            // Atanacak çalışan ComboBox
            int? oncekiCalisanId = (_cmbAtanacakCalisan.SelectedItem as CalisanSecimOgesi)?.Id;
            _cmbAtanacakCalisan.Items.Clear();
            int secilecekIndeks = -1;
            for (int i = 0; i < _proje.Calisanlar.Count; i++)
            {
                Calisan c = _proje.Calisanlar[i];
                _cmbAtanacakCalisan.Items.Add(new CalisanSecimOgesi(c));
                if (oncekiCalisanId.HasValue && c.Id == oncekiCalisanId.Value)
                {
                    secilecekIndeks = i;
                }
            }
            if (_cmbAtanacakCalisan.Items.Count > 0)
            {
                _cmbAtanacakCalisan.SelectedIndex = secilecekIndeks >= 0 ? secilecekIndeks : 0;
            }

            // Çalışanlar tablosu
            _dgvCalisanlar.Rows.Clear();
            foreach (Calisan calisan in _proje.Calisanlar)
            {
                int satirNo = _dgvCalisanlar.Rows.Add(
                    calisan.Id,
                    calisan.AdSoyad,
                    calisan.Unvan,
                    calisan.AtananIsler.Count,
                    $"{calisan.TamamlanmamisIsSayisi()}/{Proje.MaksimumAktifIsSayisi}");
                _dgvCalisanlar.Rows[satirNo].Tag = calisan;
            }

            SeciliCalisanIsleriniGuncelle();

            // Gecikenler raporu tablosu
            _dgvGecikenler.Rows.Clear();
            _lblGecikenOzet.Text = gecikenler.Count == 0
                ? "Geciken iş kalemi bulunmamaktadır."
                : $"Toplam {gecikenler.Count} adet geciken iş kalemi bulunmaktadır.";

            foreach (IsKalemi isKalemi in gecikenler)
            {
                string atanan = isKalemi.AtananCalisan != null ? isKalemi.AtananCalisan.AdSoyad : "Atanmadı";
                int satirNo = _dgvGecikenler.Rows.Add(
                    isKalemi.Id,
                    isKalemi.TurAdi,
                    isKalemi.Baslik,
                    isKalemi.SonTarih.ToString("dd.MM.yyyy"),
                    $"{isKalemi.GecikenGunSayisi()} gün",
                    atanan,
                    isKalemi.Durum.ToString());
                _dgvGecikenler.Rows[satirNo].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
            }
        }

        private void IsTablosunuGuncelle()
        {
            string seciliTur = _cmbFiltreTur.SelectedItem?.ToString() ?? "Tümü";
            string seciliDurum = _cmbFiltreDurum.SelectedItem?.ToString() ?? "Tümü";
            int gosterilen = 0;

            _dgvIsler.Rows.Clear();

            foreach (IsKalemi isKalemi in _proje.IsKalemleri)
            {
                if (seciliTur != "Tümü" && isKalemi.TurAdi != seciliTur)
                {
                    continue;
                }

                if (seciliDurum == "Gecikenler")
                {
                    if (!isKalemi.GeciktiMi())
                    {
                        continue;
                    }
                }
                else if (seciliDurum != "Tümü" && isKalemi.Durum.ToString() != seciliDurum)
                {
                    continue;
                }

                string detay = string.Empty;
                if (isKalemi is Gorev g)
                {
                    detay = $"Öncelik: {g.OncelikMetni}";
                }
                else if (isKalemi is HataKaydi h)
                {
                    detay = h.KritikMi ? "Kritik: Evet" : "Kritik: Hayır";
                }
                else if (isKalemi is Arastirma a)
                {
                    detay = $"Konu: {a.Konu}";
                }

                string atanan = isKalemi.AtananCalisan != null ? isKalemi.AtananCalisan.AdSoyad : "Atanmadı";
                string gecikme = isKalemi.GeciktiMi() ? $"{isKalemi.GecikenGunSayisi()} gün" : "-";

                int satirNo = _dgvIsler.Rows.Add(
                    isKalemi.Id,
                    isKalemi.TurAdi,
                    isKalemi.Baslik,
                    detay,
                    isKalemi.Durum.ToString(),
                    isKalemi.SonTarih.ToString("dd.MM.yyyy"),
                    atanan,
                    gecikme);

                DataGridViewRow satir = _dgvIsler.Rows[satirNo];
                satir.Tag = isKalemi;

                if (isKalemi.GeciktiMi())
                {
                    satir.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                }
                else if (isKalemi.Durum == IsDurumu.Tamamlandi)
                {
                    satir.DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231);
                }

                gosterilen++;
            }

            _lblFiltreOzet.Text = $"Gösterilen: {gosterilen} / {_proje.IsKalemleri.Count}";
            SeciliIsOzetiniGuncelle();
        }

        private void BtnFiltreTemizle_Click(object? sender, EventArgs e)
        {
            _cmbFiltreTur.SelectedIndex = 0;
            _cmbFiltreDurum.SelectedIndex = 0;
        }

        private void SeciliIsOzetiniGuncelle()
        {
            if (_dgvIsler.SelectedRows.Count == 0)
            {
                _lblSeciliIsOzet.Text = "Detayını görmek için tablodan bir iş kalemi seçin.";
                return;
            }

            if (_dgvIsler.SelectedRows[0].Tag is IsKalemi seciliIs)
            {
                _lblSeciliIsOzet.Text = seciliIs.ToString();
            }
        }

        private void SeciliCalisanIsleriniGuncelle()
        {
            _dgvCalisanIsleri.Rows.Clear();

            if (_dgvCalisanlar.SelectedRows.Count == 0)
            {
                return;
            }

            if (_dgvCalisanlar.SelectedRows[0].Tag is Calisan calisan)
            {
                foreach (IsKalemi isKalemi in calisan.AtananIsler)
                {
                    _dgvCalisanIsleri.Rows.Add(
                        isKalemi.Id,
                        isKalemi.TurAdi,
                        isKalemi.Baslik,
                        isKalemi.Durum.ToString(),
                        isKalemi.SonTarih.ToString("dd.MM.yyyy"));
                }
            }
        }

        private void KaydetVeYenile(string basariMesaji)
        {
            _depo.Kaydet(_proje);
            EkraniYenile();
            MessageBox.Show(basariMesaji, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HataGoster(Exception ex)
        {
            if (ex is GecersizIslemException)
            {
                MessageBox.Show(ex.Message, "İş Kuralı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show($"Beklenmeyen bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AnaForm_Shown(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_acilisUyarisi))
            {
                MessageBox.Show(_acilisUyarisi, "Veri Yükleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                _depo.Kaydet(_proje);
            }
            catch
            {
                // Kapanışta kaydetme hatası pencerenin kapanmasını engellemesin.
            }
        }

        private void DgvIsler_SelectionChanged(object? sender, EventArgs e)
        {
            SeciliIsOzetiniGuncelle();
        }

        private void DgvCalisanlar_SelectionChanged(object? sender, EventArgs e)
        {
            SeciliCalisanIsleriniGuncelle();
        }

        private void BtnYenile_Click(object? sender, EventArgs e)
        {
            try
            {
                _proje = _depo.YukleVeyaVarsayilanOlustur(out string? uyari);
                EkraniYenile();

                if (!string.IsNullOrWhiteSpace(uyari))
                {
                    MessageBox.Show(uyari, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void BtnAta_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_dgvIsler.SelectedRows.Count == 0 || _dgvIsler.SelectedRows[0].Tag is not IsKalemi seciliIs)
                {
                    MessageBox.Show("Lütfen önce tablodan bir iş kalemi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (_cmbAtanacakCalisan.SelectedItem is not CalisanSecimOgesi seciliCalisan)
                {
                    MessageBox.Show("Lütfen atanacak bir çalışan seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _proje.Ata(seciliIs.Id, seciliCalisan.Id);
                KaydetVeYenile($"#{seciliIs.Id} numaralı iş {seciliCalisan.AdSoyad} adlı çalışana atandı.");
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void BtnTamamla_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_dgvIsler.SelectedRows.Count == 0 || _dgvIsler.SelectedRows[0].Tag is not IsKalemi seciliIs)
                {
                    MessageBox.Show("Lütfen önce tablodan bir iş kalemi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _proje.Tamamla(seciliIs.Id);
                KaydetVeYenile($"#{seciliIs.Id} numaralı iş tamamlandı olarak işaretlendi.");
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void BtnYeniIsEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                string tur = _cmbYeniIsTuru.SelectedItem?.ToString() ?? "Görev";
                string baslik = _txtYeniIsBaslik.Text;
                string aciklama = _txtYeniIsAciklama.Text;

                IsKalemi yeniIs;
                if (tur == "Görev")
                {
                    int oncelik = _cmbOncelik.SelectedIndex + 1;
                    yeniIs = new Gorev(baslik, aciklama, oncelik);
                }
                else if (tur == "Hata Kaydı")
                {
                    yeniIs = new HataKaydi(baslik, aciklama, _chkKritik.Checked);
                }
                else
                {
                    yeniIs = new Arastirma(baslik, aciklama, _txtKonu.Text);
                }

                _proje.IsKalemiEkle(yeniIs);
                _txtYeniIsBaslik.Clear();
                _txtYeniIsAciklama.Clear();
                _txtKonu.Clear();
                _chkKritik.Checked = false;

                KaydetVeYenile($"Yeni kayıt eklendi:\n{yeniIs}");
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void BtnCalisanEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                Calisan yeniCalisan = new Calisan(_txtYeniCalisanAd.Text, _txtYeniCalisanUnvan.Text);
                _proje.CalisanEkle(yeniCalisan);

                _txtYeniCalisanAd.Clear();
                _txtYeniCalisanUnvan.Clear();

                KaydetVeYenile($"Yeni çalışan eklendi:\n{yeniCalisan}");
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void AramaYap()
        {
            try
            {
                List<IAranabilir> sonuclar = _proje.Ara(_txtArama.Text);
                _dgvAramaSonuclari.Rows.Clear();

                foreach (IAranabilir kayit in sonuclar)
                {
                    string tur = kayit is Calisan ? "Çalışan" : "İş Kalemi";
                    _dgvAramaSonuclari.Rows.Add(tur, kayit.ToString());
                }

                _lblAramaOzet.Text = sonuclar.Count == 0
                    ? "Eşleşen kayıt bulunamadı."
                    : $"Bulunan kayıt sayısı: {sonuclar.Count}";
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private class CalisanSecimOgesi
        {
            public int Id { get; }
            public string AdSoyad { get; }
            private readonly string _gorunum;

            public CalisanSecimOgesi(Calisan calisan)
            {
                Id = calisan.Id;
                AdSoyad = calisan.AdSoyad;
                _gorunum = $"#{calisan.Id} - {calisan.AdSoyad} (Aktif: {calisan.TamamlanmamisIsSayisi()}/{Proje.MaksimumAktifIsSayisi})";
            }

            public override string ToString()
            {
                return _gorunum;
            }
        }
    }
}

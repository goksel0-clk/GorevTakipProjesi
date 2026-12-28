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
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = $"{_proje.Ad} — Görev ve Proje Takip Sistemi";
            Size = new Size(1380, 840);
            MinimumSize = new Size(1020, 680);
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
            anaDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            anaDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(16, 10, 16, 10),
                Margin = new Padding(0)
            };

            TableLayoutPanel duzen = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            TableLayoutPanel solDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 0, 16, 0)
            };
            solDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            solDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _lblBaslik = new Label
            {
                Text = $"{_proje.Ad} — Görev ve Proje Takip Sistemi",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 2)
            };
            _lblVeriYolu = new Label
            {
                Text = $"Ortak Veri Dosyası: {_depo.DosyaYolu}",
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 8.2F),
                AutoSize = true,
                Margin = new Padding(0)
            };
            solDuzen.Controls.Add(_lblBaslik, 0, 0);
            solDuzen.Controls.Add(_lblVeriYolu, 0, 1);

            Button btnYenile = new Button
            {
                Text = "JSON'dan Yenile",
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(145, 36),
                Padding = new Padding(14, 7, 14, 7),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(0)
            };
            btnYenile.FlatAppearance.BorderColor = Color.FromArgb(100, 116, 139);
            btnYenile.Click += BtnYenile_Click;

            duzen.Controls.Add(solDuzen, 0, 0);
            duzen.Controls.Add(btnYenile, 1, 0);
            ustPanel.Controls.Add(duzen);
            return ustPanel;
        }

        private Control OzetKartlariniOlustur()
        {
            TableLayoutPanel kartPaneli = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 5,
                RowCount = 1,
                Padding = new Padding(12, 8, 12, 4),
                Margin = new Padding(0)
            };

            for (int i = 0; i < 5; i++)
            {
                kartPaneli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            }
            kartPaneli.RowStyles.Add(new RowStyle(SizeType.AutoSize));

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
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.White,
                Margin = new Padding(4),
                BorderStyle = BorderStyle.FixedSingle
            };

            TableLayoutPanel icDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            icDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 6));
            icDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            icDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            icDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Panel serit = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = vurguRengi,
                Margin = new Padding(0)
            };

            Label lblBaslik = new Label
            {
                Text = baslik,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(10, 7, 10, 0)
            };

            degerEtiketi = new Label
            {
                Text = "0",
                ForeColor = vurguRengi,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(10, 0, 10, 7)
            };

            icDuzen.Controls.Add(serit, 0, 0);
            icDuzen.SetRowSpan(serit, 2);
            icDuzen.Controls.Add(lblBaslik, 1, 0);
            icDuzen.Controls.Add(degerEtiketi, 1, 1);

            kart.Controls.Add(icDuzen);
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
            solDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            solDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            FlowLayoutPanel filtreCubugu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(6, 6, 6, 6),
                Margin = new Padding(0, 0, 0, 6)
            };

            Label lblTurFiltre = new Label
            {
                Text = "Tür:",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(2, 6, 4, 4),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            _cmbFiltreTur = new ComboBox
            {
                Width = 116,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 2, 12, 2)
            };
            _cmbFiltreTur.Items.AddRange(new object[] { "Tümü", "Görev", "Hata Kaydı", "Araştırma" });
            _cmbFiltreTur.SelectedIndex = 0;

            Label lblDurumFiltre = new Label
            {
                Text = "Durum:",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(2, 6, 4, 4),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            _cmbFiltreDurum = new ComboBox
            {
                Width = 122,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 2, 12, 2)
            };
            _cmbFiltreDurum.Items.AddRange(new object[] { "Tümü", "Yapilacak", "DevamEdiyor", "Tamamlandi", "Gecikenler" });
            _cmbFiltreDurum.SelectedIndex = 0;

            _cmbFiltreTur.SelectedIndexChanged += (s, e) => IsTablosunuGuncelle();
            _cmbFiltreDurum.SelectedIndexChanged += (s, e) => IsTablosunuGuncelle();

            Button btnFiltreTemizle = new Button
            {
                Text = "Temizle",
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(10, 4, 10, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 2, 12, 2)
            };
            btnFiltreTemizle.FlatAppearance.BorderSize = 0;
            btnFiltreTemizle.Click += BtnFiltreTemizle_Click;

            _lblFiltreOzet = new Label
            {
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 6, 4, 4),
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

            _dgvIsler.Columns["Id"].FillWeight = 5;
            _dgvIsler.Columns["Id"].MinimumWidth = 36;
            _dgvIsler.Columns["Tur"].FillWeight = 11;
            _dgvIsler.Columns["Tur"].MinimumWidth = 74;
            _dgvIsler.Columns["Baslik"].FillWeight = 29;
            _dgvIsler.Columns["Baslik"].MinimumWidth = 120;
            _dgvIsler.Columns["Detay"].FillWeight = 16;
            _dgvIsler.Columns["Detay"].MinimumWidth = 90;
            _dgvIsler.Columns["Durum"].FillWeight = 11;
            _dgvIsler.Columns["Durum"].MinimumWidth = 82;
            _dgvIsler.Columns["SonTarih"].FillWeight = 10;
            _dgvIsler.Columns["SonTarih"].MinimumWidth = 74;
            _dgvIsler.Columns["Atanan"].FillWeight = 11;
            _dgvIsler.Columns["Atanan"].MinimumWidth = 88;
            _dgvIsler.Columns["Gecikme"].FillWeight = 7;
            _dgvIsler.Columns["Gecikme"].MinimumWidth = 54;
            _dgvIsler.SelectionChanged += DgvIsler_SelectionChanged;

            _lblSeciliIsOzet = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoEllipsis = true,
                MinimumSize = new Size(0, 44),
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(51, 65, 85),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8, 8, 8, 8),
                Margin = new Padding(0, 6, 0, 0),
                Font = new Font("Segoe UI", 8.5F),
                Text = "Detayını görmek için tablodan bir iş kalemi seçin."
            };
            solDuzen.SizeChanged += (s, e) =>
            {
                int genislik = solDuzen.ClientSize.Width - solDuzen.Padding.Horizontal - 4;
                if (genislik > 100)
                {
                    _lblSeciliIsOzet.MaximumSize = new Size(genislik, 0);
                }
            };

            solDuzen.Controls.Add(filtreCubugu, 0, 0);
            solDuzen.Controls.Add(_dgvIsler, 0, 1);
            solDuzen.Controls.Add(_lblSeciliIsOzet, 0, 2);

            // Sağ taraf: Kaydırılabilir panel içinde Seçili İş İşlemleri + Yeni İş Kalemi Ekle
            Panel sagKaydirmaPaneli = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(4, 0, 6, 0)
            };

            TableLayoutPanel sagDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0)
            };
            sagDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            sagDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            GroupBox grpIslemler = new GroupBox
            {
                Text = "Seçili İş İşlemleri",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(10),
                Margin = new Padding(0, 0, 0, 10)
            };

            TableLayoutPanel islemDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0)
            };
            islemDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            islemDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            islemDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            islemDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _cmbAtanacakCalisan = new ComboBox
            {
                Dock = DockStyle.Top,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 2, 0, 8)
            };

            Button btnAta = ButonOlustur("Seçili İşi Ata", Color.FromArgb(37, 99, 235));
            btnAta.Dock = DockStyle.Top;
            btnAta.MinimumSize = new Size(0, 36);
            btnAta.Margin = new Padding(0, 2, 0, 6);
            btnAta.Click += BtnAta_Click;

            Button btnTamamla = ButonOlustur("Seçili İşi Tamamla", Color.FromArgb(22, 163, 74));
            btnTamamla.Dock = DockStyle.Top;
            btnTamamla.MinimumSize = new Size(0, 36);
            btnTamamla.Margin = new Padding(0, 0, 0, 2);
            btnTamamla.Click += BtnTamamla_Click;

            islemDuzen.Controls.Add(new Label { Text = "Atanacak Çalışan:", AutoSize = true, Margin = new Padding(0, 0, 0, 2) }, 0, 0);
            islemDuzen.Controls.Add(_cmbAtanacakCalisan, 0, 1);
            islemDuzen.Controls.Add(btnAta, 0, 2);
            islemDuzen.Controls.Add(btnTamamla, 0, 3);
            grpIslemler.Controls.Add(islemDuzen);

            GroupBox grpYeniIs = new GroupBox
            {
                Text = "Yeni İş Kalemi Ekle",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(10),
                Margin = new Padding(0)
            };

            TableLayoutPanel yeniIsDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 8,
                Margin = new Padding(0)
            };
            for (int i = 0; i < 8; i++)
            {
                yeniIsDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            _cmbYeniIsTuru = new ComboBox
            {
                Dock = DockStyle.Top,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 2, 0, 6)
            };
            _cmbYeniIsTuru.Items.AddRange(new object[] { "Görev", "Hata Kaydı", "Araştırma" });
            _cmbYeniIsTuru.SelectedIndex = 0;
            _cmbYeniIsTuru.SelectedIndexChanged += (s, e) => TurAlanlariniGuncelle();

            _txtYeniIsBaslik = new TextBox { Dock = DockStyle.Top, Margin = new Padding(0, 2, 0, 6) };
            _txtYeniIsAciklama = new TextBox
            {
                Dock = DockStyle.Top,
                Multiline = true,
                Height = 64,
                ScrollBars = ScrollBars.Vertical,
                Margin = new Padding(0, 2, 0, 6)
            };

            _lblOncelik = new Label { Text = "Öncelik (Teslim Süresi):", AutoSize = true, Margin = new Padding(0, 4, 0, 2) };
            _cmbOncelik = new ComboBox
            {
                Dock = DockStyle.Top,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 0, 0, 8)
            };
            _cmbOncelik.Items.AddRange(new object[] { "1 - Düşük (14 gün)", "2 - Orta (7 gün)", "3 - Yüksek (3 gün)" });
            _cmbOncelik.SelectedIndex = 1;

            _chkKritik = new CheckBox
            {
                Text = "Kritik hata mı? (Kritikse 1 gün, değilse 3 gün)",
                AutoSize = true,
                Margin = new Padding(0, 4, 0, 8)
            };

            _lblKonu = new Label { Text = "Araştırma Konusu:", AutoSize = true, Margin = new Padding(0, 4, 0, 2) };
            _txtKonu = new TextBox { Dock = DockStyle.Top, Margin = new Padding(0, 0, 0, 8) };

            TableLayoutPanel dinamikAlanPaneli = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 5,
                Margin = new Padding(0)
            };
            for (int i = 0; i < 5; i++)
            {
                dinamikAlanPaneli.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            dinamikAlanPaneli.Controls.Add(_lblOncelik, 0, 0);
            dinamikAlanPaneli.Controls.Add(_cmbOncelik, 0, 1);
            dinamikAlanPaneli.Controls.Add(_chkKritik, 0, 2);
            dinamikAlanPaneli.Controls.Add(_lblKonu, 0, 3);
            dinamikAlanPaneli.Controls.Add(_txtKonu, 0, 4);

            Button btnYeniIsEkle = ButonOlustur("İş Kalemi Ekle", Color.FromArgb(15, 118, 110));
            btnYeniIsEkle.Dock = DockStyle.Top;
            btnYeniIsEkle.MinimumSize = new Size(0, 38);
            btnYeniIsEkle.Margin = new Padding(0, 4, 0, 2);
            btnYeniIsEkle.Click += BtnYeniIsEkle_Click;

            yeniIsDuzen.Controls.Add(new Label { Text = "Tür:", AutoSize = true, Margin = new Padding(0, 0, 0, 2) }, 0, 0);
            yeniIsDuzen.Controls.Add(_cmbYeniIsTuru, 0, 1);
            yeniIsDuzen.Controls.Add(new Label { Text = "Başlık:", AutoSize = true, Margin = new Padding(0, 2, 0, 2) }, 0, 2);
            yeniIsDuzen.Controls.Add(_txtYeniIsBaslik, 0, 3);
            yeniIsDuzen.Controls.Add(new Label { Text = "Açıklama:", AutoSize = true, Margin = new Padding(0, 2, 0, 2) }, 0, 4);
            yeniIsDuzen.Controls.Add(_txtYeniIsAciklama, 0, 5);
            yeniIsDuzen.Controls.Add(dinamikAlanPaneli, 0, 6);
            yeniIsDuzen.Controls.Add(btnYeniIsEkle, 0, 7);
            grpYeniIs.Controls.Add(yeniIsDuzen);

            sagDuzen.Controls.Add(grpIslemler, 0, 0);
            sagDuzen.Controls.Add(grpYeniIs, 0, 1);
            sagKaydirmaPaneli.Controls.Add(sagDuzen);

            duzen.Controls.Add(solDuzen, 0, 0);
            duzen.Controls.Add(sagKaydirmaPaneli, 1, 0);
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
            _dgvCalisanlar.Columns["Id"].FillWeight = 8;
            _dgvCalisanlar.Columns["Id"].MinimumWidth = 46;
            _dgvCalisanlar.Columns["AdSoyad"].FillWeight = 32;
            _dgvCalisanlar.Columns["AdSoyad"].MinimumWidth = 140;
            _dgvCalisanlar.Columns["Unvan"].FillWeight = 30;
            _dgvCalisanlar.Columns["Unvan"].MinimumWidth = 135;
            _dgvCalisanlar.Columns["ToplamIs"].FillWeight = 13;
            _dgvCalisanlar.Columns["ToplamIs"].MinimumWidth = 80;
            _dgvCalisanlar.Columns["AktifIs"].FillWeight = 17;
            _dgvCalisanlar.Columns["AktifIs"].MinimumWidth = 115;
            _dgvCalisanlar.SelectionChanged += DgvCalisanlar_SelectionChanged;

            _dgvCalisanIsleri = TabloOlustur();
            _dgvCalisanIsleri.Columns.Add("Id", "ID");
            _dgvCalisanIsleri.Columns.Add("Tur", "Tür");
            _dgvCalisanIsleri.Columns.Add("Baslik", "Başlık");
            _dgvCalisanIsleri.Columns.Add("Durum", "Durum");
            _dgvCalisanIsleri.Columns.Add("SonTarih", "Son Tarih");
            _dgvCalisanIsleri.Columns["Id"].FillWeight = 8;
            _dgvCalisanIsleri.Columns["Id"].MinimumWidth = 46;
            _dgvCalisanIsleri.Columns["Tur"].FillWeight = 16;
            _dgvCalisanIsleri.Columns["Tur"].MinimumWidth = 95;
            _dgvCalisanIsleri.Columns["Baslik"].FillWeight = 44;
            _dgvCalisanIsleri.Columns["Baslik"].MinimumWidth = 180;
            _dgvCalisanIsleri.Columns["Durum"].FillWeight = 17;
            _dgvCalisanIsleri.Columns["Durum"].MinimumWidth = 100;
            _dgvCalisanIsleri.Columns["SonTarih"].FillWeight = 15;
            _dgvCalisanIsleri.Columns["SonTarih"].MinimumWidth = 90;

            solDuzen.Controls.Add(new Label { Text = "Tüm Çalışanlar:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 0, 0, 4) }, 0, 0);
            solDuzen.Controls.Add(_dgvCalisanlar, 0, 1);
            solDuzen.Controls.Add(new Label { Text = "Seçili Çalışana Atanmış İşler:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 8, 0, 4) }, 0, 2);
            solDuzen.Controls.Add(_dgvCalisanIsleri, 0, 3);

            GroupBox grpYeniCalisan = new GroupBox
            {
                Text = "Yeni Çalışan Ekle",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(12)
            };

            TableLayoutPanel formDuzen = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 5,
                Margin = new Padding(0)
            };
            for (int i = 0; i < 5; i++)
            {
                formDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            _txtYeniCalisanAd = new TextBox { Dock = DockStyle.Top, Margin = new Padding(0, 2, 0, 8) };
            _txtYeniCalisanUnvan = new TextBox { Dock = DockStyle.Top, Margin = new Padding(0, 2, 0, 10) };

            Button btnCalisanEkle = ButonOlustur("Çalışan Ekle", Color.FromArgb(37, 99, 235));
            btnCalisanEkle.Dock = DockStyle.Top;
            btnCalisanEkle.MinimumSize = new Size(0, 36);
            btnCalisanEkle.Click += BtnCalisanEkle_Click;

            formDuzen.Controls.Add(new Label { Text = "Ad Soyad:", AutoSize = true, Margin = new Padding(0, 0, 0, 2) }, 0, 0);
            formDuzen.Controls.Add(_txtYeniCalisanAd, 0, 1);
            formDuzen.Controls.Add(new Label { Text = "Ünvan:", AutoSize = true, Margin = new Padding(0, 2, 0, 2) }, 0, 2);
            formDuzen.Controls.Add(_txtYeniCalisanUnvan, 0, 3);
            formDuzen.Controls.Add(btnCalisanEkle, 0, 4);
            grpYeniCalisan.Controls.Add(formDuzen);

            Panel sagPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(4, 0, 6, 0) };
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
            duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _lblGecikenOzet = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(185, 28, 28),
                Margin = new Padding(0, 0, 0, 8)
            };

            _dgvGecikenler = TabloOlustur();
            _dgvGecikenler.Columns.Add("Id", "ID");
            _dgvGecikenler.Columns.Add("Tur", "Tür");
            _dgvGecikenler.Columns.Add("Baslik", "Başlık");
            _dgvGecikenler.Columns.Add("SonTarih", "Son Tarih");
            _dgvGecikenler.Columns.Add("GecikenGun", "Geciken Gün");
            _dgvGecikenler.Columns.Add("Atanan", "Atanan Çalışan");
            _dgvGecikenler.Columns.Add("Durum", "Durum");
            _dgvGecikenler.Columns["Id"].FillWeight = 6;
            _dgvGecikenler.Columns["Id"].MinimumWidth = 46;
            _dgvGecikenler.Columns["Tur"].FillWeight = 12;
            _dgvGecikenler.Columns["Tur"].MinimumWidth = 95;
            _dgvGecikenler.Columns["Baslik"].FillWeight = 34;
            _dgvGecikenler.Columns["Baslik"].MinimumWidth = 190;
            _dgvGecikenler.Columns["SonTarih"].FillWeight = 11;
            _dgvGecikenler.Columns["SonTarih"].MinimumWidth = 95;
            _dgvGecikenler.Columns["GecikenGun"].FillWeight = 10;
            _dgvGecikenler.Columns["GecikenGun"].MinimumWidth = 90;
            _dgvGecikenler.Columns["Atanan"].FillWeight = 15;
            _dgvGecikenler.Columns["Atanan"].MinimumWidth = 130;
            _dgvGecikenler.Columns["Durum"].FillWeight = 12;
            _dgvGecikenler.Columns["Durum"].MinimumWidth = 100;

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
            duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            TableLayoutPanel aramaCubugu = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 4)
            };
            aramaCubugu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            aramaCubugu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            _txtArama = new TextBox
            {
                Dock = DockStyle.Fill,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(0, 4, 8, 4),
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
            btnAra.MinimumSize = new Size(110, 32);
            btnAra.Padding = new Padding(14, 5, 14, 5);
            btnAra.Anchor = AnchorStyles.Right;
            btnAra.Margin = new Padding(0, 2, 0, 2);
            btnAra.Click += (s, e) => AramaYap();

            aramaCubugu.Controls.Add(_txtArama, 0, 0);
            aramaCubugu.Controls.Add(btnAra, 1, 0);

            _lblAramaOzet = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ForeColor = Color.FromArgb(71, 85, 105),
                Margin = new Padding(0, 2, 0, 6),
                Text = "Arama yapmak için metin girip Ara butonuna basın."
            };

            _dgvAramaSonuclari = TabloOlustur();
            _dgvAramaSonuclari.Columns.Add("KayitTuru", "Kayıt Türü");
            _dgvAramaSonuclari.Columns.Add("Bilgi", "Sonuç (ToString)");
            _dgvAramaSonuclari.Columns["KayitTuru"].FillWeight = 14;
            _dgvAramaSonuclari.Columns["KayitTuru"].MinimumWidth = 105;
            _dgvAramaSonuclari.Columns["Bilgi"].FillWeight = 86;
            _dgvAramaSonuclari.Columns["Bilgi"].MinimumWidth = 300;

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
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(226, 232, 240),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Padding = new Padding(5)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Padding = new Padding(4),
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
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(0, 34),
                Padding = new Padding(10, 6, 10, 6),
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

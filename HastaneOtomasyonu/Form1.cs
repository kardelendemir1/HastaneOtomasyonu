using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using HastaneOtomasyonu.Data;
using HastaneOtomasyonu.Helpers;
using HastaneOtomasyonu.Models;

namespace HastaneOtomasyonu
{
    public partial class Form1 : XtraForm
    {
        private readonly RandevuRepository _repo;
        private readonly Hasta _hasta;

        private XtraTabControl _tabControl;
        private SimpleButton _btnNavRandevular;
        private SimpleButton _btnNavYeniRandevu;
        private SimpleButton _btnNavProfil;
        private ComboBoxEdit _cmbIl;
        private ComboBoxEdit _cmbHastane;
        private ComboBoxEdit _cmbPoliklinik;
        private ComboBoxEdit _cmbDoktor;
        private DateEdit _dtTarih;
        private MemoEdit _txtNot;
        private FlowLayoutPanel _pnlSaatler;
        private LabelControl _lblOzet;
        private SimpleButton _btnRandevuOnayla;

        private DataGridView _gridRandevular;
        private SimpleButton _btnIptalEt;

        private TextEdit _txtProfilTel;
        private TextEdit _txtProfilEposta;
        private TextEdit _txtProfilBoy;
        private TextEdit _txtProfilKilo;

        private List<Hastane> _hastaneler = new List<Hastane>();
        private List<Poliklinik> _poliklinikler = new List<Poliklinik>();
        private List<Doktor> _doktorlar = new List<Doktor>();
        private string _seciliSaat;

        private static readonly string[] TumSaatler =
        {
            "09:00", "09:15", "09:30", "09:45",
            "10:00", "10:15", "10:30", "10:45",
            "11:00", "11:15", "11:30", "11:45",
            "13:00", "13:15", "13:30", "13:45",
            "14:00", "14:15", "14:30", "14:45",
            "15:00", "15:15", "15:30", "15:45",
            "16:00", "16:15", "16:30"
        };

        public Form1(RandevuRepository repo, Hasta hasta)
        {
            _repo = repo;
            _hasta = hasta;
            InitializeComponent();
            BuildMhrsUi();
            LoadInitialData();
        }

        private void BuildMhrsUi()
        {
            Text = $"DEMİRMED • Online Hastane Randevu Sistemi | {_hasta.TamAd}";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1220, 760);
            MinimumSize = new Size(980, 640);
            WindowState = FormWindowState.Maximized;
            BackColor = UiTheme.BgCream;

            var topBar = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 70,
                Padding = new Padding(24, 12, 24, 12),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            topBar.Appearance.BackColor = UiTheme.Brown800;
            topBar.Appearance.Options.UseBackColor = true;

            var leftBrand = new Panel
            {
                Dock = DockStyle.Left,
                Width = 560,
                BackColor = Color.Transparent
            };

            var lblBrand = new LabelControl
            {
                Text = "DEMİRMED  ⚕",
                Location = new Point(0, 2),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(260, 26)
            };
            lblBrand.Appearance.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBrand.Appearance.ForeColor = Color.White;

            var lblHasta = new LabelControl
            {
                Text = "Hoşgeldiniz",
                Location = new Point(0, 28),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(300, 18)
            };
            lblHasta.Appearance.Font = new Font("Segoe UI", 9.5F);
            lblHasta.Appearance.ForeColor = Color.FromArgb(244, 236, 227);

            leftBrand.Controls.Add(lblBrand);
            leftBrand.Controls.Add(lblHasta);

            var rightActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 600,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            var btnCikis = CreateHeaderNavButton("Çıkış Yap");
            _btnNavProfil = CreateHeaderNavButton("Profilim");
            _btnNavYeniRandevu = CreateHeaderNavButton("Yeni Randevu Al");
            _btnNavRandevular = CreateHeaderNavButton("Randevularım");

            _btnNavRandevular.Click += (s, e) => SwitchTab(0);
            _btnNavYeniRandevu.Click += (s, e) => SwitchTab(1);
            _btnNavProfil.Click += (s, e) => SwitchTab(2);
            btnCikis.Click += (s, e) =>
            {
                DialogResult = DialogResult.Retry;
                Close();
            };

            rightActions.Controls.Add(btnCikis);
            rightActions.Controls.Add(_btnNavProfil);
            rightActions.Controls.Add(_btnNavYeniRandevu);
            rightActions.Controls.Add(_btnNavRandevular);

            topBar.Controls.Add(leftBrand);
            topBar.Controls.Add(rightActions);
            Controls.Add(topBar);

            _tabControl = new XtraTabControl
            {
                Dock = DockStyle.Fill,
                ShowTabHeader = DevExpress.Utils.DefaultBoolean.False
            };

            var tabRandevularim = new XtraTabPage { Text = "Randevularım", BackColor = UiTheme.BgCream };
            var tabRandevuAl = new XtraTabPage { Text = "Yeni Randevu Al", BackColor = UiTheme.BgCream };
            var tabProfil = new XtraTabPage { Text = "Profilim", BackColor = UiTheme.BgCream };

            BuildRandevularimTab(tabRandevularim);
            BuildRandevuAlTab(tabRandevuAl);
            BuildProfilTab(tabProfil);

            _tabControl.TabPages.AddRange(new[] { tabRandevularim, tabRandevuAl, tabProfil });
            Controls.Add(_tabControl);
            _tabControl.BringToFront();
            SwitchTab(0);
        }

        private SimpleButton CreateHeaderNavButton(string text)
        {
            var btn = new SimpleButton
            {
                Text = text,
                Size = new Size(138, 40),
                Margin = new Padding(8, 2, 0, 0),
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Cursor = Cursors.Hand
            };
            btn.Appearance.BackColor = UiTheme.Brown800;
            btn.Appearance.ForeColor = Color.FromArgb(244, 236, 227);
            btn.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            UiTheme.ApplyRoundedCorners(btn, 18);
            return btn;
        }

        private void SwitchTab(int index)
        {
            _tabControl.SelectedTabPageIndex = index;
            SimpleButton[] navButtons = { _btnNavRandevular, _btnNavYeniRandevu, _btnNavProfil };
            for (int i = 0; i < navButtons.Length; i++)
            {
                bool active = i == index;
                navButtons[i].Appearance.BackColor = active ? UiTheme.Brown700 : UiTheme.Brown800;
                navButtons[i].Appearance.ForeColor = active ? Color.White : Color.FromArgb(230, 218, 204);
            }
        }

        private void BuildRandevularimTab(XtraTabPage tab)
        {
            var container = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24),
                BackColor = UiTheme.BgCream
            };

            var topActions = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 58,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            topActions.Appearance.BackColor = UiTheme.BgCream;
            topActions.Appearance.Options.UseBackColor = true;

            var btnYeni = new SimpleButton
            {
                Text = "+ Yeni Randevu Al",
                Location = new Point(0, 8),
                Size = new Size(175, 38)
            };
            UiTheme.StylePrimaryButton(btnYeni);
            btnYeni.Click += (s, e) => SwitchTab(1);

            var btnYenile = new SimpleButton
            {
                Text = "Listeyi Yenile",
                Location = new Point(187, 8),
                Size = new Size(135, 38)
            };
            UiTheme.StyleSecondaryButton(btnYenile);
            btnYenile.Click += (s, e) => LoadRandevularim();

            _btnIptalEt = new SimpleButton
            {
                Text = "Seçili Randevuyu İptal Et",
                Location = new Point(334, 8),
                Size = new Size(215, 38)
            };
            UiTheme.StyleDangerButton(_btnIptalEt);
            _btnIptalEt.Click += BtnIptalEt_Click;

            topActions.Controls.Add(btnYeni);
            topActions.Controls.Add(btnYenile);
            topActions.Controls.Add(_btnIptalEt);

            _gridRandevular = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = UiTheme.BorderSand,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 42,
                Font = new Font("Segoe UI", 9.5F)
            };
            _gridRandevular.RowTemplate.Height = 36;
            _gridRandevular.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.Brown800;
            _gridRandevular.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _gridRandevular.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _gridRandevular.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 249, 245);
            _gridRandevular.DefaultCellStyle.SelectionBackColor = UiTheme.Brown100;
            _gridRandevular.DefaultCellStyle.SelectionForeColor = UiTheme.Brown900;
            _gridRandevular.CellFormatting += GridRandevular_CellFormatting;

            container.Controls.Add(_gridRandevular);
            container.Controls.Add(topActions);
            tab.Controls.Add(container);
        }

        private void BuildRandevuAlTab(XtraTabPage tab)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20),
                BackColor = UiTheme.BgCream
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 430F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var leftGroup = new GroupControl
            {
                Text = "1. Muayene Yeri ve Hekim Seçimi",
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 12, 16, 12),
                Margin = new Padding(0, 0, 16, 0)
            };
            leftGroup.AppearanceCaption.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            leftGroup.AppearanceCaption.ForeColor = UiTheme.Brown900;

            var leftScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true
            };

            int y = 8;
            _cmbIl = AddCombo(leftScroll, "İl (81 İl)", ref y);
            _cmbIl.SelectedIndexChanged += (s, e) => LoadHastaneler();

            _cmbHastane = AddCombo(leftScroll, "Hastane", ref y);
            _cmbHastane.SelectedIndexChanged += (s, e) => LoadPoliklinikler();

            _cmbPoliklinik = AddCombo(leftScroll, "Poliklinik (MHRS Bölümleri)", ref y);
            _cmbPoliklinik.SelectedIndexChanged += (s, e) => LoadDoktorlar();

            _cmbDoktor = AddCombo(leftScroll, "Hekim", ref y);
            _cmbDoktor.SelectedIndexChanged += (s, e) => RefreshSaatSlotlari();

            var lblTarih = new LabelControl { Text = "Randevu Tarihi", Location = new Point(4, y) };
            lblTarih.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _dtTarih = new DateEdit
            {
                Location = new Point(4, y + 20),
                Size = new Size(375, 30),
                EditValue = DateTime.Today.DayOfWeek == DayOfWeek.Saturday
                    ? DateTime.Today.AddDays(2)
                    : (DateTime.Today.DayOfWeek == DayOfWeek.Sunday ? DateTime.Today.AddDays(1) : DateTime.Today)
            };
            _dtTarih.Properties.MinValue = DateTime.Today;
            _dtTarih.Properties.MaxValue = DateTime.Today.AddDays(15);
            _dtTarih.EditValueChanged += (s, e) => RefreshSaatSlotlari();
            UiTheme.StyleInput(_dtTarih, 12);
            leftScroll.Controls.Add(lblTarih);
            leftScroll.Controls.Add(_dtTarih);
            y += 62;

            var lblNot = new LabelControl { Text = "Şikayet / Not (İsteğe Bağlı)", Location = new Point(4, y) };
            lblNot.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _txtNot = new MemoEdit
            {
                Location = new Point(4, y + 20),
                Size = new Size(375, 84)
            };
            _txtNot.Properties.MaxLength = 250;
            UiTheme.StyleInput(_txtNot, 12);
            leftScroll.Controls.Add(lblNot);
            leftScroll.Controls.Add(_txtNot);

            leftGroup.Controls.Add(leftScroll);

            var rightGroup = new GroupControl
            {
                Text = "2. Uygun Randevu Saatleri ve Onay",
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 12, 16, 16)
            };
            rightGroup.AppearanceCaption.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            rightGroup.AppearanceCaption.ForeColor = UiTheme.Brown900;

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 126,
                Padding = new Padding(4, 10, 4, 0)
            };

            _lblOzet = new LabelControl
            {
                Text = "Lütfen hekim, tarih ve saat seçiniz.",
                Dock = DockStyle.Top,
                Height = 56,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            _lblOzet.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _lblOzet.Appearance.ForeColor = UiTheme.Brown900;
            _lblOzet.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

            _btnRandevuOnayla = new SimpleButton
            {
                Text = "Randevu Al",
                Dock = DockStyle.Bottom,
                Height = 48,
                Enabled = false
            };
            UiTheme.StylePrimaryButton(_btnRandevuOnayla);
            _btnRandevuOnayla.Appearance.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            _btnRandevuOnayla.Click += BtnRandevuOnayla_Click;

            bottomPanel.Controls.Add(_lblOzet);
            bottomPanel.Controls.Add(_btnRandevuOnayla);

            _pnlSaatler = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(4)
            };

            rightGroup.Controls.Add(_pnlSaatler);
            rightGroup.Controls.Add(bottomPanel);

            layout.Controls.Add(leftGroup, 0, 0);
            layout.Controls.Add(rightGroup, 1, 0);
            tab.Controls.Add(layout);
        }

        private ComboBoxEdit AddCombo(Control parent, string label, ref int y)
        {
            var lbl = new LabelControl { Text = label, Location = new Point(4, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            var cmb = new ComboBoxEdit
            {
                Location = new Point(4, y + 20),
                Size = new Size(375, 30)
            };
            cmb.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmb.Properties.DropDownRows = 12;
            UiTheme.StyleInput(cmb, 12);
            parent.Controls.Add(lbl);
            parent.Controls.Add(cmb);
            y += 62;
            return cmb;
        }

        private void BuildProfilTab(XtraTabPage tab)
        {
            var centerHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.BgCream,
                AutoScroll = true
            };

            var card = new PanelControl
            {
                Size = new Size(560, 485),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
            };
            card.Appearance.BackColor = Color.White;
            card.Appearance.BorderColor = UiTheme.BorderSand;
            card.Appearance.Options.UseBackColor = true;
            card.Appearance.Options.UseBorderColor = true;
            UiTheme.ApplyRoundedCorners(card, 20);

            var cardHeader = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 52,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            cardHeader.Appearance.BackColor = UiTheme.Brown800;
            cardHeader.Appearance.Options.UseBackColor = true;
            var lblH = new LabelControl
            {
                Text = "Profil Bilgilerim",
                Dock = DockStyle.Fill,
                Padding = new Padding(22, 0, 0, 0),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblH.Appearance.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblH.Appearance.ForeColor = Color.White;
            lblH.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            cardHeader.Controls.Add(lblH);
            card.Controls.Add(cardHeader);

            int y = 74;
            AddReadOnlyRow(card, "Ad Soyad:", _hasta.TamAd, ref y);
            AddReadOnlyRow(card, "T.C. Kimlik No:", _hasta.TcKimlikNo, ref y);
            AddReadOnlyRow(card, "Yaş:", $"{_hasta.Yas} yaşında", ref y);
            AddReadOnlyRow(card, "Cinsiyet:", _hasta.Cinsiyet, ref y);

            _txtProfilBoy = AddEditableProfileRow(card, "Boy (cm):", _hasta.Boy?.ToString() ?? string.Empty, ref y);
            _txtProfilKilo = AddEditableProfileRow(card, "Kilo (kg):", _hasta.Kilo?.ToString() ?? string.Empty, ref y);
            _txtProfilTel = AddEditableProfileRow(card, "Telefon:", _hasta.Telefon, ref y);
            _txtProfilEposta = AddEditableProfileRow(card, "E-posta:", _hasta.Eposta, ref y);

            var btnGuncelle = new SimpleButton
            {
                Text = "Bilgileri Güncelle",
                Location = new Point(190, y + 12),
                Size = new Size(200, 40)
            };
            UiTheme.StylePrimaryButton(btnGuncelle);
            btnGuncelle.Click += (s, e) =>
            {
                int? boy = int.TryParse(_txtProfilBoy.Text.Trim(), out int b) ? b : (int?)null;
                int? kilo = int.TryParse(_txtProfilKilo.Text.Trim(), out int k) ? k : (int?)null;

                try
                {
                    _repo.HastaProfilGuncelle(_hasta.Id, _txtProfilTel.Text.Trim(), _txtProfilEposta.Text.Trim(), boy, kilo);
                    _hasta.Telefon = _txtProfilTel.Text.Trim();
                    _hasta.Eposta = _txtProfilEposta.Text.Trim();
                    _hasta.Boy = boy;
                    _hasta.Kilo = kilo;
                    XtraMessageBox.Show("Profil bilgileriniz güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            card.Controls.Add(btnGuncelle);

            Action centerCard = () =>
            {
                card.Location = new Point(
                    Math.Max(16, (centerHost.ClientSize.Width - card.Width) / 2),
                    Math.Max(16, (centerHost.ClientSize.Height - card.Height) / 2));
            };
            centerHost.Resize += (s, e) => centerCard();
            centerHost.Controls.Add(card);
            tab.Controls.Add(centerHost);
            centerCard();
        }

        private TextEdit AddEditableProfileRow(Control parent, string label, string value, ref int y)
        {
            var lbl = new LabelControl { Text = label, Location = new Point(28, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbl.Appearance.ForeColor = UiTheme.Brown900;
            var txt = new TextEdit { Text = value, Location = new Point(190, y - 4), Size = new Size(330, 30) };
            UiTheme.StyleInput(txt, 12);
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            y += 42;
            return txt;
        }

        private void AddReadOnlyRow(Control parent, string label, string value, ref int y)
        {
            var lbl = new LabelControl { Text = label, Location = new Point(28, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbl.Appearance.ForeColor = UiTheme.Brown900;
            var val = new LabelControl { Text = value, Location = new Point(190, y) };
            val.Appearance.Font = new Font("Segoe UI", 9.5F);
            parent.Controls.Add(lbl);
            parent.Controls.Add(val);
            y += 34;
        }

        private void LoadInitialData()
        {
            try
            {
                _cmbIl.Properties.Items.Clear();
                foreach (var il in _repo.IlleriGetir())
                    _cmbIl.Properties.Items.Add(il);

                if (_cmbIl.Properties.Items.Count > 0)
                    _cmbIl.SelectedIndex = 0;

                LoadRandevularim();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veriler yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHastaneler()
        {
            _cmbHastane.Properties.Items.Clear();
            _cmbPoliklinik.Properties.Items.Clear();
            _cmbDoktor.Properties.Items.Clear();
            _hastaneler.Clear();

            if (_cmbIl.SelectedIndex < 0) return;

            _hastaneler = _repo.HastaneleriGetir(_cmbIl.Text);
            foreach (var h in _hastaneler)
                _cmbHastane.Properties.Items.Add(h.GorunenAd);

            if (_hastaneler.Count > 0)
                _cmbHastane.SelectedIndex = 0;
        }

        private void LoadPoliklinikler()
        {
            _cmbPoliklinik.Properties.Items.Clear();
            _cmbDoktor.Properties.Items.Clear();
            _poliklinikler.Clear();

            if (_cmbHastane.SelectedIndex < 0 || _cmbHastane.SelectedIndex >= _hastaneler.Count) return;

            int hastaneId = _hastaneler[_cmbHastane.SelectedIndex].Id;
            _poliklinikler = _repo.PoliklinikleriGetir(hastaneId);
            foreach (var p in _poliklinikler)
                _cmbPoliklinik.Properties.Items.Add(p.Ad);

            if (_poliklinikler.Count > 0)
                _cmbPoliklinik.SelectedIndex = 0;
        }

        private void LoadDoktorlar()
        {
            _cmbDoktor.Properties.Items.Clear();
            _doktorlar.Clear();

            if (_cmbHastane.SelectedIndex < 0 || _cmbPoliklinik.SelectedIndex < 0) return;

            int hastaneId = _hastaneler[_cmbHastane.SelectedIndex].Id;
            int poliklinikId = _poliklinikler[_cmbPoliklinik.SelectedIndex].Id;

            _doktorlar = _repo.DoktorlariGetir(hastaneId, poliklinikId);
            foreach (var d in _doktorlar)
                _cmbDoktor.Properties.Items.Add(d.TamAd);

            if (_doktorlar.Count > 0)
                _cmbDoktor.SelectedIndex = 0;
            else
                RefreshSaatSlotlari();
        }

        private void RefreshSaatSlotlari()
        {
            _pnlSaatler.Controls.Clear();
            _seciliSaat = null;
            _btnRandevuOnayla.Enabled = false;

            if (_cmbDoktor.SelectedIndex < 0 || _cmbDoktor.SelectedIndex >= _doktorlar.Count)
            {
                _lblOzet.Text = "Lütfen uygun bir hekim seçiniz.";
                return;
            }

            DateTime seciliTarih = _dtTarih.DateTime.Date;
            if (seciliTarih.DayOfWeek == DayOfWeek.Saturday || seciliTarih.DayOfWeek == DayOfWeek.Sunday)
            {
                _lblOzet.Text = "Hafta sonu poliklinik randevusu verilmemektedir. Lütfen hafta içi bir tarih seçiniz.";
                return;
            }

            var doktor = _doktorlar[_cmbDoktor.SelectedIndex];
            HashSet<string> doluSaatler = _repo.DoluSaatleriGetir(doktor.Id, seciliTarih);
            DateTime simdi = DateTime.Now;

            foreach (string saat in TumSaatler)
            {
                DateTime slotZamani = DateTime.Parse($"{seciliTarih:yyyy-MM-dd} {saat}");
                bool gecmis = slotZamani <= simdi;
                bool dolu = doluSaatler.Contains(saat);

                var btn = new SimpleButton
                {
                    Text = dolu ? $"{saat}\n(Dolu)" : saat,
                    Size = new Size(96, 48),
                    Margin = new Padding(6),
                    Enabled = !dolu && !gecmis,
                    Tag = saat,
                    ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
                };
                btn.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                UiTheme.ApplyRoundedCorners(btn, 16);

                if (!btn.Enabled)
                {
                    btn.Appearance.BackColor = Color.FromArgb(236, 232, 226);
                    btn.Appearance.ForeColor = Color.Gray;
                }
                else
                {
                    btn.Appearance.BackColor = UiTheme.EmeraldBg;
                    btn.Appearance.ForeColor = UiTheme.Emerald;
                    btn.Click += SaatButonu_Click;
                }

                btn.Appearance.Options.UseBackColor = true;
                btn.Appearance.Options.UseForeColor = true;
                _pnlSaatler.Controls.Add(btn);
            }

            _lblOzet.Text = $"{doktor.TamAd} • {seciliTarih:dd.MM.yyyy dddd} için bir saat seçiniz; ardından aşağıdaki 'Randevu Al' butonuna tıklayınız.";
        }

        private void SaatButonu_Click(object sender, EventArgs e)
        {
            var clicked = (SimpleButton)sender;
            _seciliSaat = clicked.Tag.ToString();

            foreach (Control ctrl in _pnlSaatler.Controls)
            {
                if (ctrl is SimpleButton b && b.Enabled)
                {
                    bool selected = b == clicked;
                    b.Appearance.BackColor = selected ? UiTheme.Brown700 : UiTheme.EmeraldBg;
                    b.Appearance.ForeColor = selected ? Color.White : UiTheme.Emerald;
                }
            }

            var hastane = _hastaneler[_cmbHastane.SelectedIndex];
            var poliklinik = _poliklinikler[_cmbPoliklinik.SelectedIndex];
            var doktor = _doktorlar[_cmbDoktor.SelectedIndex];

            _lblOzet.Text = $"Seçili Randevu: {hastane.Ad} / {poliklinik.Ad} — {doktor.TamAd} ({_dtTarih.DateTime:dd.MM.yyyy} saat {_seciliSaat})";
            _btnRandevuOnayla.Enabled = true;
        }

        private void BtnRandevuOnayla_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_seciliSaat) || _cmbDoktor.SelectedIndex < 0)
                return;

            var doktor = _doktorlar[_cmbDoktor.SelectedIndex];
            var poliklinik = _poliklinikler[_cmbPoliklinik.SelectedIndex];
            DateTime tarih = _dtTarih.DateTime.Date;

            try
            {
                if (_repo.HastaAyniGunPoliklinikRandevusuVarMi(_hasta.Id, poliklinik.Id, tarih))
                {
                    XtraMessageBox.Show(
                        "Aynı gün içinde aynı poliklinikten birden fazla aktif randevu alamazsınız.",
                        "MHRS Kuralı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                _repo.RandevuOlustur(_hasta.Id, doktor.Id, tarih, _seciliSaat, _txtNot.Text);
                XtraMessageBox.Show(
                    $"Randevunuz onaylandı.\n\nHekim: {doktor.TamAd}\nTarih/Saat: {tarih:dd.MM.yyyy} {_seciliSaat}",
                    "Randevu Onaylandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _txtNot.Text = string.Empty;
                RefreshSaatSlotlari();
                LoadRandevularim();
                _tabControl.SelectedTabPageIndex = 0;
                SwitchTab(0);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2601 || sqlEx.Number == 2627)
            {
                XtraMessageBox.Show("Seçtiğiniz saat dilimi az önce başka bir hasta tarafından alındı. Lütfen başka bir saat seçiniz.", "Slot Dolu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshSaatSlotlari();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Randevu oluşturulurken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRandevularim()
        {
            var liste = _repo.HastaRandevulariniGetir(_hasta.Id);
            _gridRandevular.DataSource = liste;

            string[] hidden = { "Id", "HastaId", "DoktorId", "HastaTamAd", "HastaTc", "OlusturmaTarihi" };
            foreach (var col in hidden)
            {
                if (_gridRandevular.Columns[col] != null) _gridRandevular.Columns[col].Visible = false;
            }

            RenameColumn("Il", "İl");
            RenameColumn("HastaneAd", "Hastane");
            RenameColumn("PoliklinikAd", "Poliklinik");
            RenameColumn("DoktorTamAd", "Doktor");
            RenameColumn("RandevuTarihi", "Tarih");
            RenameColumn("RandevuSaati", "Saat");
            RenameColumn("Durum", "Durum");
            RenameColumn("Notlar", "Notlar");
        }

        private void RenameColumn(string name, string header)
        {
            if (_gridRandevular.Columns[name] != null)
                _gridRandevular.Columns[name].HeaderText = header;
        }

        private void GridRandevular_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_gridRandevular.Columns[e.ColumnIndex].Name == "Durum" && e.Value != null)
            {
                string durum = e.Value.ToString();
                if (durum == "Aktif")
                {
                    e.Value = "Onaylandı";
                    e.CellStyle.ForeColor = UiTheme.Emerald;
                    e.CellStyle.BackColor = UiTheme.EmeraldBg;
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (durum == "Iptal")
                {
                    e.Value = "İptal Edildi";
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                }
                else if (durum == "Tamamlandi")
                {
                    e.Value = "Tamamlandı";
                    e.CellStyle.ForeColor = Color.FromArgb(29, 78, 216);
                }
            }
        }

        private void BtnIptalEt_Click(object sender, EventArgs e)
        {
            if (_gridRandevular.CurrentRow == null)
            {
                XtraMessageBox.Show("Lütfen iptal etmek istediğiniz randevuyu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var secili = _gridRandevular.CurrentRow.DataBoundItem as RandevuDetay;
            if (secili == null) return;

            if (secili.Durum != "Aktif")
            {
                XtraMessageBox.Show("Sadece onaylı/aktif durumdaki randevular iptal edilebilir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var onay = XtraMessageBox.Show(
                $"{secili.RandevuTarihi:dd.MM.yyyy} {secili.RandevuSaati} tarihli {secili.DoktorTamAd} randevunuzu iptal etmek istediğinize emin misiniz?",
                "Randevu İptali",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                _repo.RandevuIptalEt(secili.Id, _hasta.Id);
                LoadRandevularim();
                RefreshSaatSlotlari();
                XtraMessageBox.Show("Randevunuz iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("İptal işlemi sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

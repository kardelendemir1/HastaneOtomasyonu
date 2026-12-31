using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HastaneOtomasyonu.Data;
using HastaneOtomasyonu.Helpers;
using HastaneOtomasyonu.Models;

namespace HastaneOtomasyonu.Forms
{
    public class HomeForm : XtraForm
    {
        private readonly RandevuRepository _repo;
        private Panel _leftHost;
        private SimpleButton _btnNavGiris;
        private SimpleButton _btnNavKayit;

        public Hasta GirisYapanHasta { get; private set; }

        public HomeForm(RandevuRepository repo)
        {
            _repo = repo;
            InitializeUi();
            ShowWelcomeView();
        }

        private void InitializeUi()
        {
            Text = "DEMİRMED • Online Hastane Randevu Sistemi";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1220, 740);
            MinimumSize = new Size(960, 620);
            WindowState = FormWindowState.Maximized;
            BackColor = UiTheme.BgCream;

            var topBar = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 68,
                Padding = new Padding(24, 14, 24, 14),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            topBar.Appearance.BackColor = UiTheme.Brown800;
            topBar.Appearance.Options.UseBackColor = true;

            var lblBrand = new LabelControl
            {
                Text = "DEMİRMED  ⚕",
                Dock = DockStyle.Left,
                AutoSizeMode = LabelAutoSizeMode.None,
                Width = 260,
                Cursor = Cursors.Hand
            };
            lblBrand.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBrand.Appearance.ForeColor = Color.White;
            lblBrand.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblBrand.Click += (s, e) => ShowWelcomeView();

            var navRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 280,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            _btnNavKayit = CreateTopNavButton("Kayıt Ol");
            _btnNavGiris = CreateTopNavButton("Giriş Yap");

            _btnNavGiris.Click += (s, e) => ShowLoginView();
            _btnNavKayit.Click += (s, e) => ShowRegisterView();

            navRight.Controls.Add(_btnNavKayit);
            navRight.Controls.Add(_btnNavGiris);

            topBar.Controls.Add(lblBrand);
            topBar.Controls.Add(navRight);

            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UiTheme.BgCream
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _leftHost = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = UiTheme.BgCream
            };

            var rightHost = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            rightHost.Controls.Add(UiTheme.CreateLobbyPictureBox());

            split.Controls.Add(_leftHost, 0, 0);
            split.Controls.Add(rightHost, 1, 0);

            Controls.Add(split);
            Controls.Add(topBar);
            split.BringToFront();
        }

        private SimpleButton CreateTopNavButton(string text)
        {
            var btn = new SimpleButton
            {
                Text = text,
                Size = new Size(124, 38),
                Margin = new Padding(10, 0, 0, 0),
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Cursor = Cursors.Hand
            };
            btn.Appearance.BackColor = UiTheme.Brown800;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            UiTheme.ApplyRoundedCorners(btn, 18);
            return btn;
        }

        private void SetActiveNav(SimpleButton activeBtn)
        {
            _btnNavGiris.Appearance.BackColor = activeBtn == _btnNavGiris ? UiTheme.Brown700 : UiTheme.Brown800;
            _btnNavKayit.Appearance.BackColor = activeBtn == _btnNavKayit ? UiTheme.Brown700 : UiTheme.Brown800;
        }

        private void MountCenteredCard(PanelControl card)
        {
            UiTheme.ApplyRoundedCorners(card, 24);
            _leftHost.Controls.Clear();
            _leftHost.Controls.Add(card);

            Action center = () =>
            {
                card.Location = new Point(
                    Math.Max(16, (_leftHost.ClientSize.Width - card.Width) / 2),
                    Math.Max(16, (_leftHost.ClientSize.Height - card.Height) / 2));
            };
            _leftHost.Resize += (s, e) => center();
            center();
        }

        private void ShowWelcomeView()
        {
            SetActiveNav(null);
            AcceptButton = null;

            var card = new PanelControl
            {
                Size = new Size(510, 365),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
            };
            card.Appearance.BackColor = UiTheme.CardWhite;
            card.Appearance.BorderColor = UiTheme.BorderSand;
            card.Appearance.Options.UseBackColor = true;
            card.Appearance.Options.UseBorderColor = true;

            var lblWelcome = new LabelControl
            {
                Text = "DEMİRMED ONLİNE\r\nRANDEVU SİSTEMİNE\r\nHOŞGELDİNİZ",
                Location = new Point(30, 30),
                Size = new Size(450, 155),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblWelcome.Appearance.Font = new Font("Segoe UI", 18.5F, FontStyle.Bold);
            lblWelcome.Appearance.ForeColor = UiTheme.Brown900;
            lblWelcome.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblWelcome.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblWelcome.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

            var lblSub = new LabelControl
            {
                Text = "Türkiye'nin alanında uzman hekimleriyle görüşmek\r\niçin doğru adresiniz.",
                Location = new Point(30, 192),
                Size = new Size(450, 56),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblSub.Appearance.Font = new Font("Segoe UI", 10.5F);
            lblSub.Appearance.ForeColor = UiTheme.Crimson;
            lblSub.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblSub.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

            var btnRandevu = new SimpleButton
            {
                Text = "Yeni Randevu Al",
                Location = new Point(155, 272),
                Size = new Size(200, 46)
            };
            UiTheme.StylePrimaryButton(btnRandevu, 22);
            btnRandevu.Click += (s, e) => ShowLoginView();
           
            

            card.Controls.Add(lblWelcome);
            card.Controls.Add(lblSub);
            card.Controls.Add(btnRandevu);
            MountCenteredCard(card);
        }

        private void ShowLoginView(string prefillTc = "")
        {
            SetActiveNav(_btnNavGiris);

            var card = new PanelControl
            {
                Size = new Size(410, 345),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
            };
            card.Appearance.BackColor = UiTheme.CardWhite;
            card.Appearance.BorderColor = UiTheme.BorderSand;
            card.Appearance.Options.UseBackColor = true;
            card.Appearance.Options.UseBorderColor = true;

            var lblTitle = new LabelControl
            {
                Text = "Giriş Yap",
                Location = new Point(28, 28),
                Size = new Size(354, 34),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblTitle.Appearance.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.Appearance.ForeColor = UiTheme.Brown900;
            lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            var lblTc = new LabelControl
            {
                Text = "T.C. Kimlik No",
                Location = new Point(28, 84)
            };
            lblTc.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTc.Appearance.ForeColor = UiTheme.Brown900;

            var txtTc = new TextEdit
            {
                Location = new Point(28, 106),
                Size = new Size(354, 34),
                Text = prefillTc
            };
            txtTc.Properties.MaxLength = 11;
            txtTc.Properties.NullValuePrompt = "11 haneli T.C. Kimlik No";
            UiTheme.StyleInput(txtTc, 14);

            var lblSifre = new LabelControl
            {
                Text = "Şifre",
                Location = new Point(28, 154)
            };
            lblSifre.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSifre.Appearance.ForeColor = UiTheme.Brown900;

            var txtSifre = new TextEdit
            {
                Location = new Point(28, 176),
                Size = new Size(354, 34)
            };
            txtSifre.Properties.UseSystemPasswordChar = true;
            txtSifre.Properties.NullValuePrompt = "Şifrenizi giriniz";
            UiTheme.StyleInput(txtSifre, 14);

            var btnGiris = new SimpleButton
            {
                Text = "Giriş Yap",
                Location = new Point(28, 224),
                Size = new Size(354, 42)
            };
            UiTheme.StylePrimaryButton(btnGiris);
            btnGiris.Click += (s, e) =>
            {
                string tc = txtTc.Text.Trim();
                string sifre = txtSifre.Text;

                if (!SecurityHelper.VerifyTcKimlikNo(tc))
                {
                    XtraMessageBox.Show("Lütfen geçerli 11 haneli bir T.C. Kimlik Numarası giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTc.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(sifre))
                {
                    XtraMessageBox.Show("Lütfen şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSifre.Focus();
                    return;
                }

                try
                {
                    Hasta hasta = _repo.GirisYap(tc, sifre);
                    if (hasta == null)
                    {
                        XtraMessageBox.Show("T.C. Kimlik Numarası veya şifre hatalı.", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    GirisYapanHasta = hasta;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Veritabanı bağlantısı sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            var btnKayitLink = new SimpleButton
            {
                Text = "Hesabınız yok mu? Şimdi kayıt olun.",
                Location = new Point(28, 282),
                Size = new Size(354, 30),
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            btnKayitLink.Appearance.BackColor = UiTheme.CardWhite;
            btnKayitLink.Appearance.ForeColor = UiTheme.Brown700;
            btnKayitLink.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            btnKayitLink.Appearance.Options.UseBackColor = true;
            btnKayitLink.Appearance.Options.UseForeColor = true;
            btnKayitLink.Appearance.Options.UseFont = true;
            btnKayitLink.Click += (s, e) => ShowRegisterView();

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblTc);
            card.Controls.Add(txtTc);
            card.Controls.Add(lblSifre);
            card.Controls.Add(txtSifre);
            card.Controls.Add(btnGiris);
            card.Controls.Add(btnKayitLink);

            MountCenteredCard(card);
            AcceptButton = btnGiris;
            if (string.IsNullOrEmpty(prefillTc)) txtTc.Focus();
            else txtSifre.Focus();
        }

        private void ShowRegisterView()
        {
            SetActiveNav(_btnNavKayit);

            var card = new PanelControl
            {
                Size = new Size(440, 575),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
            };
            card.Appearance.BackColor = UiTheme.CardWhite;
            card.Appearance.BorderColor = UiTheme.BorderSand;
            card.Appearance.Options.UseBackColor = true;
            card.Appearance.Options.UseBorderColor = true;

            var lblTitle = new LabelControl
            {
                Text = "Kayıt Ol",
                Location = new Point(24, 18),
                Size = new Size(392, 32),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblTitle.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Appearance.ForeColor = UiTheme.Brown900;
            lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            card.Controls.Add(lblTitle);

            int y = 62;
            var txtAd = AddHalfField(card, "Ad *", 24, y, 188, 50);
            var txtSoyad = AddHalfField(card, "Soyad *", 228, y, 188, 50);
            y += 58;

            var txtTc = AddFullField(card, "T.C. Kimlik No *", y, 11);
            y += 58;

            var txtEposta = AddFullField(card, "E-posta", y, 100);
            y += 58;

            var txtTel = AddFullField(card, "Telefon", y, 20);
            y += 58;

            var lblDogum = new LabelControl { Text = "Doğum Tarihi *", Location = new Point(24, y) };
            lblDogum.Appearance.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            var dtDogum = new DateEdit
            {
                Location = new Point(24, y + 18),
                Size = new Size(188, 30),
                EditValue = new DateTime(2000, 1, 1)
            };
            dtDogum.Properties.MaxValue = DateTime.Today;
            UiTheme.StyleInput(dtDogum, 12);

            var lblCinsiyet = new LabelControl { Text = "Cinsiyet *", Location = new Point(228, y) };
            lblCinsiyet.Appearance.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            var cmbCinsiyet = new ComboBoxEdit
            {
                Location = new Point(228, y + 18),
                Size = new Size(188, 30)
            };
            cmbCinsiyet.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbCinsiyet.Properties.Items.AddRange(new object[] { "Kadın", "Erkek" });
            cmbCinsiyet.SelectedIndex = 0;
            UiTheme.StyleInput(cmbCinsiyet, 12);

            card.Controls.Add(lblDogum);
            card.Controls.Add(dtDogum);
            card.Controls.Add(lblCinsiyet);
            card.Controls.Add(cmbCinsiyet);
            y += 58;

            var txtBoy = AddHalfField(card, "Boy (cm)", 24, y, 188, 3);
            var txtKilo = AddHalfField(card, "Kilo (kg)", 228, y, 188, 3);
            y += 58;

            var txtSifre = AddHalfField(card, "Şifre *", 24, y, 188, 50, true);
            var txtSifreTekrar = AddHalfField(card, "Şifre Tekrar *", 228, y, 188, 50, true);
            y += 66;

            var btnKaydet = new SimpleButton
            {
                Text = "Kayıt Ol",
                Location = new Point(24, y),
                Size = new Size(276, 40)
            };
            UiTheme.StylePrimaryButton(btnKaydet);
            btnKaydet.Click += (s, e) =>
            {
                string tc = txtTc.Text.Trim();
                string ad = txtAd.Text.Trim();
                string soyad = txtSoyad.Text.Trim();
                string sifre = txtSifre.Text;
                string tekrar = txtSifreTekrar.Text;

                if (!SecurityHelper.VerifyTcKimlikNo(tc))
                {
                    XtraMessageBox.Show("Geçerli bir 11 haneli T.C. Kimlik Numarası giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
                {
                    XtraMessageBox.Show("Ad ve Soyad alanları zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < 6)
                {
                    XtraMessageBox.Show("Parola en az 6 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (sifre != tekrar)
                {
                    XtraMessageBox.Show("Parolalar eşleşmiyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? boy = int.TryParse(txtBoy.Text.Trim(), out int b) ? b : (int?)null;
                int? kilo = int.TryParse(txtKilo.Text.Trim(), out int k) ? k : (int?)null;

                try
                {
                    if (_repo.TcKayitliMi(tc))
                    {
                        XtraMessageBox.Show("Bu T.C. Kimlik Numarası ile zaten kayıt bulunmaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var hasta = new Hasta
                    {
                        TcKimlikNo = tc,
                        Ad = ad,
                        Soyad = soyad,
                        DogumTarihi = dtDogum.DateTime,
                        Cinsiyet = cmbCinsiyet.Text,
                        Boy = boy,
                        Kilo = kilo,
                        Telefon = txtTel.Text.Trim(),
                        Eposta = txtEposta.Text.Trim()
                    };

                    _repo.HastaKaydet(hasta, sifre);
                    XtraMessageBox.Show("Kaydınız başarıyla oluşturuldu. Şimdi giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowLoginView(tc);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Kayıt sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            var btnGirisDon = new SimpleButton
            {
                Text = "Giriş Yap",
                Location = new Point(312, y),
                Size = new Size(104, 40)
            };
            UiTheme.StyleSecondaryButton(btnGirisDon);
            btnGirisDon.Click += (s, e) => ShowLoginView();

            card.Controls.Add(btnKaydet);
            card.Controls.Add(btnGirisDon);

            MountCenteredCard(card);
            AcceptButton = btnKaydet;
        }

        private TextEdit AddFullField(Control parent, string label, int y, int maxLen)
        {
            var lbl = new LabelControl { Text = label, Location = new Point(24, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            var txt = new TextEdit { Location = new Point(24, y + 18), Size = new Size(392, 30) };
            txt.Properties.MaxLength = maxLen;
            UiTheme.StyleInput(txt, 12);
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        private TextEdit AddHalfField(Control parent, string label, int x, int y, int width, int maxLen, bool isPassword = false)
        {
            var lbl = new LabelControl { Text = label, Location = new Point(x, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            var txt = new TextEdit { Location = new Point(x, y + 18), Size = new Size(width, 30) };
            txt.Properties.MaxLength = maxLen;
            if (isPassword) txt.Properties.UseSystemPasswordChar = true;
            UiTheme.StyleInput(txt, 12);
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // HomeForm
            // 
            this.ClientSize = new System.Drawing.Size(298, 260);
            this.Name = "HomeForm";
            this.ResumeLayout(false);

        }
    }
}

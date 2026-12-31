using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HastaneOtomasyonu.Data;
using HastaneOtomasyonu.Helpers;
using HastaneOtomasyonu.Models;

namespace HastaneOtomasyonu.Forms
{
    public class RegisterForm : XtraForm
    {
        private readonly RandevuRepository _repo;
        private TextEdit _txtAd;
        private TextEdit _txtSoyad;
        private TextEdit _txtTc;
        private TextEdit _txtEposta;
        private TextEdit _txtTelefon;
        private DateEdit _dtDogum;
        private ComboBoxEdit _cmbCinsiyet;
        private TextEdit _txtBoy;
        private TextEdit _txtKilo;
        private TextEdit _txtSifre;
        private TextEdit _txtSifreTekrar;

        public string KayitliTc { get; private set; }

        public RegisterForm(RandevuRepository repo)
        {
            _repo = repo;
            InitializeUi();
        }

        private void InitializeUi()
        {
            Text = "DEMİRMED - Kayıt Ol";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(980, 650);
            MinimumSize = new Size(860, 580);
            BackColor = UiTheme.BgCream;

            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UiTheme.BgCream
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var leftHost = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = UiTheme.BgCream };
            var card = new PanelControl
            {
                Size = new Size(440, 575),
                Location = new Point(40, 24),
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
            _txtAd = AddHalfField(card, "Ad *", 24, y, 188, 50);
            _txtSoyad = AddHalfField(card, "Soyad *", 228, y, 188, 50);
            y += 58;

            _txtTc = AddFullField(card, "T.C. Kimlik No *", y, 11);
            y += 58;

            _txtEposta = AddFullField(card, "E-posta", y, 100);
            y += 58;

            _txtTelefon = AddFullField(card, "Telefon", y, 20);
            y += 58;

            var lblDogum = new LabelControl { Text = "Doğum Tarihi *", Location = new Point(24, y) };
            lblDogum.Appearance.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _dtDogum = new DateEdit
            {
                Location = new Point(24, y + 18),
                Size = new Size(188, 26),
                EditValue = new DateTime(2000, 1, 1)
            };
            _dtDogum.Properties.MaxValue = DateTime.Today;

            var lblCinsiyet = new LabelControl { Text = "Cinsiyet *", Location = new Point(228, y) };
            lblCinsiyet.Appearance.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _cmbCinsiyet = new ComboBoxEdit
            {
                Location = new Point(228, y + 18),
                Size = new Size(188, 26)
            };
            _cmbCinsiyet.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            _cmbCinsiyet.Properties.Items.AddRange(new object[] { "Kadın", "Erkek" });
            _cmbCinsiyet.SelectedIndex = 0;

            card.Controls.Add(lblDogum);
            card.Controls.Add(_dtDogum);
            card.Controls.Add(lblCinsiyet);
            card.Controls.Add(_cmbCinsiyet);
            y += 58;

            _txtBoy = AddHalfField(card, "Boy (cm)", 24, y, 188, 3);
            _txtKilo = AddHalfField(card, "Kilo (kg)", 228, y, 188, 3);
            y += 58;

            _txtSifre = AddHalfField(card, "Şifre *", 24, y, 188, 50, true);
            _txtSifreTekrar = AddHalfField(card, "Şifre Tekrar *", 228, y, 188, 50, true);
            y += 66;

            var btnKaydet = new SimpleButton
            {
                Text = "Kayıt Ol",
                Location = new Point(24, y),
                Size = new Size(276, 40)
            };
            UiTheme.StylePrimaryButton(btnKaydet);
            btnKaydet.Click += BtnKaydet_Click;

            var btnIptal = new SimpleButton
            {
                Text = "Vazgeç",
                Location = new Point(312, y),
                Size = new Size(104, 40)
            };
            UiTheme.StyleSecondaryButton(btnIptal);
            btnIptal.Click += (s, e) => Close();

            card.Controls.Add(btnKaydet);
            card.Controls.Add(btnIptal);

            leftHost.Controls.Add(card);
            Action centerCard = () =>
            {
                card.Location = new Point(
                    Math.Max(16, (leftHost.ClientSize.Width - card.Width) / 2),
                    Math.Max(16, (leftHost.ClientSize.Height - card.Height) / 2));
            };
            leftHost.Resize += (s, e) => centerCard();
            Load += (s, e) => centerCard();

            var rightHost = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            rightHost.Controls.Add(UiTheme.CreateLobbyPictureBox());

            split.Controls.Add(leftHost, 0, 0);
            split.Controls.Add(rightHost, 1, 0);
            Controls.Add(split);

            AcceptButton = btnKaydet;
        }

        private TextEdit AddFullField(Control parent, string label, int y, int maxLen)
        {
            var lbl = new LabelControl { Text = label, Location = new Point(24, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            var txt = new TextEdit { Location = new Point(24, y + 18), Size = new Size(392, 26) };
            txt.Properties.MaxLength = maxLen;
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        private TextEdit AddHalfField(Control parent, string label, int x, int y, int width, int maxLen, bool isPassword = false)
        {
            var lbl = new LabelControl { Text = label, Location = new Point(x, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            var txt = new TextEdit { Location = new Point(x, y + 18), Size = new Size(width, 26) };
            txt.Properties.MaxLength = maxLen;
            if (isPassword) txt.Properties.UseSystemPasswordChar = true;
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            string tc = _txtTc.Text.Trim();
            string ad = _txtAd.Text.Trim();
            string soyad = _txtSoyad.Text.Trim();
            string sifre = _txtSifre.Text;
            string sifreTekrar = _txtSifreTekrar.Text;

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

            if (sifre != sifreTekrar)
            {
                XtraMessageBox.Show("Parolalar eşleşmiyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? boy = int.TryParse(_txtBoy.Text.Trim(), out int b) ? b : (int?)null;
            int? kilo = int.TryParse(_txtKilo.Text.Trim(), out int k) ? k : (int?)null;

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
                    DogumTarihi = _dtDogum.DateTime,
                    Cinsiyet = _cmbCinsiyet.Text,
                    Boy = boy,
                    Kilo = kilo,
                    Telefon = _txtTelefon.Text.Trim(),
                    Eposta = _txtEposta.Text.Trim()
                };

                _repo.HastaKaydet(hasta, sifre);
                KayitliTc = tc;
                XtraMessageBox.Show("Kaydınız başarıyla oluşturuldu. Şimdi giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Kayıt sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

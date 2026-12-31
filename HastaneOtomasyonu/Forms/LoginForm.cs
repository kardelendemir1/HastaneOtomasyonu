using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HastaneOtomasyonu.Data;
using HastaneOtomasyonu.Helpers;
using HastaneOtomasyonu.Models;

namespace HastaneOtomasyonu.Forms
{
    public class LoginForm : XtraForm
    {
        private readonly RandevuRepository _repo;
        private readonly bool _doctorMode;
        private TextEdit _txtId;
        private TextEdit _txtSifre;
        private SimpleButton _btnGiris;

        public Hasta GirisYapanHasta { get; private set; }
        public Doktor GirisYapanDoktor { get; private set; }

        public LoginForm(RandevuRepository repo, bool doctorMode = false)
        {
            _repo = repo;
            _doctorMode = doctorMode;
            InitializeUi();
        }

        private void InitializeUi()
        {
            Text = _doctorMode ? "DEMİRMED - Doktor Girişi" : "DEMİRMED - Hasta Girişi";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(940, 560);
            MinimumSize = new Size(820, 500);
            BackColor = UiTheme.BgCream;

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

            var leftHost = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.BgCream };
            var card = new PanelControl
            {
                Size = new Size(390, 380),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
            };
            card.Appearance.BackColor = UiTheme.CardWhite;
            card.Appearance.BorderColor = UiTheme.BorderSand;
            card.Appearance.Options.UseBackColor = true;
            card.Appearance.Options.UseBorderColor = true;

            var lblTitle = new LabelControl
            {
                Text = _doctorMode ? "Doktor Girişi" : "Giriş Yap",
                Location = new Point(28, 28),
                Size = new Size(334, 34),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblTitle.Appearance.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.Appearance.ForeColor = UiTheme.Brown900;
            lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            var lblId = new LabelControl
            {
                Text = _doctorMode ? "Hekim Kodu" : "T.C. Kimlik No",
                Location = new Point(28, 84)
            };
            lblId.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblId.Appearance.ForeColor = UiTheme.Brown900;

            _txtId = new TextEdit
            {
                Location = new Point(28, 106),
                Size = new Size(334, 30)
            };
            _txtId.Properties.MaxLength = _doctorMode ? 20 : 11;
            _txtId.Properties.NullValuePrompt = _doctorMode ? "Örn: DR101" : "11 haneli T.C. Kimlik No";
            _txtId.Properties.Appearance.Font = new Font("Segoe UI", 10.5F);

            var lblSifre = new LabelControl
            {
                Text = "Şifre",
                Location = new Point(28, 150)
            };
            lblSifre.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSifre.Appearance.ForeColor = UiTheme.Brown900;

            _txtSifre = new TextEdit
            {
                Location = new Point(28, 172),
                Size = new Size(334, 30)
            };
            _txtSifre.Properties.UseSystemPasswordChar = true;
            _txtSifre.Properties.NullValuePrompt = "Şifrenizi giriniz";
            _txtSifre.Properties.Appearance.Font = new Font("Segoe UI", 10.5F);

            _btnGiris = new SimpleButton
            {
                Text = "Giriş Yap",
                Location = new Point(28, 224),
                Size = new Size(334, 40)
            };
            UiTheme.StylePrimaryButton(_btnGiris);
            _btnGiris.Click += BtnGiris_Click;

            var btnDemo = new SimpleButton
            {
                Text = _doctorMode ? "Demo Hekim (DR101)" : "Demo Hasta (11111111110)",
                Location = new Point(28, 276),
                Size = new Size(334, 32)
            };
            UiTheme.StyleSecondaryButton(btnDemo);
            btnDemo.Click += (s, e) =>
            {
                _txtId.Text = _doctorMode ? "DR101" : "11111111110";
                _txtSifre.Text = "123456";
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblId);
            card.Controls.Add(_txtId);
            card.Controls.Add(lblSifre);
            card.Controls.Add(_txtSifre);
            card.Controls.Add(_btnGiris);
            card.Controls.Add(btnDemo);

            if (!_doctorMode)
            {
                var btnKayit = new SimpleButton
                {
                    Text = "Hesabınız yok mu? Şimdi kayıt olun.",
                    Location = new Point(28, 322),
                    Size = new Size(334, 30),
                    ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
                };
                btnKayit.Appearance.BackColor = UiTheme.CardWhite;
                btnKayit.Appearance.ForeColor = UiTheme.Brown700;
                btnKayit.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
                btnKayit.Appearance.Options.UseBackColor = true;
                btnKayit.Appearance.Options.UseForeColor = true;
                btnKayit.Appearance.Options.UseFont = true;
                btnKayit.Click += BtnKayit_Click;
                card.Controls.Add(btnKayit);
            }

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

            AcceptButton = _btnGiris;
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            string id = _txtId.Text.Trim();
            string sifre = _txtSifre.Text;

            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(sifre))
            {
                XtraMessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_doctorMode)
                {
                    Doktor doktor = _repo.DoktorGirisYap(id, sifre);
                    if (doktor == null)
                    {
                        XtraMessageBox.Show("Hekim kodu veya şifre hatalı.", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    GirisYapanDoktor = doktor;
                }
                else
                {
                    if (!SecurityHelper.VerifyTcKimlikNo(id))
                    {
                        XtraMessageBox.Show("Lütfen geçerli 11 haneli bir T.C. Kimlik Numarası giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        _txtId.Focus();
                        return;
                    }

                    Hasta hasta = _repo.GirisYap(id, sifre);
                    if (hasta == null)
                    {
                        XtraMessageBox.Show("T.C. Kimlik Numarası veya şifre hatalı.", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    GirisYapanHasta = hasta;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veritabanı bağlantısı sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKayit_Click(object sender, EventArgs e)
        {
            using (var reg = new RegisterForm(_repo))
            {
                if (reg.ShowDialog(this) == DialogResult.OK)
                {
                    _txtId.Text = reg.KayitliTc;
                    _txtSifre.Text = string.Empty;
                    _txtSifre.Focus();
                }
            }
        }
    }
}

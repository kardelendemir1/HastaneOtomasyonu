using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HastaneOtomasyonu.Data;
using HastaneOtomasyonu.Helpers;
using HastaneOtomasyonu.Models;

namespace HastaneOtomasyonu.Forms
{
    public class DoctorForm : XtraForm
    {
        private readonly RandevuRepository _repo;
        private readonly Doktor _doktor;
        private DataGridView _grid;

        public DoctorForm(RandevuRepository repo, Doktor doktor)
        {
            _repo = repo;
            _doktor = doktor;
            InitializeUi();
            LoadAppointments();
        }

        private void InitializeUi()
        {
            Text = $"DEMİRMED Hekim Paneli | {_doktor.TamAd}";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1040, 620);
            MinimumSize = new Size(880, 520);
            BackColor = UiTheme.BgCream;

            var topBar = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 68,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            topBar.Appearance.BackColor = UiTheme.Brown800;
            topBar.Appearance.Options.UseBackColor = true;

            var lblBrand = new LabelControl
            {
                Text = $"DEMİRMED  ⚕   |   {_doktor.TamAd}",
                Location = new Point(24, 13),
                Size = new Size(560, 26),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblBrand.Appearance.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblBrand.Appearance.ForeColor = Color.White;

            var lblSub = new LabelControl
            {
                Text = $"{_doktor.HastaneAd} • {_doktor.PoliklinikAd}",
                Location = new Point(24, 41),
                Size = new Size(560, 18),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblSub.Appearance.Font = new Font("Segoe UI", 9.5F);
            lblSub.Appearance.ForeColor = Color.FromArgb(244, 236, 227);

            var btnCikis = new SimpleButton
            {
                Text = "Çıkış Yap",
                Size = new Size(106, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(ClientSize.Width - 130, 17)
            };
            UiTheme.StyleSecondaryButton(btnCikis);
            btnCikis.Click += (s, e) =>
            {
                DialogResult = DialogResult.Retry;
                Close();
            };

            topBar.Controls.Add(lblBrand);
            topBar.Controls.Add(lblSub);
            topBar.Controls.Add(btnCikis);

            var actions = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 56,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            actions.Appearance.BackColor = UiTheme.BgCream;
            actions.Appearance.Options.UseBackColor = true;

            var btnYenile = new SimpleButton { Text = "Listeyi Yenile", Location = new Point(20, 12), Size = new Size(130, 34) };
            UiTheme.StyleSecondaryButton(btnYenile);
            btnYenile.Click += (s, e) => LoadAppointments();

            var btnTamamla = new SimpleButton { Text = "Muayene Tamamlandı", Location = new Point(162, 12), Size = new Size(185, 34) };
            UiTheme.StylePrimaryButton(btnTamamla);
            btnTamamla.Click += BtnTamamla_Click;

            actions.Controls.Add(btnYenile);
            actions.Controls.Add(btnTamamla);

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };

            Controls.Add(_grid);
            Controls.Add(actions);
            Controls.Add(topBar);
            _grid.BringToFront();
        }

        private void LoadAppointments()
        {
            _grid.DataSource = _repo.DoktorRandevulariniGetir(_doktor.Id);
            string[] hidden = { "Id", "HastaId", "DoktorId", "Il", "DoktorTamAd", "OlusturmaTarihi" };
            foreach (var col in hidden)
            {
                if (_grid.Columns[col] != null) _grid.Columns[col].Visible = false;
            }
            if (_grid.Columns["HastaTamAd"] != null) _grid.Columns["HastaTamAd"].HeaderText = "Hasta Adı";
            if (_grid.Columns["HastaTc"] != null) _grid.Columns["HastaTc"].HeaderText = "T.C. Kimlik No";
            if (_grid.Columns["HastaneAd"] != null) _grid.Columns["HastaneAd"].HeaderText = "Hastane";
            if (_grid.Columns["PoliklinikAd"] != null) _grid.Columns["PoliklinikAd"].HeaderText = "Poliklinik";
            if (_grid.Columns["RandevuTarihi"] != null) _grid.Columns["RandevuTarihi"].HeaderText = "Tarih";
            if (_grid.Columns["RandevuSaati"] != null) _grid.Columns["RandevuSaati"].HeaderText = "Saat";
            if (_grid.Columns["Durum"] != null) _grid.Columns["Durum"].HeaderText = "Durum";
            if (_grid.Columns["Notlar"] != null) _grid.Columns["Notlar"].HeaderText = "Hasta Notu";
        }

        private void BtnTamamla_Click(object sender, EventArgs e)
        {
            var secili = _grid.CurrentRow?.DataBoundItem as RandevuDetay;
            if (secili == null || secili.Durum != "Aktif")
            {
                XtraMessageBox.Show("Lütfen aktif durumdaki bir randevu seçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _repo.DoktorRandevuTamamla(secili.Id, _doktor.Id);
            LoadAppointments();
            XtraMessageBox.Show("Randevu tamamlandı olarak işaretlendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace HastaneOtomasyonu.Helpers
{
    public static class UiTheme
    {
        public static readonly Color BgCream = Color.FromArgb(250, 247, 242);
        public static readonly Color CardWhite = Color.FromArgb(255, 253, 249);
        public static readonly Color Brown900 = Color.FromArgb(70, 43, 20);
        public static readonly Color Brown800 = Color.FromArgb(91, 58, 29);
        public static readonly Color Brown700 = Color.FromArgb(107, 66, 32);
        public static readonly Color Brown100 = Color.FromArgb(244, 236, 227);
        public static readonly Color BorderSand = Color.FromArgb(224, 212, 198);
        public static readonly Color TextDark = Color.FromArgb(43, 33, 24);
        public static readonly Color TextMuted = Color.FromArgb(112, 98, 86);
        public static readonly Color Crimson = Color.FromArgb(190, 30, 58);
        public static readonly Color Emerald = Color.FromArgb(21, 128, 61);
        public static readonly Color EmeraldBg = Color.FromArgb(220, 252, 231);

        [DllImport("gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
        private static extern bool DeleteObject(IntPtr hObject);

        public static void ApplyRoundedCorners(Control control, int radius = 18)
        {
            void UpdateRegion()
            {
                if (control.Width <= 0 || control.Height <= 0) return;
                IntPtr hRgn = CreateRoundRectRgn(0, 0, control.Width + 1, control.Height + 1, radius, radius);
                try
                {
                    control.Region = Region.FromHrgn(hRgn);
                }
                finally
                {
                    DeleteObject(hRgn);
                }
            }

            control.Resize -= (s, e) => UpdateRegion();
            control.Resize += (s, e) => UpdateRegion();
            UpdateRegion();
        }

        public static void StylePrimaryButton(SimpleButton btn, int radius = 20)
        {
            btn.ButtonStyle = BorderStyles.NoBorder;
            btn.Appearance.BackColor = Brown700;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.Cursor = Cursors.Hand;
            ApplyRoundedCorners(btn, radius);
        }

        public static void StyleSecondaryButton(SimpleButton btn, int radius = 18)
        {
            btn.ButtonStyle = BorderStyles.NoBorder;
            btn.Appearance.BackColor = Brown100;
            btn.Appearance.ForeColor = Brown900;
            btn.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.Cursor = Cursors.Hand;
            ApplyRoundedCorners(btn, radius);
        }

        public static void StyleDangerButton(SimpleButton btn, int radius = 18)
        {
            btn.ButtonStyle = BorderStyles.NoBorder;
            btn.Appearance.BackColor = Color.FromArgb(220, 38, 38);
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.Cursor = Cursors.Hand;
            ApplyRoundedCorners(btn, radius);
        }

        public static void StyleInput(BaseEdit edit, int radius = 12)
        {
            edit.Properties.BorderStyle = BorderStyles.Simple;
            edit.Properties.Appearance.BackColor = Color.White;
            edit.Properties.Appearance.ForeColor = TextDark;
            edit.Properties.Appearance.BorderColor = BorderSand;
            edit.Properties.Appearance.Font = new Font("Segoe UI", 10F);
            edit.Properties.Appearance.Options.UseBackColor = true;
            edit.Properties.Appearance.Options.UseForeColor = true;
            edit.Properties.Appearance.Options.UseBorderColor = true;
            edit.Properties.Appearance.Options.UseFont = true;
            edit.Properties.AppearanceFocused.BorderColor = Brown700;
            edit.Properties.AppearanceFocused.Options.UseBorderColor = true;
            ApplyRoundedCorners(edit, radius);
        }

        public static PictureBox CreateLobbyPictureBox()
        {
            var pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(232, 223, 211)
            };

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "lobby.jpg");
            if (File.Exists(path))
            {
                pic.Image = Image.FromFile(path);
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            return pic;
        }
    }
}

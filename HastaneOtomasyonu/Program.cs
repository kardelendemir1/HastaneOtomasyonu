using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HastaneOtomasyonu.Data;
using HastaneOtomasyonu.Forms;

namespace HastaneOtomasyonu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var repo = new RandevuRepository();
            try
            {
                repo.EnsureDatabaseInitialized();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "SQL Server / LocalDB veritabanı başlatılamadı.\n" +
                    "Lütfen App.config içindeki bağlantı dizesini kontrol edin veya Database\\HastaneRandevu.sql dosyasını çalıştırın.\n\nDetay: " + ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (var home = new HomeForm(repo))
                {
                    if (home.ShowDialog() != DialogResult.OK || home.GirisYapanHasta == null)
                        break;

                    using (var mainForm = new Form1(repo, home.GirisYapanHasta))
                    {
                        if (mainForm.ShowDialog() != DialogResult.Retry)
                            break;
                    }
                }
            }
        }
    }
}

using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.UI;
using System.Drawing;
using System.Windows.Forms;

namespace EtkinlikBiletOtomasyonu;

static class Program
{
    [STAThread]
    static void Main()
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        ApplicationConfiguration.Initialize();

        try
        {
            DevExpress.Skins.SkinManager.EnableFormSkins();
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpress.LookAndFeel.SkinStyle.Bezier, "Office Colorful");
            DevExpress.XtraEditors.WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10f);

            using (var context = new AppDbContext())
            {
                DbInitializer.Initialize(context);
            }

            Application.Run(new LoginForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString(), "Başlangıç Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

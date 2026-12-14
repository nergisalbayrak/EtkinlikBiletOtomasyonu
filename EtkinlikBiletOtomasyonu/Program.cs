using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.UI;
using EtkinlikBiletOtomasyonu.UI.Dialogs;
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
            try
            {
                DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpress.LookAndFeel.SkinStyle.WXI);
            }
            catch
            {
                DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpress.LookAndFeel.SkinStyle.Bezier);
            }
            DevExpress.XtraEditors.WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5f);

            using (var context = new AppDbContext())
            {
                DbInitializer.Initialize(context);
            }

            Application.Run(new LoginForm());
        }
        catch (Exception ex)
        {
            ModernMessageDialog.ShowError("Uygulama başlatılırken hata oluştu:\n" + ex.Message, "Başlangıç Hatası");
        }
    }
}
using EtkinlikBiletOtomasyonu.DataAccess;
using EtkinlikBiletOtomasyonu.UI;

namespace EtkinlikBiletOtomasyonu;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using (var context = new AppDbContext())
        {
            DbInitializer.Initialize(context);
        }

        Application.Run(new LoginForm());
    }
}

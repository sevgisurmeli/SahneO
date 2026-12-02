using SahneO.Controllers;
using SahneO.Data;
using SahneO.Services;
using SahneO.Views;

namespace SahneO;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Database.Initialize();
            Application.Run(new LoginView(new AuthController(new AuthService())));
        }
        catch (Exception ex)
        {
            MessageBox.Show("SahneO başlatılamadı. MySQL bağlantınızı ve appsettings.json ayarlarını kontrol edin.\n\n" + ex.Message,
                "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
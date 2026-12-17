using ApartmanAidat.Data;
using ApartmanAidat.Forms;

namespace ApartmanAidat;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // DPI ölçeklendirme farkındalığı - yüksek çözünürlüklü ekranlarda kırpılma sorununu önler
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        ApplicationConfiguration.Initialize();

        try
        {
            Database.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Veritabanı başlatılırken hata oluştu:\n\n{ex.Message}",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm());
    }
}

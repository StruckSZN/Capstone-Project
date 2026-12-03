using System;
using System.Windows.Forms;

using MealWise.Data;
using MealWise.Forms;

namespace MealWise;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            var settings = new AppSettings();
            var database = new DatabaseService(settings);

            Application.Run(new MainForm(database));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"The application could not start.\n\n{ex.Message}",
                "MealWise Startup Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}

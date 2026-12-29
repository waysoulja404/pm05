using System;
using System.Windows.Forms;
using PM05_v09.Data;
using PM05_v09.Forms;

namespace PM05_v09
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length == 1 && string.Equals(args[0], "--prototype", StringComparison.OrdinalIgnoreCase))
            {
                Application.Run(new MainDashboardPrototypeForm());
                return;
            }

            AppDomain.CurrentDomain.SetData("DataDirectory", AppDomain.CurrentDomain.BaseDirectory);

            try
            {
                DatabaseBootstrap.EnsureReady();
            }
            catch (Exception ex)
            {
                var details = DatabaseDiagnostics.FormatException(ex);
                var report = DatabaseDiagnostics.RunFullReportSafe();
                DatabaseDiagnostics.SaveReportToFile(report + Environment.NewLine + details);
                MessageBox.Show(
                    "Не удалось инициализировать базу данных.\n\n" + details +
                    "\n\nПодробный отчёт: bin\\Debug\\db-diagnostic.log",
                    "Ошибка БД",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new Form1());
        }
    }
}

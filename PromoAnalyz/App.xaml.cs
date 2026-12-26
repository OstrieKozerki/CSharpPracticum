using System.Windows;

namespace PromoAnalyz
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            DispatcherUnhandledException += (s, ex) =>
            {
                MessageBox.Show(ex.Exception.ToString(), "Ошибка приложения");
                ex.Handled = true;
            };

            var main = new MainWindow();
            MainWindow = main;
            main.Show();
        }
    }
}
using System.Windows;

namespace WpfApp1
{
    public partial class App : Application
    {
        public App()
        {
            DispatcherUnhandledException += (sender, e) =>
            {
                MessageBox.Show(e.Exception.ToString(), "Ошибка приложения");
                e.Handled = true;
            };
        }
    }
}

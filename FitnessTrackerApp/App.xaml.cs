using System.Windows;

namespace FitnessTrackerApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Открываем окно авторизации/регистрации
            var login = new Views.LoginWindow();
            login.Show();
        }
    }
}

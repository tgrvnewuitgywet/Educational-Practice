using System.Windows;
using Microsoft.EntityFrameworkCore;
using WpfApp1.model;

namespace WpfApp1;

public partial class LoginWindow : Window
{
    private User user;

    public LoginWindow()
    {
        InitializeComponent();
        LogoImage.Source = ResourceImages.Load("/Resources/logo.png");
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginBox.Text.Trim();
        string password = PasswordBox.Password;

        if (login.Length == 0 || password.Length == 0)
        {
            MessageBox.Show("Заполните логин и пароль");
            return;
        }

        using var db = new AppDbContext();
        user = db.Users.Include(u => u.IdRoleNavigation).FirstOrDefault(u => u.Login == login && u.Password == password);

        if (user == null)
        {
            MessageBox.Show("Неверный логин или пароль");
            PasswordBox.Clear();
            return;
        }

        OpenMainWindow();
    }

    private void Guest_Click(object sender, RoutedEventArgs e)
    {
        OpenMainWindow();
    }

    private void OpenMainWindow()
    {
        var main = new MainWindow(user);
        main.Show();
        Close();
    }
}

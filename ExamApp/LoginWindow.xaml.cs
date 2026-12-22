using System.Windows;
using Entities;
using System.Linq;

namespace ExamApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow() => InitializeComponent();

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login    = txtLogin.Text.Trim();
            string password = txtPassword.Password;   // НЕ dependency property -> читаем в коде

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtError.Text = "Введите логин и пароль";
                return;
            }

            // ВСЯ работа с БД — через App.Context (формула препода). LINQ параметризует сам.
            User found = App.Context.Users
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (found != null)
            {
                App.CurrentUser = found;               // пункт 3: «текущий пользователь»
                new MainWindow().Show();               // СНАЧАЛА главное, ПОТОМ закрыть вход
                Close();
            }
            else
            {
                txtError.Text = "Неверный логин или пароль";
            }
        }
    }
}
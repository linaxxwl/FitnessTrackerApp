using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FitnessTrackerApp.Models;

namespace FitnessTrackerApp.Views
{
    public partial class LoginWindow : Window
    {
        private readonly FitnessTrackerContext _context;

        public LoginWindow()
        {
            InitializeComponent();
            _context = new FitnessTrackerContext();
            _context.Database.EnsureCreated();
        }

        // ВХОД

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login    = LoginBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var account = _context.Accounts
                .FirstOrDefault(a => a.Login == login && a.Password == password);

            if (account == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка входа",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (account.Role == "Admin")
            {
                // Администратор — открываем полный MainWindow
                var adminWindow = new MainWindow(account);
                adminWindow.Show();
            }
            else
            {
                // Обычный пользователь — открываем UserWindow
                var userWindow = new Views.UserWindow(account);
                userWindow.Show();
            }

            Close();
        }
        
        // РЕГИСТРАЦИЯ 

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string login    = RegisterLoginBox.Text.Trim();
            string password = RegisterPasswordBox.Password.Trim();
            string fullName = RegisterNameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Введите ФИО", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_context.Accounts.Any(a => a.Login == login))
            {
                MessageBox.Show("Такой логин уже занят. Выберите другой.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Создаём запись User и Account одновременно
            var newUser = new User
            {
                FullName  = fullName,
                BirthDate = DateTime.Today,
                WeightKg  = 0,
                HeightCm  = 0
            };

            _context.Users.Add(newUser);
            _context.SaveChanges(); // получаем UserId

            var newAccount = new Account
            {
                Login    = login,
                Password = password,
                Role     = "User",
                FullName = fullName,
                UserId   = newUser.UserId
            };

            _context.Accounts.Add(newAccount);
            _context.SaveChanges();

            MessageBox.Show(
                $"Регистрация выполнена!\nВаш логин: {login}\n\nТеперь вы можете войти.",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            // Сброс полей
            RegisterLoginBox.Clear();
            RegisterPasswordBox.Clear();
            RegisterNameBox.Clear();

            // Переключаем на вкладку входа
            MainTabControl.SelectedIndex = 0;
            LoginBox.Text = login;
        }

        // ВАЛИДАТОРЫ

        private void LoginOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[a-zA-Z0-9]+$");
        }

        private void LettersOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁa-zA-Z\s-]+$");
        }

        private void LoginPaste(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (!Regex.IsMatch(text, @"^[a-zA-Z0-9]+$"))
                    e.CancelCommand();
            }
            else
            {
                e.CancelCommand();
            }
        }
    }
}

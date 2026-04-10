using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace unik
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = txtLogin.Text.Trim();
                string password = txtPassword.Password.Trim();

                if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                {
                    txtError.Text = "Введите логин и пароль.";
                    return;
                }

                using (unikDbEntities db = new unikDbEntities())
                {
                    bool userExists = db.users.Any(u => u.username == login && u.password == password);

                    if (userExists)
                    {
                        MainWindow mainWindow = new MainWindow();
                        mainWindow.Show();
                        Close();
                    }
                    else
                    {
                        txtError.Text = "Неверный логин или пароль.";
                    }
                }
            }
            catch (Exception ex)
            {
                txtError.Text = "Ошибка подключения: " + ex.Message;
            }
        }
    }
}

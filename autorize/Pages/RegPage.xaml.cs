using autorize.Application_Data;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using autorize.Pages;

namespace autorize.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
        }

        private void BtnReg_Click(object sender, RoutedEventArgs e)
        {
            if (Appdata.db.User.Count(x => x.Login == TxbLogin.Text)>0)
            {
                MessageBox.Show("Есть у нас уже такой!", "Уведомление",MessageBoxButton.OK,MessageBoxImage.Information);
                return;
            }
            try
            {
                User userObj = new User()
                {
                    Login = TxbLogin.Text,
                    Name = TxbName.Text,
                    Password = TxbPassword.Text,
                    Idrole = 2

                };
                Appdata.db.User.Add(userObj);
                Appdata.db.SaveChanges();
                MessageBox.Show("Новый приколист добавлен!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch
            {
                MessageBox.Show("Облом, ошибка вышла", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            /*NavigationService.Navigate(new SignInPage());*/
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void PsbPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (PsbPassword.Password != TxbPassword.Text)
            {
                Regbtn.IsEnabled = false;
                PsbPassword.Background = Brushes.LightCoral;
                PsbPassword.BorderBrush = Brushes.Red;
            }
            else
            {
                Regbtn.IsEnabled = true;
                PsbPassword.Background = Brushes.LightGreen;
                PsbPassword.BorderBrush = Brushes.Green;
            }
        }
    }
}

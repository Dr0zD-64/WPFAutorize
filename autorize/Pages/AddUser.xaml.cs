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

namespace autorize.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddUser.xaml
    /// </summary>
    public partial class AddUser : Page
    {
        public AddUser()
        {
            InitializeComponent();
            cobRole.ItemsSource = Appdata.db.Role.ToList(); 
        }

        private void BtnReg_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TxbLogin.Text))
            {
                MessageBox.Show("Введи Логин!","Уведомление",MessageBoxButton.OK,MessageBoxImage.Information);
                return;
            }
            if (string.IsNullOrEmpty(TxbPassword.Text))
            {
                MessageBox.Show("Введи Пароль!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (string.IsNullOrEmpty(TxbName.Text))
            {
                MessageBox.Show("Введи Имя!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var CurrentRole = cobRole.SelectedItem as Role;
            if (CurrentRole == null)
            {
                MessageBox.Show("Выберите Роль!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            try
            {
                User userObj = new User()
                {
                    Login = TxbLogin.Text,
                    Name = TxbName.Text,
                    Password = TxbPassword.Text,
                    Idrole = CurrentRole.Id
                };
                Appdata.db.User.Add(userObj);
                Appdata.db.SaveChanges();
                MessageBox.Show("Новый приколист добавлен!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch
            {
                MessageBox.Show("Ошибочка вышла", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
    }
}

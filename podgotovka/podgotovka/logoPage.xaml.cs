using podgotovka.Classes;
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

namespace podgotovka
{
    /// <summary>
    /// Логика взаимодействия для logoPage.xaml
    /// </summary>
    public partial class logoPage : Page
    {
        public logoPage()
        {
            InitializeComponent();
        }

        private void btn_vxod_Click(object sender, RoutedEventArgs e)
        {
            auth(login.Text,password.Text);
        }

        private void btn_vxod_Click_1(object sender, RoutedEventArgs e)
        {
            auth("Гость", "Гость");
        }
        
        private void auth(string login, string password)
        {

            user currentUser = User.getUser(login, password);
            if (currentUser == null)
            {
                MessageBox.Show("Данные введины не правильно","Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {

                MessageBox.Show("Добро пожаловать "+ currentUser.login , "Добро пожаловать" , MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new tovar(currentUser));
                Application.Current.MainWindow.Title = "ООО обувь товары"; 
            }
        }
    }
}

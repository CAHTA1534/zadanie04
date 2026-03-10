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
    /// Логика взаимодействия для tovar.xaml
    /// </summary>
    public partial class tovar : Page
    {
        public tovar(user currentUser)
        {
            InitializeComponent();
            lbl_log.Content = currentUser.login;
        }

        private void btn_nazad_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new logoPage());
            Application.Current.MainWindow.Title = "ООО обувь Авторизация";
        }
    }
}

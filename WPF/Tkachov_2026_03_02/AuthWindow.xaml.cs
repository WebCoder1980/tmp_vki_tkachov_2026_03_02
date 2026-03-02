using Microsoft.EntityFrameworkCore;
using Tkachov_2026_03_02.AppWindow;
using Tkachov_2026_03_02.Model;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Tkachov_2026_03_02
{
    /// <summary>
    /// Interaction logic for AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        private readonly Tkachov20260302Context Db;
        public AuthWindow()
        {
            InitializeComponent();

            Db = Tkachov20260302Context.GetInstance();
        }

        private void LoginB_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTB.Text) || string.IsNullOrWhiteSpace(PasswordPB.Password)) {
                MessageBox.Show("Не все поля заполнены");
                return;
            }

            AppUser? user = Db.AppUsers
                .Include(i => i.AppRole)
                .FirstOrDefault(i => i.Login == LoginTB.Text && i.Password == PasswordPB.Password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            var window = new BuildingProductsWindow(user);
            window.ShowDialog();
        }

        private void LoginGuestB_Click(object sender, RoutedEventArgs e)
        {
            var window = new BuildingProductsWindow();
            window.ShowDialog();
        }
    }
}
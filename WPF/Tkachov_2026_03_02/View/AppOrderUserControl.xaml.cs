using Tkachov_2026_03_02.Model;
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

namespace Tkachov_2026_03_02.View
{
    /// <summary>
    /// Логика взаимодействия для AppOrderUserControl.xaml
    /// </summary>
    public partial class AppOrderUserControl : UserControl
    {
        public AppOrderUserControl(AppUser appUser, OrderProduct orderProduct)
        {
            InitializeComponent();

            AppUser = appUser;
            AppOrderProduct = orderProduct;
        }

        public AppUser AppUser { get; set; }
        public OrderProduct AppOrderProduct { get; set; }
    }
}

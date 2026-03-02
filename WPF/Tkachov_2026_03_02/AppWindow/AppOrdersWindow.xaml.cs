using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Tkachov_2026_03_02.Model;
using Tkachov_2026_03_02.View;

namespace Tkachov_2026_03_02.AppWindow
{
    /// <summary>
    /// Логика взаимодействия для AppOrdersWindow.xaml
    /// </summary>
    public partial class AppOrdersWindow : Window
    {
        private Tkachov20260302Context Db { get; set; }
        public AppOrdersWindow()
        {
            InitializeComponent();

            Db = Tkachov20260302Context.GetInstance();

            Refresh();
        }

        private void Refresh()
        {
            List<AppOrder> orders = Db.AppOrders
                .Include(i => i.Client)
                .Include(i => i.OrderProducts)
                .OrderBy(i => i.Client.FullName)
                .ToList();

            ObservableCollection<AppOrderUserControl> ordersDataSource = new ObservableCollection<AppOrderUserControl>();

            foreach (AppOrder order in orders)
            {
                foreach (OrderProduct product in order.OrderProducts)
                {
                    ordersDataSource.Add(new AppOrderUserControl(
                        order.Client,
                        product
                    ));
                }
            }

            ItemsLB.ItemsSource = ordersDataSource;
        }
    }
}

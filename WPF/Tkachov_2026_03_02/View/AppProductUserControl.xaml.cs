using Microsoft.Data.SqlClient;
using Tkachov_2026_03_02.AppWindow;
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
    /// Логика взаимодействия для AppProductUserControl.xaml
    /// </summary>
    public partial class AppProductUserControl : UserControl
    {
        public string Article { get; set; }

        public string ProductName { get; set; }

        public double Cost { get; set; }

        public double MaxDiscount { get; set; }

        public string Manufacturer { get; set; }

        public string Supplier { get; set; }

        public string Category { get; set; }

        public double CurrentDiscount { get; set; }

        public int StockQuantity { get; set; }

        public string Description { get; set; }

        public string? Image { get; set; }
        public string ImageFullPath { get; set; }

        private BuildingProductsWindow ParentWindow { get; set; }

        public AppProductUserControl(AppProduct model, BuildingProductsWindow parentWindow)
        {
            InitializeComponent();

            Article = model.Article;
            ProductName = model.Name;
            Cost = model.Cost;
            MaxDiscount = model.MaxDiscount;
            Manufacturer = model.Manufacturer.Name;
            Supplier = model.Supplier.Name;
            Category = model.Category.Name;
            CurrentDiscount = model.CurrentDiscount;
            StockQuantity = model.StockQuantity;
            Description = model.Description;

            Image = model.Image;
            if (Image == null)
            {
                Image = "picture.png";
            }
            ImageFullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", Image);

            ParentWindow = parentWindow;

            Refresh();
        }

        public void Refresh()
        {
            if (StockQuantity == 0)
            {
                GridUC.Background = GetBrush("#808080");
            }
            else if (CurrentDiscount >= 10)
            {
                DiscountTB.Foreground = new SolidColorBrush(Colors.DarkGreen);
                GridUC.Background = GetBrush("#498C51");

                OldCostR.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                OldCostR.TextDecorations = TextDecorations.Strikethrough;

                NewCostR.Text = double.Round((100 - CurrentDiscount) * Cost / 100, 2).ToString();
            }
        }

        private SolidColorBrush GetBrush(string rgb) => new SolidColorBrush((Color)ColorConverter.ConvertFromString(rgb));

        private void UpdateB_Click(object sender, RoutedEventArgs e)
        {
            ParentWindow.UpdateItem(this);
        }

        private void DeleteB_Click(object sender, RoutedEventArgs e)
        {
            ParentWindow.DeleteItem(this);
        }

        public void HideForRole(string role)
        {
            switch (role)
            {
                case "Гость":
                case "Клиент":
                case "Менеджер":
                    UpdateB.Visibility = DeleteB.Visibility = Visibility.Hidden;
                    break;
                case "Администратор":

                    break;
            }
        }
    }
}

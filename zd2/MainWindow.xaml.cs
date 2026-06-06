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

namespace zd2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Shop myShop;
        public MainWindow()
        {
            InitializeComponent();
            myShop = new Shop();
            //Начальное наполнение
            myShop.CreateProduct("Кола", 85, 200);
            myShop.CreateProduct("Сок Добрый", 100, 50);
            myShop.CreateProduct("Хлеб", 45, 30);
            myShop.CreateProduct("Молоко", 80, 20);
            ShowProducts();
            ShowProfit();
        }
        private void ShowProducts()
        {
            LstProducts.Items.Clear();
            List<string> items = myShop.GetProductList();
            foreach (string item in items)
            {
                LstProducts.Items.Add(item);
            }
        }
        //Показать прибыль
        private void ShowProfit()
        {
            LblProfit.Text = myShop.GetProfitString();
        }
        //Добавить товар
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = TxtName.Text.Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Введите название", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!decimal.TryParse(TxtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Введите цену числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!int.TryParse(TxtCount.Text, out int count))
                {
                    MessageBox.Show("Введите количество целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                myShop.CreateProduct(name, price, count);
                ShowProducts();
                ShowProfit();
                TxtName.Text = "";
                TxtPrice.Text = "";
                TxtCount.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Исключение", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        //Обновить список
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            ShowProducts();
            ShowProfit();
        }
        //Продать товар
        private void BtnSell_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = TxtSellName.Text.Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Введите название товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                int count = 1;
                if (!string.IsNullOrWhiteSpace(TxtSellCount.Text))
                {
                    if (!int.TryParse(TxtSellCount.Text, out count))
                    {
                        MessageBox.Show("Введите количество целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                myShop.Sell(name, count);
                ShowProducts();
                ShowProfit();
                TxtSellName.Text = "";
                TxtSellCount.Text = "1";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Исключение", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //Меню выход
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        //Меню добавить товар
        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            BtnAdd_Click(sender, e);
        }

        //Меню обновить
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            BtnRefresh_Click(sender, e);
        }

        //Меню продать
        private void SellProduct_Click(object sender, RoutedEventArgs e)
        {
            BtnSell_Click(sender, e);
        }
    }
}

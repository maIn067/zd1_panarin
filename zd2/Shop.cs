using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace zd2
{
    //Класс Магазин
    public class Shop
    {
        private List<Product> products;  //список товаров
        private List<int> counts;        //список количеств
        private decimal profit;          //прибыль

        public Shop()
        {
            products = new List<Product>();
            counts = new List<int>();
            profit = 0;
        }

        //Создать и добавить товар
        public void CreateProduct(string name, decimal price, int count)
        {
            if (count <= 0)
            {
                MessageBox.Show("Количество должно быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Product newProduct = new Product(name, price);
            products.Add(newProduct);
            counts.Add(count);
        }

        //Получить список для отображения
        public List<string> GetProductList()
        {
            List<string> result = new List<string>();
            if (products.Count == 0)
            {
                result.Add("Товаров нет");
                return result;
            }

            for (int i = 0; i < products.Count; i++)
            {
                result.Add($"{products[i].GetInfo()} | Количество: {counts[i]}");
            }
            return result;
        }

        //Найти товар по имени (возвращает индекс, -1 если не найден)
        private int FindIndexByName(string name)
        {
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Name == name)
                {
                    return i;
                }
            }
            return -1;
        }

        //Продать товар
        public void Sell(string productName, int count)
        {
            if (count <= 0)
            {
                MessageBox.Show("Количество для продажи должно быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int index = FindIndexByName(productName);
            if (index == -1)
            {
                MessageBox.Show($"Товар '{productName}' не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (counts[index] < count)
            {
                MessageBox.Show($"Не хватает товара. В наличии: {counts[index]} шт.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            counts[index] -= count;
            decimal saleAmount = products[index].Price * count;
            profit += saleAmount;
            MessageBox.Show($"Продано {count} шт. '{productName}' на сумму {saleAmount} руб.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            //Если товар закончился, удаляем его из списка
            if (counts[index] == 0)
            {
                products.RemoveAt(index);
                counts.RemoveAt(index);
            }
        }

        //Перегрузка Sell Принимает объект Product
        public void Sell(Product product, int count)
        {
            if (count <= 0)
            {
                MessageBox.Show("Количество для продажи должно быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            int index = products.IndexOf(product);
            if (index == -1)
            {
                MessageBox.Show($"Товар '{product.Name}' не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (counts[index] < count)
            {
                MessageBox.Show($"Не хватает товара. В наличии: {counts[index]} шт.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            counts[index] -= count;
            decimal saleAmount = products[index].Price * count;
            profit += saleAmount;
            MessageBox.Show($"Продано {count} шт. '{product.Name}' на сумму {saleAmount} руб.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            //Если товар закончился, удаляем его из списка
            if (counts[index] == 0)
            {
                products.RemoveAt(index);
                counts.RemoveAt(index);
            }
        }

        //Получить прибыль
        public decimal GetProfit()
        {
            return profit;
        }

        //Строка с прибылью для вывода
        public string GetProfitString()
        {
            return $"Общая выручка: {profit} руб.";
        }
    }
}


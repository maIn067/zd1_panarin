using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2
{
    //Класс, представляющий товар
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        //Конструктор с проверкой имени и цены
        public Product(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Name = "Неизвестный товар";
            }
            else
            {
                Name = name;
            }
            if (price <= 0)
            {
                Price = 1;
            }
            else
            {
                Price = price;
            }
        }

        public string GetInfo()
        {
            return $"{Name} - {Price:F2}";
        }
    }
}

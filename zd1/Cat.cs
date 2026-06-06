using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd1
{
    class Cat
    {
        private string name;

        //Поле для веса
        private double weight;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                bool OnlyLetters = true;
                foreach (var ch in value)
                {
                    if (!char.IsLetter(ch))
                    {
                        OnlyLetters = false;
                    }
                }
                if (OnlyLetters)
                {
                    name = value;
                }
                else
                {
                    Console.WriteLine($"{value} - неправильное имя!!!");
                }
            }
        }
        //Свойство вес с проверкой
        public double Weight
        {
            get
            {
                return weight;
            }

            set
            {
                if (value > 0 && value < 30)
                {
                    weight = value;
                }
                else
                {
                    Console.WriteLine($"{value} - неправильный вес. Вес должен быть положительным. Вес кота не изменен.");
                    if (weight <= 0)
                    {
                        weight = 1.0;
                    }
                }
            }
        }
        //Измененный конструктор (добавлен вес)
        public Cat(string CatName, double CatWeight)
        {
            name = CatName;
            Weight = CatWeight;
        }

        public void Meow()
        {
            Console.WriteLine($"{name} (вес: {weight} кг): МЯЯЯЯУ!!!!!");
        }

        public void SetCatName(string CatName)
        {
            bool OnlyLetters = true;

            foreach(var ch in CatName)
            {
                if (!char.IsLetter(ch))
                {
                    OnlyLetters = false;
                }
            }

            if (OnlyLetters)
            {
                name = CatName;
            }
            else
            {
                Console.WriteLine($"{CatName} - Неправильное имя!!!");
            }
        }
    }
}

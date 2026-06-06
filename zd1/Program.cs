using zd1;

/*Cat murzik = new Cat("Мурзик");
Cat barsik = new Cat("Барсик");
murzik.Meow();
barsik.Meow();
barsik.Name = "Барсик";
barsik.Meow();
barsik.Name = "1234";
barsik.Meow();*/

int CatsCount = 0;
bool validCount = false;
while (!validCount)
{
    try
    {
        Console.WriteLine("Введите количество котов: ");
        string input = Console.ReadLine();
        CatsCount = int.Parse(input);
        if (CatsCount > 0)
        {
            validCount = true;
        }
        else
        {
            Console.WriteLine("Количество котов должно быть положительным числом");
        }
    }catch(Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}

List<Cat> cats = new List<Cat>();
for (int i = 1; i <= CatsCount; i++)
{
    Console.WriteLine($"Кот №{i}:");
    string CatName = "";
    double CatWeight = 0;
    //Ввод имени
    bool nameOk = false;
    while (!nameOk)
    {
        try
        {
            Console.WriteLine("Введите имя кота: ");
            string inputName = Console.ReadLine();
            if (string.IsNullOrEmpty(inputName))
            {
                Console.WriteLine("Имя не может быть пустым");
                continue;
            }
            bool OnlyLetters = true;
            foreach(char ch in inputName)
            {
                if (!char.IsLetter(ch))
                {
                    OnlyLetters = false;
                    break;
                }
            }
            if (OnlyLetters)
            {
                CatName = inputName;
                nameOk = true;
            }
            else
            {
                Console.WriteLine("Имя должно содержать только буквы.");
            }
        }catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при вводе имени: {ex.Message}");
        }
    }
    //Ввод веса
    bool weightOk = false;
    while (!weightOk)
    {
        try
        {
            Console.WriteLine("Введите вес кота: ");
            string inputWeight = Console.ReadLine();
            CatWeight = double.Parse(inputWeight);
            if (CatWeight > 0)
            {
                weightOk = true;
            }
            else
            {
                Console.WriteLine("Вес должен быть больше 0");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Принимается только число (целое или дробное)");
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
    Cat newCat = new Cat(CatName, CatWeight);
    cats.Add(newCat);
}
Console.WriteLine("Результат: ");
foreach(Cat cat in cats)
{
    cat.Meow();
}
Console.ReadLine();
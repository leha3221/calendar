using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Календарь мая");
        Console.WriteLine("=============");
        int startDay;
        while (true)
        {
            Console.Write("Введите день недели начала месяца (1-пн, 2-вт, 3-ср, 4-чт, 5-пт, 6-сб, 7-вс): ");
            string input = Console.ReadLine();
            
            if (int.TryParse(input, out startDay) && startDay >= 1 && startDay <= 7)
            {
                break;
            }
            Console.WriteLine("Ошибка! Введите число от 1 до 7");
        }
        int day;
        while (true)
        {
            Console.Write("Введите день месяца (1-31): ");
            string input = Console.ReadLine();
            
            if (int.TryParse(input, out day) && day >= 1 && day <= 31)
            {
                break;
            }
            Console.WriteLine("Ошибка! Введите число от 1 до 31");
        }
        Console.WriteLine("---Проверяем выходной ли день ---");
        int dayOfWeek = (startDay - 1 + day - 1) % 7 + 1;
        if (dayOfWeek == 6 || dayOfWeek == 7)
        {
            Console.WriteLine("Выходной день (выходные)");
        }
        else if (day >= 1 && day <= 5)
        {
            Console.WriteLine("Выходной день (праздник 1-5 мая)");
        }
        else if (day >= 8 && day <= 10)
        {
            Console.WriteLine("Выходной день (праздник 8-10 мая)");
        }
        else
        {
            Console.WriteLine("Рабочий день");
        }
    }
}
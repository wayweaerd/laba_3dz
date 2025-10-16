using System;

internal class Program
{
    static void Main(string[] args)
    {
        ////задание 1
        //TrafficLight l = TrafficLight.Red;
        //Console.WriteLine(l);

        ////задание 2
        //OrderStatus stat = OrderStatus.New;
        //switch (stat)
        //{
        //    case OrderStatus.New:
        //    case OrderStatus.Processing:
        //        Console.WriteLine("Вы можете отменить заказ.");
        //        break;
        //    default:
        //        Console.WriteLine("Заказ не может быть отменен.");
        //        break;
        //}
        ////задание 3
        //for (int i = 10; i > 0; i--)
        //{
        //    Console.WriteLine(i);
        //}
        ////задание 4
        //for (int i = 1; i <= 10; i++)
        //{
        //    Console.WriteLine($"{5} * {i} = {5 * i}");
        //}
        ////задание 5
        //for (int i = 1; i <= 10; i++)
        //{
        //    Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
        //}
        ////задание 6
        //Console.Write("Введите число: ");
        //int digit = int.Parse(Console.ReadLine());
        //for (int i = 1; i <= digit; i++)
        //{
        //    Console.WriteLine($"Квалрат числа {i} равен {i * i}");
        //}
        ////задание 7
        //Console.Write("Ваше предложение: ");
        //string s = Console.ReadLine();
        //Console.Write("Введите число повторений: ");
        //int d1 = int.Parse(Console.ReadLine());
        //for (int i = 1; i <= d1; i++)
        //{
        //    Console.WriteLine(s);
        //}
        ////задание 8
        //Boolean pr = true;
        //for (int i = 1; i <= 10; i++)
        //{
        //    Console.Write("Введите число: ");
        //    int dg = int.Parse(Console.ReadLine());
        //    if (dg % 2 != 0)
        //    {
        //        pr = false;
        //    }
        //}
        //if (pr)
        //{
        //    Console.WriteLine("YES");
        //}
        //else
        //{
        //    Console.WriteLine("NO");
        //}
        //задание 9
        Console.WriteLine("Добро пожаловать на стрельбище!");
        Console.WriteLine("Введите 'стоп', чтобы завершить стрельбу.");
        string shoot = "";
        int c = 0;
        while (shoot == "")
        {
            Console.Write("Нажмите Enter для выстрела: ");
            shoot = Console.ReadLine();
            Console.WriteLine("Выстрел завершен");
            c += 1;

        }
        Console.WriteLine("Стрельба завершена");
        Console.WriteLine($"Израсходавано боеприпасов: {c}");
    }
}

enum TrafficLight
{
    Red,
    Yellow,
    Green
};

enum OrderStatus
{
    New,
    Processing,
    Shipped,
    Delivered
};
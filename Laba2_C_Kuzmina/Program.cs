namespace Laba2_C_Kuzmina
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //double a = 10;
            //double b = 3;
            //double c = a / b;
            //Console.WriteLine($"Переменная c= {c}");
            //double x = 10 / 3;
            //Console.WriteLine($"Переменная x={x}" );

            //int x1 = 4;
            //int y1 = ++x1;
            //Console.WriteLine($"x1={x1}, y1={y1}");
            //int x2 = 4;
            //int y2 = x2++;
            //Console.WriteLine($"x2={x2}, y2={y2}");

            //int x = 1;
            //Console.WriteLine(x++ + ++x);

            //double a = 0.1;
            //double b = 0.2;
            //double c = a + b;
            //double d = 0.2;
            //Console.WriteLine(c == d);
            //decimal x = 0.1m;
            //decimal y = 0.2m;
            //decimal z = x + y;
            //decimal e = 0.3m;
            //Console.WriteLine(z == e);

            //int a = 10;
            //byte b = (byte)(a + 30);
            //Console.WriteLine(b);
            //ushort a = 4;
            //byte= (byte)a;

            //double number = 1234.56789;
            //Console.WriteLine("{0:F2}", number);
            //Console.WriteLine("{0:C}", number);

            //Console.WriteLine("Введите целое число: ");
            //string? input = Console.ReadLine();
            //int number = Convert.ToInt32(input);
            //if (number > 0)
            //{
            //    Console.WriteLine("Число положительное");
            //}
            //else if(number < 0)
            //{
            //    Console.WriteLine("Число отрицательное");
            //}
            //else
            //{
            //    Console.WriteLine("Это ноль");
            //}

            //int x = 3;
            //int y = 2;
            //int z = x < y ? (x + y) : (x - y);
            //Console.WriteLine(z);

            //string game = Console.ReadLine().ToLower();
            //switch (game)
            //{
            //    case "Dota 2":
            //        Console.WriteLine("Ваша игра - Dota 2");
            //        break;
            //    case "CS":
            //        Console.WriteLine("Ваша игра - CS");
            //        break;
            //    case "Minecraft":
            //        Console.WriteLine("Ваша игра - Minecraft");
            //        goto case "Dota 2";
            //    default:
            //        Console.WriteLine("Игра не найдена");
            //        break;
            //}

            //string name = "Minecraft";
            //switch (game)
            //{
            //    case "Dota 2":
            //        Console.WriteLine("Ваша игра - Dota 2");
            //        break;
            //    case "CS":
            //        Console.WriteLine("Ваша игра - Counter-Strike")ж
            //        break;
            //    case "Minecraft":
            //        Console.WriteLine("Ваша игра - Minecraft");
            //        goto case "Dota 2";
            //    default:
            //        Console.WriteLine("Игра не найдена");
            //        break;

            //}
            string game = Console.ReadLine().ToLower();
            Console.WriteLine(game switch
            {
                "dota 2" => "Ваша игра - Dota 2",
                "cs" => "Ваша игра - Cpunter-Strike",
                "minecraft" => "Ваша игра - Minecraft",
                _ => "Игра не найдена"
            });
            Console.ReadLine();
        }
    }
}

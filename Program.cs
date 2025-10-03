//for (int i = 1; i <10; i++)
//{
//    Console.WriteLine(i);
//}
//int i = 1;
//for(; ; )
//{
//    Console.WriteLine($"i ={i}");
//    i++;
//}
//for (int i = 1, j = 1; i < 10; i++, j++)
//    Console.WriteLine($"{i * j}");
//int sum = 0;
//for (int i = 1; i <=10; i++)
//{
//    sum += i;
//}
//Console.WriteLine(sum);
//int i = 10;
//do
//{
//    Console.WriteLine(i);
//    i--;
//}
//while (i > 0);
//int i = 10;
//while (i > 0)
//{
//    Console.WriteLine(i);
//    i--;
//}
//int i = -1;
//do
//{
//    Console.WriteLine(i);
//    i--;
//}
//while (i > 0);
//int j = -1;
//while(j > 0)
//{
//    Console.WriteLine(j);
//    j--;
//}
//foreach (char i in "hello word") ;
//{
//    Console.WriteLine(i);
//}
//for (int i =0; i<9; i++)
//{
//    if (i == 5)
//        break;
//    Console.WriteLine(i);
//}
//for (int i = 1; i<10; i++)
//{
//    for (int j = 1; j < 10; j++)
//    {
//        Console.WriteLine($"{i * j} \t");
//    }
//    Console.WriteLine();
//}
//string? input;
//Console.WriteLine("добро пожаловать в эхо-чат! напиши что-нибудь (или 'выход' для завершения'):");
//while (true)
//{
//    Console.Write("> ");
//    input = Console.ReadLine();
//    if (input == null)
//        continue;
//    if (input.ToLower() == "выход")
//    {
//        Console.WriteLine("до встречи!");
//        break;
//    }
//    Console.WriteLine($"вы сказали: {input}");
//}
//DayOfWeek today = DayOfWeek.Friday;
//Console.WriteLine(today);
//enum DayOfWeek
//{
//    Monday,
//    Tuesday,
//    Wednesday,
//    Friday,
//    Saturday,
//    Sunday
//}
//TaskPriority priority = TaskPriority.High;
//Console.WriteLine((int)priority);
//enum TaskPriority
//{
//    Low = 1,
//    Medium = 2,
//    High = 3
//}

//DayOfWeek day = DayOfWeek.Saturday;
//switch (day)
//{
//    case DayOfWeek.Saturday:
//    case DayOfWeek.Sunday:
//        Console.WriteLine("выходной");
//        break;
//    default:
//        Console.WriteLine("будний");
//        break;

//}
//var times = Enum.GetValues(typeof(TimeOfDay));
//var heroes = Enum.GetValues(typeof(Hero));
//for (int i = 0; i < times.Length; i++)
//{
//    TimeOfDay time = (TimeOfDay)times.GetValue(i);
//    Console.WriteLine(time);
//    for (int j = 0; j < heroes.Length; j++)
//    {
//        Hero h = (Hero)heroes.GetValue(j);
//        Console.WriteLine($"{h} - ");
//        switch (time)
//        {
//            case TimeOfDay.утро:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "делает зарядку с мечом",
//                    Hero.маг => "заваривает зелья",
//                    Hero.вор => "крадется по базару",
//                    _ => "ничего не делает"
//                });
//                break;
//            case TimeOfDay.день:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "тренируется на арене",
//                    Hero.маг => "изучает древние книги",
//                    Hero.вор => "прячется в тенях",
//                    _ => ""
//                });
//                break;
//            case TimeOfDay.вечер:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "ест мясо у костра",
//                    Hero.маг => "создает магический щит",
//                    Hero.вор => "прячется в тенях",
//                    _ => ""
//                });
//                break;
//            case TimeOfDay.ночь:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "спит в палатке",
//                    Hero.маг => "медитирует под луной",
//                    Hero.вор => "лезет в чужой день",
//                    _ => ""
//                });
//                break;
//        }
//    }
//}
//enum Hero { воин, маг, вор }
//enum TimeOfDay { утро, день, вечер, ночь }
//дз
//enum TrafficLight
//{
//    Red,
//    Yellow,
//    Green
//}
//enum OrderStatus
//{
//    New,
//    Processing,
//    Shipped,
//    Delivered
//}
//internal class Program
//{
//    static void Main(string[] args)
//    {
//        Console.WriteLine("1");
//        TrafficLight color1 = TrafficLight.Green;
//        TrafficLight color2 = TrafficLight.Red;
//        Console.WriteLine($"после {color1} будет {color2}");
//        Console.WriteLine("2");
//        OrderStatus status = OrderStatus.New;
//        if (status == OrderStatus.New || status == OrderStatus.Processing)
//        {
//            Console.WriteLine("Можно отменить");
//        }
//        else
//        {
//            Console.WriteLine("Нельзя отменить");
//        }
//        Console.WriteLine("3");
//        for (int i = 10; i >= 1; i--)
//        {
//            Console.WriteLine(i);
//        }
//        Console.WriteLine("4");
//        for (int j = 1; j <= 10; j++)
//        {
//            Console.WriteLine($"5*{j}={5 * j}");
//        }
//        Console.WriteLine("5");
//        for (int j = 1; j <= 10; j++)
//        {
//            Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
//        }
//        Console.WriteLine("6");
//        Console.WriteLine("введите число ");
//        int n = int.Parse(Console.ReadLine());
//        for (int i = 0; i <= n; i++)
//        {
//            int a = i * i;
//            Console.WriteLine($"квадрат числа {i} равен {a}");
//        }

//        Console.WriteLine();
//        Console.WriteLine("7");
//        Console.WriteLine("введите предложение ");
//        string pred = Console.ReadLine();
//        Console.WriteLine("введите число ");
//        int count = int.Parse(Console.ReadLine());
//        for (int i = 0; i <= count; i++)
//        {
//            Console.WriteLine(pred);
//        }
//        Console.WriteLine("8");
//        for (int i = 0; i < 10; i++)
//        {
//            int num = int.Parse(Console.ReadLine());
//            if (num % 2 != 0)
//            {
//                Console.WriteLine("no");
//                return;
//            }
//        }
//        Console.WriteLine("yes");
//        Console.WriteLine("9");
//        Console.WriteLine("добро пожаловать на стрельбище");
//        Console.WriteLine("введите 'стоп', чтобы завершить");
//        int x = 0;
//        for (; ; )
//        {
//            Console.WriteLine("нажмите еnter для выстрела");
//            string input = Console.ReadLine();
//            if (input == "стоп")
//            {
//                break;
//            }
//            Console.WriteLine("выстрел совершен");
//            x++;
//        }
//        Console.WriteLine("стрельба завершена");
//        Console.WriteLine($"израсходованно боеприпасов: {x}");
//    }
//}




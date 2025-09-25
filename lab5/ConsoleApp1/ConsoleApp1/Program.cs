using System;
using System.Reflection.Metadata;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            //void SayHello()
            //{
            //    Console.WriteLine("Hello");
            //}

            //сокрашенная запись 
            //void SayHello() => Console.WriteLine("Hello");

            ////вызов метода
            //SayHello();

            //любимая игра
            //void lovegamt() => Console.WriteLine("Valorant");
            //Console.WriteLine($"Моя любимая игра");
            //lovegamt();


            //языки
            //Console.WriteLine("Введите ваше имя: ");
            //string name = Console.ReadLine();
            //Console.WriteLine("Введите ваш язык (русский, немецкий, английский: ");
            //string lang = Console.ReadLine()!.ToLower();
            //void SayHelloRu() => Console.WriteLine($"Привет {name}!");
            //void SayHelloDe() => Console.WriteLine($"Guten Tag {name}!");
            //void SayHelloEn() => Console.WriteLine($"Hello {name}!");
            //switch (lang)
            //{
            //    case "английский": SayHelloEn(); break;
            //    case "русский": SayHelloRu(); break;
            //    case "немецкий": SayHelloDe(); break;
            //    default: Console.WriteLine("Язык не найден!"); break;
            //}


            //Параметры методов
            //void Print(string mes) { Console.WriteLine(mes); }
            //Print(mes: "Привет");
            //Console.WriteLine("Как тебя зовут?");
            //Console.Write("Введите свое имя  ");
            //string name = Console.ReadLine();
            //Print(mes: $"Твое имя {name}");


            //аргументы метода
            //void Sum(int x, int y)
            //{
            //    int r = x + y;
            //    Console.WriteLine($"{x} + {y} = {r}");
            //}
            //Sum(10, 20);


            //более продвинутый способ
            //Console.WriteLine("Введите переменную x: ");
            //int x = int.Parse(Console.ReadLine());
            //Console.WriteLine("Введите переменную y: ");
            //int y = int.Parse(Console.ReadLine());
            //Sum(x, y);



            //Создание и вызов метода с параметрами
            //Console.WriteLine("Введите свое имя  ");
            //string name = Console.ReadLine();
            //Console.WriteLine("Введите возраст   ");
            //int AGE = int.Parse(Console.ReadLine());
            //void PrintPerson(string name, int AGE) { Console.WriteLine($"Имя: {name}. Возраст: {AGE}"); }
            //PrintPerson(name, AGE);


            //Необязательные параметры
            //void Person(string name, int age = 18, string vuz = "ВФ ВОЛГУ") => Console.WriteLine($"Имя: {name} \n Возраст: {age} \n Вуз {vuz}");
            //Person(name: "Алекс");
            //Person(name: "Иван", age: 20);
            //Person(name: "Иван", age: 20, vuz: "Мги");

            //Именованные параметры //можно нарушать порядок но использовать именный параметры))
            //void Person(string name, int age = 18, string vuz = "ВФ ВОЛГУ") => Console.WriteLine($"Имя: {name} \n Возраст: {age} \n Вуз {vuz}");
            //Person(age: 30, name: "Иван");
            //Person(vuz: "Мги" , name: "Дима", age: 20);

            //шаг 2
            //string GetMe()
            //{
            //    return "Hello";//идет возвращвемое значения 
            //}
            //Console.WriteLine(GetMe());

            //int Sum(int a, int b)
            //{
            //    return a + b;
            //}
            //Sum(10, 20);
            //int f = Sum(20, 30);
            //Console.WriteLine(f);

            //int num = int.Parse(Console.ReadLine());
            //void Cg(int num)
            //{
            //    if (num < 0)
            //    {
            //        Console.WriteLine("Отрицательное число");
            //        return;
            //    }
            //    Console.WriteLine("Положительное число");
            //}
            //Cg(num);


            //string GetMe()
            //{
            //    return "Hello";//идет возвращвемое значения 
            //}
            //string me = GetMe();
            //Console.WriteLine(me);



            //Сокращенная версия методов с результатом
            //string Gq() => "heelo";
            //int Sum(int x,int y) => x + y;

            //Выход из метода
            //string GetHelo()
            //{
            //    return "Hello";
            //    Console.WriteLine("После ретерна");
            //}
            //string g = GetHelo();
            //Console.WriteLine(g);

            //void PrintPer(string name, int age)
            //{
            //    if (age > 120 || age < 1)
            //    {
            //        Console.WriteLine("Недопустимый возраст");
            //        return;
            //    }
            //    Console.WriteLine($"Имя {name} Возраст {age}");
            //}
            //PrintPer(name: "Алекс", age: 23);
            //PrintPer(name: "Эля", age: 1222);



            //шаг 3
            //Random rand = new Random();
            //int num = rand.Next(0, 100);
            //Console.WriteLine($"Случайное число {num}");
            //double randd = rand.NextDouble();
            //Console.WriteLine($"Случайное число {randd}");

            //Шаг 4. Мини-проект: Погодный информатор
            //void Show() => Console.WriteLine("Добро пожаловать в консольный прогноз погоды!");
            //void ShowGo() => Console.WriteLine("Спасибо за использования!");
            //string GetWe()
            //{
            //    string[] ew = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза"];
            //    Random random = new Random();
            //    int index = random.Next(ew.Length);
            //    return ew[index];
            //}
            //Show();
            //string d = GetWe();
            //Console.WriteLine($"Погода на сегодня {d}");
            //ShowGo();

            //Шаг 5. Рекурсивные функции
            //int Factorial(int x)
            //{
            //    if (x == 1) return 1;
            //    return x * Factorial(x - 1);
            //}
            //int f = Factorial(x:5);
            //int f9 = Factorial(x:9);
            //Console.WriteLine($"Факториал числа 5  {f}");
            //Console.WriteLine($"Факториал числа 9  {f9}");


            // Шаг 7.Локальные функции
            //void Com(int[] num, int[] num2)
            //{
            //    int nums = 0;
            //    int num2s = 0;
            //    foreach (int i in num)
            //        nums += i;
            //    foreach (int i in num2)
            //        num2s += i;
            //    if (nums > num2s)
            //        Console.WriteLine("Сумма чисел из массива 1 больше");
            //    else if (nums < num2s)
            //        Console.WriteLine("Сумма чисел из массива 2 больше");
            //    else Console.WriteLine("Суммы чисел обоих массивов равны");
            //}
            //int[] num = [1, 2, 3, 4];
            //int[] num2 = { 1, 2, 3, 4 , 5};
            //Com(num, num2);

            //int d = 0;
            //foreach (int i in num)
            //    d += i;


            //void Compare(int[] num1, int[] num2)
            //{
            //    int num1s = Sum(num1);
            //    int num2s = Sum(num2);
            //    if (num1s > num2s)
            //        Console.WriteLine("Сумма чисел из массива 1 больше");
            //    else if (num1s < num2s)
            //        Console.WriteLine("Сумма чисел из массива 2 больше");
            //    else Console.WriteLine("Суммы чисел обоих массивов равны");
            //    return;

            //    int Sum(int[] num)
            //    {
            //        int r = 0;
            //        foreach (int i in num)
            //        {
            //            r += i;
            //            return r;
            //        }
            //    }
            //}


            //Шаг 8. Статические локальные функции
            //int Sume(int[] num)
            //{
            //    int limit = 0;
            //    int r = 0;
            //    foreach (int i in num)
            //    {
            //        if (IsPassed(num)) r += i;
            //    }
            //    return r;
            //    bool IsPassed(int num)
            //    {
            //        return num > limit;
            //    }

            //}
            //int[] num1 = {1, 2, 3};
            //int[] num2 = {1,2, 3, 4, 5, 7};
            //Console.WriteLine(Sume(num1));
            //Console.WriteLine(Sume(num2));
            //static bool IsPassed(int num , int lim)
            //{
            //    return num > lim;
            //}

            //Самостоятельные задания
            //1 задания
            //1. Нечего
            //2. void ShowWelcomeMessage()
            //3. Метод вызовет ошибку компиляции или Метод выполнится с пустыми значениями
            //4. void PrintNumber(int number)
            //5. PrintMessage('Hello, World!')

            //2 задания

            //Console.WriteLine("Введите ваше имя: ");
            //string name = Console.ReadLine();
            //void GreetUser(string name)
            //{
            //    Console.WriteLine($"Привет, {name}! Добро пожаловать в программу!");
            //}
            //GreetUser(name);

            //3 задания 

            //Console.WriteLine("Введите первое число:");
            //int a = int.Parse(Console.ReadLine());

            //Console.WriteLine("Введите второе число:");
            //int b = int.Parse(Console.ReadLine());

            //int Sum(int a, int b)
            //{
            //    return a + b;
            //}
            //int r = Sum(a, b);  

            //Console.WriteLine($"Сумма {r}");

            //4 задания
            //Console.WriteLine("Введите число:");
            //int num = int.Parse(Console.ReadLine());
            //bool r;
            //void IsEven(int num) { r = num % 2 == 0; } 
            //IsEven(num);
            //Console.WriteLine($"Число {num} четное: {r}");

            //5 задания
            //int[] m = { 1, 3, 4, 5, 6 };
            //int ma;
            //void FindMax(int[] m)
            //{
            //    ma = m[0];
            //    foreach (int i in m)
            //    {
            //        if (i > ma)
            //        {
            //            ma = i;
            //        }
            //    }
            //}
            //FindMax(m);
            //Console.WriteLine($"Наибольшее значение в массиве: {ma}");

            //6 задания
            //Console.WriteLine("Введите градусы цельсия");
            //int num = int.Parse(Console.ReadLine());
            //double f;
            //void ConvertCelsiusToFahrenheit(int num)
            //{

            //    f = num * 9.0 / 5 + 32;
            //}
            //ConvertCelsiusToFahrenheit(num);
            //Console.WriteLine($"По Фаренгейту: {f}");

            //7 задания
            //Console.WriteLine("Введите строку");
            //string s = Console.ReadLine();

            //void  CountVowels (string s)
            //{
            //    int c = 0;
            //    char[] chars = { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };

            //    foreach (char i in s)
            //    {
            //        foreach(char j in chars)
            //        {
            //            if (i == j)
            //            {
            //                c++;
            //                break; 
            //            }
            //        }
            //    }
            //}
            //int f = CountVowels(s);
            //Console.WriteLine($"Количество гласных букв: {f}"); 

            //8 задания 
            //Console.WriteLine("Введите длину пароля");
            //int pass = int.Parse(Console.ReadLine());
            //int len;
            //string GeneratePassword(int len)
            //{
            //    string alfa = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            //    Random random = new Random();
            //    char[] p = new char[len];
            //    for (int i = 0; i < len; i++)
            //    {
            //        p[i] = alfa[random.Next(alfa.Length)];
            //    }
            //    return new string(p);
            //}
            //string password = GeneratePassword(pass);
            //Console.WriteLine($"Ваш пароль {password}");

            //9 задания 
            //Console.WriteLine("Введите строку для проверки ");
            //string inp = Console.ReadLine();
            //bool pal(string s)
            //{
            //    s = s.ToLower();
            //    int left = 0;
            //    int right = s.Length - 1;

            //    while (left < right)
            //    {
            //        if (s[left] != s[right])
            //        {
            //            return false;
            //        }
            //        left++;
            //        right--;
            //    }
            //    return true;
            //}
            //if (pal(inp))
            //{
            //    Console.WriteLine("Строка является палиндромом.");
            //}
            //else
            //{
            //    Console.WriteLine("Строка не является палиндромом.");
            //}

            //10 задания 
            //int[] m1 = { 1, 2, 3, 4};
            //int[] m2 = ReverseArray(m1);
            //Console.WriteLine($"Оригинальный массив:  {string.Join(", ", m1)}");
            //Console.WriteLine($"Реверсированный массив: {string.Join(", ", m2)}");
            //int[] ReverseArray(int[] m)
            //{
            //    int l = m.Length;
            //    int[] m2 = new int[l];
            //    for (int i = 0; i < l; i++)
            //    {
            //        m2[i] = m[l - 1 - i];
            //    }
            //    return m2;
            //}

            //11 задания 
            //Console.WriteLine("Введите первое число:");
            //int a = int.Parse(Console.ReadLine());

            //Console.WriteLine("введите второе число:");
            //int b = int.Parse(Console.ReadLine());

            //int sum(int a, int b)
            //{
            //    return a + b;
            //}
            //int r = sum(a, b);

            //int vt(int a, int b) 
            //{
            //    return a - b;
            //}
            //int s = vt(a, b);

            //int ym(int a, int b)
            //{
            //    return a * b;
            //}
            //int y = ym(a, b);

            //int de(int a, int b)
            //{
            //    return a / b;
            //}
            //int d = de(a, b);
            //Console.WriteLine($"Сумма {r}");
            //Console.WriteLine($"Вычитания {s}");
            //Console.WriteLine($"Умножения {y}");
            //Console.WriteLine($"Деления {d}");

            //12 задания 
            //Console.WriteLine("Введите число для поиска простых чисел до n:");
            //int n = int.Parse(Console.ReadLine());
            //PrintPrimesUpTo(n);
            //bool IsPrime(int number)
            //{
            //    if (number < 2) return false; 
            //    if (number == 2) return true;  
            //    if (number % 2 == 0) return false; 

            //    for (int i = 3; i * i <= number; i += 2)
            //    {
            //        if (number % i == 0) return false; 
            //    }
            //    return true; 
            //}

            //void PrintPrimesUpTo(int n)
            //{
            //    Console.WriteLine($"Простые числа до {n}:");
            //    for (int i = 2; i <= n; i++) 
            //    {
            //        if (IsPrime(i)) 
            //        {
            //            Console.Write(i + " "); 
            //        }
            //    }
            //}
        }
    }
}
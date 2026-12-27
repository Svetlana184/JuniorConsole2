// int Console = 10;
// comment

// int number = 10;
// double number1 = 10.5;
// bool isHuman = true;
// string my_string = "hello";
// decimal money_amount = 100.1054m;

// Console.WriteLine("number: " + number + ", number1: " + number1 + ", isHuman: " + isHuman);

// Console.WriteLine($"number1: {number1}, isHuman: {isHuman}, my_string: {my_string}, money_amount: {money_amount}");

// Console.WriteLine("Введите свое имя");
// string name = Console.ReadLine();
// Console.WriteLine($"your name is {name}");

// Console.WriteLine("введите свой возраст");
// int age = int.Parse(Console.ReadLine());
// Console.WriteLine($"your age is {age}");

// Console.WriteLine(18/13);
// Console.WriteLine(18%13);
// double operation = 18/13.0;
// Console.WriteLine($"{operation:F2}");

// bool oper = 5 == 2;
// Console.WriteLine(oper);
// Console.WriteLine(5 != 2);

// Console.WriteLine(true && false);
// Console.WriteLine( 6 > 2 || 3 != 3);
// Console.WriteLine(!(5 == 2));


// Console.WriteLine("введите возраст");
// int userAge = int.Parse(Console.ReadLine());

//1 способ if-else
// if (userAge >= 18)
// {
//     Console.WriteLine("добро пожаловать");
// } else if (userAge < 0)
// {
//     Console.WriteLine("введите корректный возраст");
// } else
// {
//     Console.WriteLine("доступ запрещен до 18 лет");
// }

// Console.WriteLine("введите номер дня недели");
// int number = int.Parse(Console.ReadLine());

// switch (number)
// {
//     case 1:
//         Console.WriteLine("понедельник");
//         break;
//     case 2:
//         Console.WriteLine("вторник");
//         break;
//     case 3:
//         Console.WriteLine("среда");
//         break;
//     case 4:
//         Console.WriteLine("четверг");
//         break;
//     case 5:
//         Console.WriteLine("пятница");
//         break;
//     case 6:
//         Console.WriteLine("суббота");
//         break;
//     case 7: case 0:
//         Console.WriteLine("воскресенье");
//         break;
//     default:
//         Console.WriteLine("некорректное значение");
//         break;
// }

//тернарный оператор
// Console.WriteLine("введите возраст");
// int userAge = int.Parse(Console.ReadLine());
// string checkAge = userAge >= 18 ? "добро пожаловать" : userAge < 0 ? "некорректное значение" : "доступ запрещен";
// Console.WriteLine(checkAge);

// ﻿Console.WriteLine("Введите число:");
// int n = int.Parse(Console.ReadLine());

// Console.WriteLine("цикл с предусловием");
// while (n > 0)
// {
//     Console.WriteLine(n);
//     n = n - 1;
// }

// Console.WriteLine("цикл с постусловием");
// do
// { 
//     Console.WriteLine(n);
//     n = n + 1;
// }
// while (n < 5);

// for(int i = 0; i < n;)
// {
//     Console.WriteLine("hello");
//     i = i + 1; // i++
// }

// for(int i = 0; i < n; i++)
// {
//     Console.WriteLine("hello");
//     if(i == 10)
//     {
//         Console.WriteLine("выход");
//         break;
//     }
// }

// for(int i = 0; i < n; i++)
// {
//     Console.WriteLine("hello");
//     if(i == 13)
//     {
//         Console.WriteLine("skip");
//         continue;
//     }
//     Console.WriteLine($"i = {i}");
// }

//int[] mas1 = [1,2,3,45,78];

//Console.WriteLine(mas1[1]); //2
//Console.WriteLine(mas1[0]); //1

// mas1[2] = 0;

// int[] mas2 = new int[4];
// mas2[0] = 4;
// mas2[3] = 9;

// string[] str_mas = ["rr", "aaaaa", "t", "uuu", "www", "sss"];
// bool[] bool_mas = [true, false, false];

//Console.WriteLine(str_mas); //System.String[]

// for(int i = 0; i < str_mas.Length; i++)
// {
//     Console.WriteLine(str_mas[i]);
// }

// foreach (string my_str in str_mas)
// {
//     Console.Write($"{my_str}, ");
// }

// int[] mas3 = [1, 2, 3, 4, 5];
// for(int i = 0; i < mas3.Length; i++)
// {
//     mas3[i] *= 2;
//     Console.WriteLine(mas3[i]);
// }

// Console.WriteLine(GetSquareTriangle(5.0, 7.0));
// Console.WriteLine(GetSquareTriangle(3.0, 4.0));
// Console.WriteLine(GetSquareTriangle(10.0, 19.0));

// double GetSquareTriangle(double height, double a)
// {
//     double square = 0.5 * height * a;
//     return square;
// }

// SendNotification("hi", "Anna");
// SendNotification("удачи", "Петр");

// void SendNotification(string message, string user)
// {
//     Console.WriteLine($"Пользователю {user} было отправлено следующее сообщение {message} :3333");
// };

// int c = GetSquares(9, 0);
// int d = GetSquares(9, 10);
// Console.WriteLine(c + " " + d);

// int GetSquares(int a, int b)
// {
//     if(a > b)
//     {
//         return a;
//     } else 
//     {
//         return b;
//     }
// };

// List<int> list1 = new List<int>{1, 2, 3, 4, 5, 6};
// list1.Add(9);
// list1.AddRange(1, 2, 3);
// Console.WriteLine($"count: {list1.Count()}");

// foreach(int item in list1)
// {
//     Console.Write($"{item}, ");
// }
// Console.WriteLine();

// list1[0] = 8;
// foreach(int item in list1)
// {
//     Console.Write($"{item}, ");
// }

//int a = int.Parse(Console.ReadLine()!); //Console.ReadLine() - string, 
// string? c = Console.ReadLine();

// var a = 1;

// var b = "string";

// try
// {
//     int a = int.Parse(Console.ReadLine()!);
// }
// catch
// {
//     Console.WriteLine("некорректный формат данных");
// }
// finally
// {
//     Console.WriteLine("программа завершена");
// }


Cat cat1 = new Cat
{
    name = "Рыжик",
    breed = "британец"
};

Console.WriteLine(cat1.name);
cat1.Meow();

Kitten kit = new Kitten
{
    name = "Мурзик",
    breed = "британец",
    color = "grey"
};
kit.Meow();

class Cat : Animal
{
    public string name;
    public string breed;

    public void Meow()
    {
        Console.WriteLine("meow");
    }
}

class Kitten : Cat
{
    public string color;
}

abstract class Animal
{
    public string name;
}
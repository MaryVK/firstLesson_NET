using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace firstLesson_NET
{
    class Program
    {
        static void Main(string[] args)
        {
            //  1

            //int choose;
            //double temperature;

            //Console.WriteLine("Выберите единицу измерения температуры: 1 - °C, 2 - °F ");
            //choose = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Введите Вашу температуру: ");
            //temperature = Convert.ToDouble(Console.ReadLine());

            //if (choose == 1)
            //{
            //    double F = temperature * 1.8 + 32;
            //    Console.WriteLine(F + "°F");
            //}

            //else if (choose == 2)
            //{
            //    double C = (temperature - 32) / 1.8;
            //    Console.WriteLine(C + "°C");
            //}

            //else
            //{
            //    Console.WriteLine("Некорректный выбор единицы измерения !");
            //}
            //Console.ReadKey();


            //   2

            //Console.WriteLine("Введите 2 числа: ");
            //int a = Convert.ToInt32(Console.ReadLine());
            //int b = Convert.ToInt32(Console.ReadLine());

            //if (a > b)
            //{
            //    int temp = a;
            //    a = b;
            //    b = temp;
            //}

            //Console.WriteLine($"Чётные числа в диапазоне от {a} до {b}: ");

            //for (int i = a; i <= b; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.Write(i + " ");
            //    }
            //    Console.WriteLine();
            //}


            //   3

            //Console.WriteLine("Введите числo: ");
            //int num = Convert.ToInt32(Console.ReadLine());

            //int temp = num;
            //int sum = 0;

            //int digits = num.ToString().Length;

            //while (temp > 0)
            //{
            //    int Digit = temp % 10;  // поразрядно делю число 

            //    int power = 1;
            //    for (int i = 0; i < digits; i++)
            //    {
            //        power *= Digit;  // Digit - последняя цифра числа
            //    }
            //    sum += power;    // последняя цифра, возведённая в степень в размере всего числа
            //    temp /= 10;
            //}
            
            //if (sum == num)
            //{
            //    Console.WriteLine($"Да, число {num} является числом Амстронга!");
            //}
            //else
            //{
            //    Console.WriteLine($"Число {num} не является числом Амстронга!");
            //}
        }
    }
}

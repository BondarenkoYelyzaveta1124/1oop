using _1oop;
using System;
using System.ComponentModel.Design;
using System.Xml.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        bool isTrue = true;

        while (isTrue)
        {
            Console.WriteLine("\nОберіть номер завдання:");
            Console.WriteLine("Завдання 1. 'Adderss'");
            Console.WriteLine("Завдання 2. 'Circle'");
            Console.WriteLine("Завдання 3. 'Point & Figure'");
            Console.WriteLine("Завдання 4. 'User'");
            Console.WriteLine("Завдання 5. 'Converter'");
            Console.WriteLine("Завдання 6. Варіант 1.");
            Console.WriteLine("Завдання 7. Виход з програми.");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\nВиконується програма 1.");
                    Address.Addr();
                    break;
                case 2:
                    Console.WriteLine("\nВиконується програма 2.");
                    Circle.Input();
                    break;
                case 3:
                    Console.WriteLine("\nВиконується програма 3.");
                    Math3.TherdMath();
                    break;
                case 4:
                    Console.WriteLine("\nВиконується програма 4.");
                    User.ReDate();
                    break;
                case 5:
                    Console.WriteLine("\nВиконується програма 5.");
                    Converter.Money();
                    break;
                case 6:
                    Console.WriteLine("\nВиконується програма 6.");
                    PrintLast.LastExe();
                    break;
                case 0:
                    Console.WriteLine("Вихід із програми...");
                    isTrue = false;
                    break;

                default:
                    Console.WriteLine("Некоректний вибір! Спробуйте ще раз.");
                    break;
            }
        }
    }
}
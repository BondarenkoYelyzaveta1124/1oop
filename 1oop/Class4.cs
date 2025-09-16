using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1oop
{
    class User
    {
        private string login;
        private string password;
        private int age;
        private readonly DateTime regDate;
        public string Login { get { return login; } set { login = value; } }
        public string Password { get { return password; } set { password = value; } }
        public int Age { get { return age; } set { age = value; } }
        public DateTime RegDate { get { return regDate; } }
        public User(string login, string password, int age, DateTime regDate)
        {
            this.login = login;
            this.password = password;
            this.age = age;
            this.regDate = regDate;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Логін: {login}, Пароль: {password}, Вік: {age}, Дата реєстрації: {regDate.ToShortDateString()}");
        }
        public static void ReDate()
        {
            Console.Write("Скiльки користувачів ? ");
            int n = int.Parse(Console.ReadLine());
            User[] users = new User[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Користувач {i + 1}:");
                Console.Write("Логiн: ");
                string login = Console.ReadLine();
                Console.Write("Пароль: ");
                string password = Console.ReadLine();
                Console.Write("Вiк: ");
                int age = int.Parse(Console.ReadLine());
                DateTime date = DateTime.Now;
                users[i] = new User(login, password, age, date);
            }

            Console.Write("Введiть номер користувача для перегляду: ");
            int index = int.Parse(Console.ReadLine());
            if (index >= 1 && index <= users.Length)
                users[index - 1].PrintInfo();
            else Console.WriteLine("Невiрний номер!");
        }
    }
}

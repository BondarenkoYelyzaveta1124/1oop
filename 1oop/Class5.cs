using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1oop
{
    class Converter
    {
        private double usd;
        private double eur;

        public Converter(double usd, double eur)
        {
            this.usd = usd;
            this.eur = eur;
        }
        public double FromUAH(double amount, string currency)
        {
            if (currency == "USD") return amount / usd;
            if (currency == "EUR") return amount / eur;
            return 0;
        }
        public double ToUAH(double amount, string currency)
        {
            if (currency == "USD") return amount * usd;
            if (currency == "EUR") return amount * eur;
            return 0;
        }
        public static void Money()
        {
            Converter conv = new Converter(41.2, 44.5);

            Console.Write("Введіть суму: ");
            double sum = double.Parse(Console.ReadLine());

            Console.Write("Оберіть валюту (USD/EUR): ");
            string cur = Console.ReadLine();

            Console.Write("1 - з гривні в валюту, 2 - з валюти в гривню: ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
                Console.WriteLine($"{sum} грн = {conv.FromUAH(sum, cur):F2} {cur}");
            else if (choice == 2)
                Console.WriteLine($"{sum} {cur} = {conv.ToUAH(sum, cur):F2} грн");
            else
                Console.WriteLine("Невірний вибір!");
        }
    }
}

using System;

namespace Lab03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Банковский счёт:");

            int balance = 1000;
            Console.WriteLine($"Начальный баланс: {balance}");

            balance += 500;
            Console.WriteLine($"После += 500: {balance}");

            balance -= 300;
            Console.WriteLine($"После -= 300: {balance}");

            balance *= 2;
            Console.WriteLine($"После *= 2:   {balance}");

            balance /= 4;
            Console.WriteLine($"После /= 4:   {balance}");

            balance %= 7;
            Console.WriteLine($"После %= 7:   {balance}");

            Console.WriteLine();
        }
    }
}

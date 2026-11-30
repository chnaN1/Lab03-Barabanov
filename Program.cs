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
            Console.WriteLine("Инкремент и декремент:");

            int lessonNumber = 1;
            int weekNumber = 1;

            Console.WriteLine($"lessonNumber++ вернул: {lessonNumber++}");
            Console.WriteLine($"теперь lessonNumber = {lessonNumber}");

            Console.WriteLine($"++weekNumber вернул:   {++weekNumber}");
            Console.WriteLine($"теперь weekNumber = {weekNumber}");

            int lives = 3;
            Console.WriteLine($"lives-- вернул:        {lives--}");
            Console.WriteLine($"теперь lives = {lives}");

            int attempts = 5;
            Console.WriteLine($"--attempts вернул:     {--attempts}");
            Console.WriteLine($"теперь attempts = {attempts}");

            Console.WriteLine();
            Console.WriteLine("Операторы сравнения:");

            int myScore = 4;
            int passingScore = 3;
            int myAge = 17;
            int adultAge = 18;

            Console.WriteLine($"myScore == passingScore: {myScore == passingScore}");
            Console.WriteLine($"myScore != passingScore: {myScore != passingScore}");
            Console.WriteLine($"myScore > passingScore:  {myScore > passingScore}");
            Console.WriteLine($"myScore < passingScore:  {myScore < passingScore}");
            Console.WriteLine($"myScore >= passingScore: {myScore >= passingScore}");
            Console.WriteLine($"myScore <= passingScore: {myScore <= passingScore}");

            bool isAdult = myAge >= adultAge;
            Console.WriteLine($"Мне {myAge}, совершеннолетний: {isAdult}");

            Console.WriteLine();
            Console.WriteLine("Логические операторы:");

            bool hasTicket = true;
            bool hasPassport = false;

            bool canBoard = hasTicket && hasPassport;
            Console.WriteLine($"hasTicket && hasPassport = {canBoard}");

            bool canEnter = hasTicket || hasPassport;
            Console.WriteLine($"hasTicket || hasPassport = {canEnter}");

            Console.WriteLine($"!hasPassport = {!hasPassport}");

            Console.WriteLine();
            Console.WriteLine("Короткое замыкание:");

            bool andResult = CheckAndPrint('A', false) && CheckAndPrint('B', true);
            Console.WriteLine($"A && B = {andResult}");

            bool orResult = CheckAndPrint('C', true) || CheckAndPrint('D', false);
            Console.WriteLine($"C || D = {orResult}");

            Console.WriteLine();
        }

        static bool CheckAndPrint(char name, bool value)
        {
            Console.WriteLine($"Вычисляется: {name}");
            return value;
        }
    }
}

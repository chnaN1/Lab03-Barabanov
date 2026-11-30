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
            Console.WriteLine("Приоритет операций:");

            bool first = true || false && false;
            bool second = true || (false && false);

            Console.WriteLine($"true || false && false   = {first}");
            Console.WriteLine($"true || (false && false) = {second}");

            int total1 = 10 - 2 * 3 + 4 / 2;
            int total2 = 10 - (2 * 3) + (4 / 2);

            Console.WriteLine($"10 - 2 * 3 + 4 / 2     = {total1}");
            Console.WriteLine($"10 - (2 * 3) + (4 / 2) = {total2}");

            Console.WriteLine();
            Console.WriteLine("Приёмная комиссия:");

            Console.Write("Балл по математике: ");
            int mathScore = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Балл по русскому языку: ");
            int russianScore = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Средний балл аттестата: ");
            double averageMark = double.Parse((Console.ReadLine() ?? "").Replace('.', ','));

            Console.Write("Есть ли льгота (1 - да, 0 - нет): ");
            int benefitInput = int.Parse(Console.ReadLine() ?? "");

            bool passedMath = mathScore >= 60;
            bool passedRussian = russianScore >= 60;
            bool goodAverage = averageMark >= 4.0;
            bool hasBenefit = benefitInput == 1;

            bool admitted = (passedMath && passedRussian && goodAverage) || hasBenefit;

            Console.WriteLine();
            Console.WriteLine($"Математика >= 60:    {passedMath}");
            Console.WriteLine($"Русский >= 60:       {passedRussian}");
            Console.WriteLine($"Средний балл >= 4.0: {goodAverage}");
            Console.WriteLine($"Льгота:              {hasBenefit}");
            Console.WriteLine($"Зачислен:            {admitted}");

            Console.WriteLine();
            Console.WriteLine("Задание 1. Чётное или нечётное:");

            Console.Write("Введите целое число: ");
            int number = int.Parse(Console.ReadLine() ?? "");

            bool isEven = number % 2 == 0;
            Console.WriteLine($"Число {number} чётное: {isEven}");

            Console.WriteLine();
            Console.WriteLine("Задание 2. x++ и ++x в выражениях:");

            // Постфикс: в выражение попадает старое значение (5), и только потом x становится 6.
            int postfix = 5;
            int takenPostfix = postfix++;
            Console.WriteLine($"postfix++ отдал {takenPostfix}, теперь postfix = {postfix}");

            // Префикс: сначала x увеличивается до 6, и в выражение попадает уже новое значение.
            int prefix = 5;
            int takenPrefix = ++prefix;
            Console.WriteLine($"++prefix отдал {takenPrefix}, теперь prefix = {prefix}");

            // Оба в одном выражении: слева c++ отдаёт 5 (c становится 6),
            // справа ++c сначала делает 7 и отдаёт 7. Итог: 5 + 7 = 12.
            int c = 5;
            int sum = c++ + ++c;
            Console.WriteLine($"c++ + ++c = {sum}, теперь c = {c}");

            Console.WriteLine();
            Console.WriteLine("Задание 3. Скидка:");

            Console.Write("Сумма покупки: ");
            double purchaseTotal = double.Parse((Console.ReadLine() ?? "").Replace('.', ','));

            Console.Write("Карта постоянного клиента (1 - да, 0 - нет): ");
            bool hasCard = int.Parse(Console.ReadLine() ?? "") == 1;

            Console.Write("Количество товаров в чеке: ");
            int itemsCount = int.Parse(Console.ReadLine() ?? "");

            bool bigPurchase = purchaseTotal >= 3000;
            bool manyItems = itemsCount >= 3;

            bool eligibleForDiscount = (bigPurchase && manyItems) || hasCard;

            Console.WriteLine();
            Console.WriteLine($"Сумма >= 3000:      {bigPurchase}");
            Console.WriteLine($"Товаров >= 3:       {manyItems}");
            Console.WriteLine($"Есть карта клиента: {hasCard}");
            Console.WriteLine($"Скидка положена:    {eligibleForDiscount}");
        }

        static bool CheckAndPrint(char name, bool value)
        {
            Console.WriteLine($"Вычисляется: {name}");
            return value;
        }
    }
}

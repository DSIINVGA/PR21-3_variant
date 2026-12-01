using System;

namespace PayrollApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("PayrollApp — Практическая работа № 21 (Вариант 3: Сотрудники и зарплата)");
            double net = PayrollCalculator.CalculateNetSalary(100000);
            double bonus = PayrollCalculator.CalculateBonus(100000, 15);
            Console.WriteLine($"Зарплата на руки (НДФЛ 13%): {net:F2} руб., премия 15%: {bonus:F2} руб.");
        }
    }
}

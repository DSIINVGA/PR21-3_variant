using System;

namespace PayrollApp
{
    public static class PayrollCalculator
    {
        public static double CalculateNetSalary(double grossSalary)
        {
            if (grossSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(grossSalary), "Оклад не может быть отрицательным.");

            return Math.Round(grossSalary * 0.87, 2);
        }

        public static double CalculateBonus(double salary, int bonusPercent)
        {
            if (salary < 0)
                throw new ArgumentOutOfRangeException(nameof(salary), "Оклад не может быть отрицательным.");
            if (bonusPercent < 0 || bonusPercent > 100)
                throw new ArgumentOutOfRangeException(nameof(bonusPercent), "Процент премии должен быть от 0 до 100.");

            return Math.Round(salary * bonusPercent / 100.0, 2);
        }

        public static bool IsProbationPeriod(int months)
        {
            if (months < 0)
                throw new ArgumentOutOfRangeException(nameof(months), "Количество месяцев не может быть отрицательным.");
            return months < 3;
        }
    }
}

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

        public static int GetVacationDays(int years)
        {
            if (years < 0)
                throw new ArgumentOutOfRangeException(nameof(years), "Стаж не может быть отрицательным.");
            if (years > 5)
                return 28;
            if (years >= 1)
                return 21;
            return 14;
        }

        public static bool IsProbationPeriod(int months)
        {
            if (months < 0)
                throw new ArgumentOutOfRangeException(nameof(months), "Количество месяцев не может быть отрицательным.");
            return months < 3;
        }
    }
}

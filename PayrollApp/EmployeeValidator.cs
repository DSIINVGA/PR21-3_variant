namespace PayrollApp
{
    public static class EmployeeValidator
    {
        public static bool IsValidFullName(string fullName)
        {
            return !string.IsNullOrWhiteSpace(fullName) && fullName.Trim().Length >= 2;
        }

        public static bool IsValidPosition(string position)
        {
            return !string.IsNullOrWhiteSpace(position) && position.Trim().Length >= 2;
        }
    }
}

namespace LabBooks.Web.Services;

// Перевірка ISBN-13: 13 цифр, починається з 978 або 979, остання цифра – контрольна
public static class IsbnValidator
{
    public static string Normalize(string? isbn)
    {
        if (isbn == null)
            return "";
        return isbn.Replace("-", "").Replace(" ", "").Trim();
    }

    public static bool IsValid(string? isbn)
    {
        var digits = Normalize(isbn);
        if (digits.Length != 13 || !digits.All(char.IsAsciiDigit))
            return false;
        if (!digits.StartsWith("978") && !digits.StartsWith("979"))
            return false;

        // ваги 1 і 3 по черзі для перших 12 цифр
        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int d = digits[i] - '0';
            sum += i % 2 == 0 ? d : d * 3;
        }
        int check = (10 - sum % 10) % 10;
        return check == digits[12] - '0';
    }
}

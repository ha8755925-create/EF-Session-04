using System.Globalization;
using System.Net.Mail;

namespace NationalBank.Helpers;
public static class ConsoleHelper
{
    private const int LabelWidth = 15;      
    public static void Success(string msg) => Write(msg, ConsoleColor.Green);
    public static void Error(string msg) => Write(msg, ConsoleColor.Red);
    public static void Info(string msg) => Write(msg, ConsoleColor.Cyan);
    private static void Write(string msg, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(msg);
        Console.ResetColor();
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu.");
        Console.ReadKey(true);
    }

    public static string ReadString(string label, int maxLength = 100)
    {
        while (true)
        {
            Console.Write($"{label.PadRight(LabelWidth)}: ");
            var value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value) && value.Length <= maxLength)
                return value;
            Error($"  Value is required (max {maxLength} characters). Try again.");
        }
    }

    public static string ReadDigits(string label, int min, int max)
    {
        while (true)
        {
            var value = ReadString(label, max);
            if (value.Length >= min && value.All(char.IsDigit))
                return value;
            Error($"  {label} must be digits only, {min} to {max} digits long.");
        }
    }

    public static string ReadEmail(string label)
    {
        while (true)
        {
            var value = ReadString(label);
            try
            {
                var addr = new MailAddress(value);
                if (addr.Address == value) return value;
            }
            catch (FormatException) { }
            Error("  Invalid email format (example: name@mail.com).");
        }
    }

    public static string ReadPhone(string label)
    {
        while (true)
        {
            var value = ReadString(label, 20);
            var digits = value.StartsWith('+') ? value[1..] : value;
            if (digits.Length is >= 8 and <= 15 && digits.All(char.IsDigit))
                return value;
            Error("  Phone must be 8-15 digits (optionally starting with +).");
        }
    }

    public static DateTime ReadDate(string label)
    {
        while (true)
        {
            Console.Write($"{label.PadRight(LabelWidth)}: (yyyy-MM-dd) ");
            var input = Console.ReadLine()?.Trim();
            if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var date))
            {
                if (date > DateTime.Today)
                    Error("  Date of birth cannot be in the future.");
                else if (date.Year < 1900)
                    Error("  Date is too old.");
                else
                    return date;
            }
            else Error("  Invalid date. Use the format yyyy-MM-dd.");
        }
    }

    public static int ReadInt(string label)
    {
        while (true)
        {
            Console.Write($"{label.PadRight(LabelWidth)}: ");
            if (int.TryParse(Console.ReadLine(), out var n) && n > 0)
                return n;
            Error("  Please enter a valid positive number.");
        }
    }

    
    public static T ReadEnum<T>(string title) where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        while (true)
        {
            Console.WriteLine($"{title}:");
            for (int i = 0; i < values.Length; i++)
                Console.WriteLine($"    {i + 1}) {values[i]}");
            Console.Write("  Choice: ");
            if (int.TryParse(Console.ReadLine(), out var c) && c >= 1 && c <= values.Length)
                return values[c - 1];
            Error("  Invalid choice. Try again.");
        }
    }
}

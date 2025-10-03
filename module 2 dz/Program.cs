using System;
using System.Collections.Generic;

public class Logger
{
    public void Log(string level,string message)
    {
        Console.WriteLine($"{level.ToUpper()}: {message}");
    }
}

public static class Config
{
    public static string ConnectionString = "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
}

public class DatabaseService
{
    public void Connect()
    {
        Console.WriteLine($"Подключение к БД: {Config.ConnectionString}");
    }
}

public class LoggingService
{
    public void Log(string message)
    {
        Console.WriteLine($"Лог в БД ({Config.ConnectionString}): {message}");
    }
}

public class NumberProcessor
{
    public void ProcessNumbers(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0) return;
        foreach (var n in numbers) if (n > 0) Console.WriteLine(n);
    }

    public void PrintPositiveNumbers(int[] numbers)
    {
        foreach (var n in numbers) if (n > 0) Console.WriteLine(n);
    }

    public int Divide(int a, int b)
    {
        if (b == 0) return 0;
        return a / b;
    }
}

public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
}

public class FileReader
{
    public string ReadFile(string filePath)
    {
        return "file content";
    }
}

public class ReportGenerator
{
    public void GenerateReport(string format)
    {
        Console.WriteLine($"Генерация отчета в формате {format}");
    }
}

class Program
{
    static void Main()
    {
        var logger = new Logger();
        logger.Log("error", "Ошибка соединения");
        logger.Log("info", "Программа запущена");
        var db = new DatabaseService();
        db.Connect();
        var logService = new LoggingService();
        logService.Log("Запись лога");
        var processor = new NumberProcessor();
        int[] nums = { -2, 0, 5, 10 };
        Console.WriteLine("Положительные числа:");
        processor.ProcessNumbers(nums);
        Console.WriteLine("Результат деления: " + processor.Divide(10, 2));
        Console.WriteLine("Деление на ноль: " + processor.Divide(10, 0));
        var user = new User { Name = "Иван", Email = "ivan@mail.com" };
        Console.WriteLine($"Пользователь: {user.Name}, {user.Email}");
        var reader = new FileReader();
        Console.WriteLine("Чтение файла: " + reader.ReadFile("file.txt"));
        var report = new ReportGenerator();
        report.GenerateReport("PDF");
    }
}

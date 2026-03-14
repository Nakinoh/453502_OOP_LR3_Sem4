
// =========================================================
// Файл: Infrastructure.cs
// Описание: Имитация работы с БД и внешними сервисами.
// =========================================================

using System;

namespace Orders;

/// <summary>
/// RandomSQLDatabase - имитация тяжелой базы данных.
/// </summary>
class RandomSQLDatabase : IDatabase 
{
    public string ConnectionString { get; set; } = "random://root:password@localhost:228/shop";

    public void SaveOrder(Order order, double total)
    {
        Console.WriteLine($"Connecting to RandomSQL at {ConnectionString} ...");
        Thread.Sleep(500);

        using var file = new StreamWriter("orders_db.txt", new FileStreamOptions()
        {
            Access = FileAccess.Write,
            Mode = FileMode.Append
        });
        var @record = $"[{DateTime.Now:yyyy-MM-ddTHH:mm:ssK}] ID: {order.Id} | Type: {order.Type} | Total: {total:F2}\n";
        file.Write(@record);

        Console.WriteLine("Order saved successfully.");
    }
}
class CachedDatabase : IDatabase
{
    private readonly IDatabase _innerDatabase;
    private readonly HashSet<string> _cachedOrderIds = new HashSet<string>();

    public CachedDatabase(IDatabase innerDatabase)
    {
        _innerDatabase = innerDatabase;
    }

    public void SaveOrder(Order order, double total)
    {
        lock (_cachedOrderIds)
        {
            if (_cachedOrderIds.Contains(order.Id))
            {
                Console.WriteLine("Заказ уже есть в кэше.");
                return;
            }
        }
        
        _innerDatabase.SaveOrder(order, total);

        lock (_cachedOrderIds)
        {
            _cachedOrderIds.Add(order.Id);
        }
    }
}


public class HtmlEmailMessage : IMessage
{
    public string To { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public HtmlEmailMessage(string to, string subject, string body)
    {
        To = to;
        Subject = subject;
        Body = body;
    }
}
public class TelegramMessage : IMessage
{
    public string To { get; set ; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public TelegramMessage(string to, string subject, string body)
    {
        To = to; 
        Subject = subject; 
        Body = body;
    }
}
public class LogMessage : IMessage
{
    public string To { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public LogMessage(string to, string subject, string body)
    {
        To = to;
        Subject = subject;
        Body = body;
    }
}
/// <summary>
/// SmtpMailer - имитация почтового сервиса. 
/// </summary>
class SmtpMailer : IMailer
{
    public required string Server { get; set; }

    public void SendMessage(IMessage message)
    {
        Console.WriteLine($">> Connecting to SMTP server {Server}...");
        Console.WriteLine($">> Sending EMAIL to {message.To}\n   Subject: {message.Subject}\n   Body: {message.Body}");
    }
}
class TelegramMailer : IMailer
{
    public required string Server { get; set; }

    public void SendMessage(IMessage message)
    {
        Console.WriteLine($">> Connecting to telegram server {Server}...");
        Console.WriteLine($">> Sending message to {message.To}\n   Subject: {message.Subject}\n   Body: {message.Body}");
    }
}
class LogFileMailer : IMailer
{

    private readonly string _logFilePath;

    public LogFileMailer(string logFilePath = "events.log")
    {
        _logFilePath = logFilePath;
    }

    public void SendMessage(IMessage message)
    {
        string result = $"to {message.To} Subject: {message.Subject} Body: {message.Body}";
        File.AppendAllText(_logFilePath, result + Environment.NewLine);
        Console.WriteLine($">> Log written to { _logFilePath}");
    }
}

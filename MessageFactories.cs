using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orders;

interface IMessageFactory
{
    IMessage CreateMessage(Order order, double total);
}
class HtmlEmailMessageFactory : IMessageFactory
{
    public IMessage CreateMessage(Order order, double total)
    {
        var emailBody = $"<h1>Your order {order.Id} is confirmed!</h1><p>Total: {total:F2}</p>";
        HtmlEmailMessage htmlEmailMessage = new HtmlEmailMessage(order.ClientEmail, "Order Confirmation", emailBody);
        return htmlEmailMessage;
    }
}
class TelegramMessageFactory : IMessageFactory
{
    public IMessage CreateMessage(Order order, double total)
    {
        var emailBody = $"Order {order.Id} is confirmed! Total: {total:F2}";
        TelegramMessage tgMeddage = new TelegramMessage("Maneger", "Order Confirmation", emailBody);
        return tgMeddage;
    }
}
class LogMessageFactory : IMessageFactory
{
    public IMessage CreateMessage(Order order, double total)
    {
        var emailBody = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | Order {order.Id} | Type: {order.Type} | Total: {total:F2}";
        TelegramMessage tgMeddage = new TelegramMessage("Log", "Order Confirmation", emailBody);
        return tgMeddage;
    }
}


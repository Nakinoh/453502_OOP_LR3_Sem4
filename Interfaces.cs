using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orders;

interface IMessage 
{
    string To { get; set; }
    string Subject { get; set; }
    string Body { get; set; }
}
interface IDatabase
{
    void SaveOrder(Order order, double total);
}
interface IMailer
{
    void SendMessage(IMessage message);
}
interface IOrderValidator
{
    void IsValid(Order order);
}
interface IOrderCalculator
{
    double CalculateTotal(Order order);
}
interface IOrderRepository
{
    void SaveOrder(Order order, double total);
}
interface INotificationService
{
    void SendMessage(Order order, double total);
}
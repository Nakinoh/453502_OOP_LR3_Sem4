using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orders;

interface IPriceStrategy
{
    double Calculate(Order order);
    bool CanHandle(string orderType);
}

class StandartPriceStrategy : IPriceStrategy
{
    public double Calculate(Order order)
    {
        double total = order.Items.Sum(item => item.Price);
        return total * 1.2;
    }

    public bool CanHandle(string orderType)
    {
        return orderType == "Standart";
    }
}
class PremiumPriceStrategy : IPriceStrategy
{
    public double Calculate(Order order)
    {
        double total = order.Items.Sum(item => item.Price);
        return (total * 0.9 ) * 1.2;
    }

    public bool CanHandle(string orderType)
    {
        return orderType == "Premium";
    }
}
class BudgetPriceStrategy : IPriceStrategy
{
    public double Calculate(Order order)
    {
        return order.Items.Sum(item => item.Price);
    }

    public bool CanHandle(string orderType)
    {
        return orderType == "Budget";
    }
}
class InternationalPriceStrategy : IPriceStrategy
{
    public double Calculate(Order order)
    {
        double total = order.Items.Sum(item => item.Price);
        return total * 1.5;
    }

    public bool CanHandle(string orderType)
    {
        return orderType == "International";
    }
}

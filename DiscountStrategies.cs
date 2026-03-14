using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orders;
interface IDiscountCardStrategy
{
    double CalculateDiscount(double total);
    bool CanHandle(DiscontCardTypes type);
}
class GoldDiscountCardStrategy : IDiscountCardStrategy
{
    public double CalculateDiscount(double total)
    {
        return total * 0.85;
    }

    public bool CanHandle(DiscontCardTypes type)
    {
        return type == DiscontCardTypes.Gold;
    }
}
class SilverDiscountCardStrategy : IDiscountCardStrategy
{
    public double CalculateDiscount(double total)
    {
        return total * 0.9;
    }

    public bool CanHandle(DiscontCardTypes type)
    {
        return type == DiscontCardTypes.Silver;
    }
}
class NewbieDiscountCardStrategy : IDiscountCardStrategy
{
    public double CalculateDiscount(double total)
    {
        return total;
    }

    public bool CanHandle(DiscontCardTypes type)
    {
        return type == DiscontCardTypes.Newbie;
    }
}
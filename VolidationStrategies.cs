using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orders;

interface IVolidationStrategy
{
    void isVaild(Order order);
    bool CanHandle(string orderType);
}
class BudgetVolidationStrategy : IVolidationStrategy
{
    public bool CanHandle(string orderType)
    {
        return orderType == "Budget";
    }

    public void isVaild(Order order)
    {
        if (order.Items.Length > 3)
        {
            throw new ArgumentException("Budget orders cannot have more than 3 items. Skipping.", nameof(order));
        }
    }
}
class InternationalVolidationStrategy : IVolidationStrategy
{
    public bool CanHandle(string orderType)
    {
        return orderType == "International";
    }

    public void isVaild(Order order)
    {
        if (order.Destination.City == "Nowhere")
        {
            throw new ArgumentException("cannot ship to Nowhere", nameof(order));
        }
    }
}
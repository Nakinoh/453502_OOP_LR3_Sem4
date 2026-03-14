
// =========================================================
// Файл: Processor.cs
// Описание: Основная бизнес-логика.
// =========================================================

using System.Data;

namespace Orders;
class OrderValidator : IOrderValidator
{
    private IEnumerable<IVolidationStrategy> _volidationStrategies;
    public OrderValidator(IEnumerable<IVolidationStrategy> volidationStrategies)
    {
        _volidationStrategies = volidationStrategies;
    }

    public void IsValid(Order order)
    {
        if (order.Items.Length == 0)
        {
            throw new ArgumentException("order must have at least one item", nameof(order));
        }
        if (order.Destination.City == "")
        {
            throw new ArgumentException("destination city is required", nameof(order));
        }

        var strategy = _volidationStrategies.FirstOrDefault(s => s.CanHandle(order.Type));
        strategy?.isVaild(order);
    }
}
class OrderCalculator : IOrderCalculator
{
    private IEnumerable<IPriceStrategy> _priceStrategies;
    private IEnumerable<IDiscountCardStrategy> _DiscountCardStrategies;
    public OrderCalculator(IEnumerable<IPriceStrategy> strategies, IEnumerable<IDiscountCardStrategy> discountCardStrategies)
    {
        _priceStrategies = strategies;
        _DiscountCardStrategies = discountCardStrategies;
    }
    public double CalculateTotal(Order order)
    {
        IPriceStrategy priceStrategy = _priceStrategies.FirstOrDefault(item => item.CanHandle(order.Type))
            ?? throw new ArgumentException("unknown order type", nameof(order));
        IDiscountCardStrategy discountCardStrategy = _DiscountCardStrategies.FirstOrDefault(Item => Item.CanHandle(order.DiscountCard.DiscontCardType))
            ?? throw new ArgumentException("unknown discount card type", nameof(order));
        
        double result = priceStrategy.Calculate(order);
        result = discountCardStrategy.CalculateDiscount(result);
        return result;

    }
}
class OrderRepository : IOrderRepository
{
    private IDatabase database;
    public OrderRepository(IDatabase database)
    {
        this.database = database;
    }
    public void SaveOrder(Order order, double total)
    {
        try
        {
            database.SaveOrder(order, total);
        }
        catch (Exception e)
        {
            Console.WriteLine($"database error: {e.Message}");
            throw;
        }
    }
}
class NotificationService : INotificationService
{
    private IMailer mailer;
    private IMessageFactory messageFactory;
    public NotificationService(IMailer mailer, IMessageFactory messageFactory)
    {
        this.mailer = mailer;
        this.messageFactory = messageFactory;
    }
    public void SendMessage(Order order, double total)
    {
        IMessage message = messageFactory.CreateMessage(order, total);
        mailer.SendMessage(message);
    }
}
class CompositeNotificationService : INotificationService
{
    private readonly IEnumerable<INotificationService> _services;

    public CompositeNotificationService(IEnumerable<INotificationService> services)
    {
        _services = services;
    }

    public void SendMessage(Order order, double total)
    {
        foreach (var service in _services)
        {
            service.SendMessage(order, total);
        }
    }
}
class OrderProcessor
{
    private readonly IOrderValidator _validator;
    private readonly IOrderCalculator _calculator;
    private readonly IOrderRepository _repository;
    private readonly INotificationService _notifier;

    public OrderProcessor(IOrderValidator validator, IOrderCalculator calculator, IOrderRepository repository, INotificationService notifier)
    {
        _validator = validator;
        _calculator = calculator;
        _repository = repository;
        _notifier = notifier;
    }
    public void Process(Order order)
    {
        Console.WriteLine($"--- Processing Order {order.Id} ---");
        // 1. Логика валидации
        _validator.IsValid(order);

        // 2. Логика расчета суммы
        double total = _calculator.CalculateTotal(order);

        // 3. Логика сохранения
        _repository.SaveOrder(order, total);

        // 4. Логика уведомлений
        _notifier.SendMessage(order, total);
    }
}
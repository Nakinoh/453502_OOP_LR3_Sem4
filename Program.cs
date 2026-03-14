
// =========================================================
// Файл: Program.cs
// Описание: Точка входа в приложение.
// =========================================================

using Orders;
using System.ComponentModel.DataAnnotations;

// 1. Создание заказа
var order_1 = new Order
{
    Id = "ORD-256-X",
    Type = "Premium",
    Items = [
        new() { Id = "1", Name = "Thermal Clips", Price = 1500 },
        new() { Id = "2", Name = "UNATCO Pass Card", Price = 50 },
    ],
    ClientEmail = "jeevacation@gmail.com",
    Destination = new Address() { City = "Agartha", Street = "33 Thomas Street", Zip = "[REDACTED]" },
    DiscountCard = new DiscountCard() { Id = "ff0-200-Z", DiscontCardType = DiscontCardTypes.Gold }
};
var order_2 = new Order
{
    Id = "CMD-101-D",
    Type = "Standart",
    Items = [
        new() { Id = "3", Name = "Thermal Clips", Price = 2000 },
        new() { Id = "4", Name = "UNATCO Pass Card", Price = 520 },
    ],
    ClientEmail = "nikita@gmail.com",
    Destination = new Address() { City = "Minsk", Street = "pr Dzerjinskogo 95", Zip = "[REDACTED]" },
    DiscountCard = new DiscountCard() { Id = "140-203-Z", DiscontCardType = DiscontCardTypes.Newbie }
};

// 2. Инициализация процессора
RandomSQLDatabase database = new RandomSQLDatabase();
CachedDatabase cachedDatabase = new CachedDatabase(database);

IEnumerable<IPriceStrategy> priceStrategies = new List<IPriceStrategy>()
{
    new StandartPriceStrategy(),
    new PremiumPriceStrategy(),
    new BudgetPriceStrategy(),
    new InternationalPriceStrategy()
};
IEnumerable<IVolidationStrategy> volidationStrategies = new List<IVolidationStrategy>()
{
    new BudgetVolidationStrategy(),
    new InternationalVolidationStrategy()
};
IEnumerable<IDiscountCardStrategy> discountCardStrategies = new List<IDiscountCardStrategy>()
{
    new GoldDiscountCardStrategy(),
    new NewbieDiscountCardStrategy(),
    new SilverDiscountCardStrategy()
};


SmtpMailer mailer_1 = new SmtpMailer() { Server = "smtp.google.com" };
HtmlEmailMessageFactory htmlEmailMessageFactory_1 = new HtmlEmailMessageFactory();
INotificationService notifier_1 = new NotificationService(mailer_1, htmlEmailMessageFactory_1);
TelegramMailer mailer_2 = new TelegramMailer() { Server = "https://web.telegram.org" };
TelegramMessageFactory telegramMessageFactory = new TelegramMessageFactory();
INotificationService notifier_2 = new NotificationService(mailer_2, telegramMessageFactory);
LogFileMailer mailer_3 = new LogFileMailer("events.log");
LogMessageFactory logMessageFactory = new LogMessageFactory();
INotificationService notifier_3 = new NotificationService(mailer_3, logMessageFactory);




IOrderValidator validator = new OrderValidator(volidationStrategies);
IOrderCalculator calculator = new OrderCalculator(priceStrategies, discountCardStrategies);
IOrderRepository repository = new OrderRepository(cachedDatabase);
INotificationService notifier = new CompositeNotificationService([notifier_1, notifier_2, notifier_3]);

var processor = new OrderProcessor(validator, calculator, repository, notifier);

// 3. Обработка заказа
try
{
    processor.Process(order_1);
    processor.Process(order_2);
    processor.Process(order_1);
}
catch (Exception e)
{
    Console.WriteLine($"Failed to process order: {e.Message}");
    throw;
}

// 4. Работа с обслуживанием
Console.WriteLine("\nTesting Warehouse Stuff:");
var workers = new IWorker[]{
        new HumanManager(),
        new RobotPacker() { Model = "George Droid" },
    };

Warehouse.ManageWarehouse(workers);

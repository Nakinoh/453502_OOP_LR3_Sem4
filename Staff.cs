
// =========================================================
// Файл: Staff.cs
// Описание: Система управления персоналом склада.
// =========================================================

namespace Orders;
interface IWorker { }
interface IWorkerProcess 
{
    void ProcessOrder();
}
interface IWorkerMeeting
{
    void AttendMeeting();
}
interface IWorkerRest
{
    void GetRest();
}
interface IWorkerSwinging
{
    void SwingingTheLead();
}

/// <summary>
/// HumanManager - Человек.
/// </summary>
class HumanManager : IWorkerProcess, IWorkerSwinging, IWorkerRest, IWorkerMeeting, IWorker
{
    public void ProcessOrder()
    {
        Console.WriteLine("Manager is processing logic...");
    }

    public void AttendMeeting()
    {
        Console.WriteLine("Manager is boring at the meeting...");
    }

    public void GetRest()
    {
        Console.WriteLine("Manager is taking a break...");
    }

    public void SwingingTheLead()
    {
        Console.WriteLine("Manager is watching reels...");
    }
}


/// <summary>
/// RobotPacker - Робот.
/// </summary>
class RobotPacker : IWorkerProcess, IWorkerRest, IWorker
{
    public required string Model { get; init; }

    public void ProcessOrder() {
        Console.WriteLine("Robot " + Model + " is packing boxes...");
    }

    public void GetRest() {
        Console.WriteLine("Robot was taken for maintenance");
    }
}

static class Warehouse
{
    /// <summary>
    /// ManageWarehouse - функция, которая работает со списком работников.
    /// </summary>
    /// <param name="workers"></param>
    public static void ManageWarehouse(IWorker[] workers)
    {
        Console.WriteLine("\n--- Warehouse Shift Started ---");

        foreach (var worker in workers)
        {
            (worker as IWorkerProcess)?.ProcessOrder();
            (worker as IWorkerMeeting)?.AttendMeeting();
            (worker as IWorkerRest)?.GetRest();
            (worker as IWorkerSwinging)?.SwingingTheLead();
        }
    }
}

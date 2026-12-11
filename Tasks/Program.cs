using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Выберите задачу: 1 — розыгрыш студентов, 2 — увлечения.");
        string? choice = Console.ReadLine();
        if (choice == "1") StudentDraw.Run();
        else if (choice == "2") HobbyEvents.Run();
        else Console.WriteLine("Нет такой задачи.");
    }
}

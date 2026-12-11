using HomeworkCommon;
static class Lab11Examples
{
    public static void BankFactoryExample()
    {
        Console.WriteLine("Упражнения 11.1 и 11.2. Фабрика банковских счетов в отдельной DLL. Ввод не требуется.");
        BankFactory factory = new BankFactory();
        int first = factory.CreateAccount();
        int second = factory.CreateAccount(1000, AccountType.Savings);
        Console.WriteLine(factory.GetAccount(first)); Console.WriteLine(factory.GetAccount(second));
        Console.WriteLine("Закрыт первый счёт: " + factory.CloseAccount(first));
        Console.WriteLine("Первый счёт найден после закрытия: " + (factory.GetAccount(first) != null));
        Console.WriteLine("Библиотека: " + typeof(BankAccount).Assembly.GetName().Name);
    }
    public static void BuildingFactoryExample()
    {
        Console.WriteLine("\nДомашние задания 11.1 и 11.2. Фабрика зданий в отдельной DLL. Ввод не требуется.");
        int first = Creator.CreateBuild();
        int second = Creator.CreateBuild(24, 8, 48, 2);
        Console.WriteLine(Creator.GetBuilding(first));
        Building building = Creator.GetBuilding(second)!;
        Console.WriteLine(building); Console.WriteLine("Высота этажа: " + building.FloorHeight());
        Console.WriteLine("Удалено первое здание: " + Creator.DeleteBuild(first));
        Console.WriteLine("Библиотека: " + typeof(Building).Assembly.GetName().Name);
    }
}

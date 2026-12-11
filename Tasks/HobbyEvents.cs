delegate void EventHandlerForHobby(string eventName);
class EventSource
{
    public event EventHandlerForHobby? Happened;
    public void Publish(string eventName) { Happened?.Invoke(eventName); }
}
class HobbyPerson
{
    private readonly string name;
    private readonly string hobby;
    public HobbyPerson(string name, string hobby) { this.name = name; this.hobby = hobby; }
    public void React(string eventName)
    {
        if (string.Equals(hobby, eventName, StringComparison.OrdinalIgnoreCase))
            Console.WriteLine($"{name}: Мне интересно событие «{eventName}»!");
    }
}
static class HobbyEvents
{
    public static void Run()
    {
        Console.WriteLine("Задача 2. Увлечения и события. Выбери: 1 — сериал, 2 — концерт, 3 — футбол.");
        EventSource source = new EventSource();
        HobbyPerson first = new HobbyPerson("Дина", "сериал");
        HobbyPerson second = new HobbyPerson("Марат", "концерт");
        HobbyPerson third = new HobbyPerson("Илья", "футбол");
        source.Happened += first.React; source.Happened += second.React; source.Happened += third.React;
        string? choice = Console.ReadLine();
        string? name = choice switch { "1" => "сериал", "2" => "концерт", "3" => "футбол", _ => null };
        if (name == null) { Console.WriteLine("Нет такого события."); return; }
        source.Publish(name);
    }
}

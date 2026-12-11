using System.Text.Json;
class StudentDraw
{
    private const string OutputDirectory = "EventsOutput";
    private static string HistoryPath { get { return Path.Combine(OutputDirectory, "history.jsonl"); } }
    public static List<Student> ReadStudents(string path)
    {
        List<Student> students = new List<Student>();
        int lineNumber = 0;
        foreach (string line in File.ReadLines(path))
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split(';');
            if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
                throw new FormatException($"Строка {lineNumber}: ожидается ФИО;группа.");
            Student student = new Student(parts[0].Trim(), parts[1].Trim());
            if (students.Any(s => s.Key == student.Key)) throw new FormatException($"Строка {lineNumber}: студент уже указан в этой группе.");
            students.Add(student);
        }
        return students;
    }
    private static HashSet<string> ReadRecentParticipants()
    {
        HashSet<string> recent = new HashSet<string>();
        if (!File.Exists(HistoryPath)) return recent;
        string[] records = File.ReadAllLines(HistoryPath).Where(line => !string.IsNullOrWhiteSpace(line)).TakeLast(3).ToArray();
        foreach (string line in records)
        {
            EventRecord? record = JsonSerializer.Deserialize<EventRecord>(line);
            if (record == null || record.StudentKeys == null) throw new FormatException("Повреждена история мероприятий.");
            foreach (string key in record.StudentKeys) recent.Add(key);
        }
        return recent;
    }
    public static List<Student> Choose(List<Student> students, int perGroup, Random random)
    {
        if (perGroup <= 0) throw new ArgumentException("Число участников должно быть положительным.");
        var groups = students.GroupBy(s => s.Group).ToList();
        if (groups.Count < 2) throw new ArgumentException("Для розыгрыша нужны как минимум две группы.");
        if (groups.Any(g => g.Count() < perGroup)) throw new ArgumentException("В одной из групп недостаточно студентов.");
        HashSet<string> recent = ReadRecentParticipants();
        List<Student> selected = new List<Student>();
        foreach (var group in groups)
        {
            List<Student> candidates = group.ToList();
            for (int i = 0; i < perGroup; i++)
            {
                // Не участвовавшие в трёх последних мероприятиях имеют вес 3, остальные — 1.
                int totalWeight = candidates.Sum(s => recent.Contains(s.Key) ? 1 : 3);
                int ticket = random.Next(totalWeight);
                int chosen = 0;
                for (; chosen < candidates.Count; chosen++)
                {
                    ticket -= recent.Contains(candidates[chosen].Key) ? 1 : 3;
                    if (ticket < 0) break;
                }
                selected.Add(candidates[chosen]); candidates.RemoveAt(chosen);
            }
        }
        return selected;
    }
    public static string Save(string name, DateTime date, List<Student> students)
    {
        Directory.CreateDirectory(OutputDirectory);
        EventRecord record = new EventRecord { DrawDate = DateTime.Now, Name = name, EventDate = date, StudentKeys = students.Select(s => s.Key).ToList(), Participants = students.Select(s => s.ToString()).ToList() };
        string filename = Path.Combine(OutputDirectory, "event-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff") + ".txt");
        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine($"Мероприятие: {name}"); writer.WriteLine($"Дата мероприятия: {date:dd.MM.yyyy}");
            writer.WriteLine($"Дата розыгрыша: {record.DrawDate:g}"); writer.WriteLine("Участники:");
            foreach (Student student in students) writer.WriteLine(student);
        }
        File.AppendAllText(HistoryPath, JsonSerializer.Serialize(record) + Environment.NewLine);
        return filename;
    }
    public static void Run()
    {
        Console.WriteLine("Задача 1. Розыгрыш участников: формат файла — ФИО;группа.");
        Console.WriteLine("Введите путь к файлу студентов или нажмите Enter для примера:");
        string path = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(path)) path = Path.Combine(AppContext.BaseDirectory, "students.txt");
        if (!File.Exists(path)) { Console.WriteLine("Файл студентов не найден."); return; }
        Console.WriteLine("Введите название мероприятия:");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name)) { Console.WriteLine("Название не задано."); return; }
        Console.WriteLine("Введите дату мероприятия в формате дд.мм.гггг:");
        if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime date)) { Console.WriteLine("Неверная дата."); return; }
        Console.WriteLine("Сколько участников выбрать из каждой группы?");
        if (!int.TryParse(Console.ReadLine(), out int count)) { Console.WriteLine("Неверное число."); return; }
        try
        {
            List<Student> students = ReadStudents(path);
            List<Student> selected = Choose(students, count, new Random());
            Console.WriteLine("Выбраны:"); foreach (Student student in selected) Console.WriteLine(student);
            Console.WriteLine("Сохранено в " + Path.GetFullPath(Save(name, date, selected)));
            Console.WriteLine("История розыгрышей: " + Path.GetFullPath(HistoryPath));
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException || e is FormatException || e is JsonException)
        { Console.WriteLine("Ошибка: " + e.Message); }
    }
}

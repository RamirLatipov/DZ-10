using HomeworkCommon;
static class Lab12Examples
{
    public static void Accounts()
    {
        Console.WriteLine("Упражнение 12.1. Сравнение счетов по балансу и типу. Ввод не требуется.");
        BankFactory factory = new BankFactory();
        BankAccount a = factory.GetAccount(factory.CreateAccount(100, AccountType.Current))!;
        BankAccount b = factory.GetAccount(factory.CreateAccount(100, AccountType.Current))!;
        Console.WriteLine(a); Console.WriteLine(b); Console.WriteLine($"==: {a == b}, Equals: {a.Equals(b)}, хеши равны: {a.GetHashCode() == b.GetHashCode()}");
    }
    public static void Fractions()
    {
        Console.WriteLine("\nУпражнение 12.2. Рациональные числа. Ввод не требуется.");
        Rational x = new Rational(1, 2), y = new Rational(2, 3);
        Console.WriteLine($"{x} + {y} = {x+y}; - = {x-y}; * = {x*y}; / = {x/y}; остаток = {x%y}");
        Console.WriteLine($"{x} < {y}: {x<y}; равно 2/4: {x == new Rational(2,4)}; float: {(float)x}; int: {(int)x}");
        Rational fromInt = 2; Rational fromFloat = (Rational)0.5f;
        Console.WriteLine($"Из int: {fromInt}; из float: {fromFloat}; ++: {++x}; --: {--x}");
    }
    public static void ComplexNumbers()
    {
        Console.WriteLine("\nДомашнее задание 12.1. Комплексные числа. Ввод не требуется.");
        ComplexNumber c = new ComplexNumber(1, 2), d = new ComplexNumber(3, -1);
        Console.WriteLine($"({c}) + ({d}) = {c+d}; разность: {c-d}; произведение: {c*d}; равны: {c == d}");
    }
    public static void Books()
    {
        Console.WriteLine("\nДомашнее задание 12.2. Сортировка книг делегатом. Ввод не требуется.");
        BookCollection books = new BookCollection(new Book[] { new Book("Война и мир", "Толстой", "Азбука"), new Book("Мастер и Маргарита", "Булгаков", "АСТ"), new Book("Евгений Онегин", "Пушкин", "Эксмо") });
        Console.WriteLine("По названию:"); books.Sort(BookCollection.ByTitle); books.Print();
        Console.WriteLine("По автору:"); books.Sort(BookCollection.ByAuthor); books.Print();
        Console.WriteLine("По издательству:"); books.Sort(BookCollection.ByPublisher); books.Print();
    }
}

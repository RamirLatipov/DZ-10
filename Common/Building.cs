namespace HomeworkCommon;
public class Building
{
    private static int nextNumber = 1;
    public int Number { get; }
    public double Height { get; }
    public int Floors { get; }
    public int Apartments { get; }
    public int Entrances { get; }
    internal Building() : this(30, 10, 80, 4) { }
    internal Building(double height, int floors, int apartments, int entrances)
    {
        if (height <= 0 || floors <= 0 || apartments <= 0 || entrances <= 0) throw new ArgumentException("Параметры здания должны быть положительными.");
        Number = nextNumber++; Height = height; Floors = floors; Apartments = apartments; Entrances = entrances;
    }
    public double FloorHeight() { return Height / Floors; }
    public double ApartmentsPerEntrance() { return (double)Apartments / Entrances; }
    public double ApartmentsPerFloor() { return (double)Apartments / Floors; }
    public override string ToString() { return $"Здание №{Number}: высота {Height}, этажей {Floors}, квартир {Apartments}, подъездов {Entrances}"; }
}

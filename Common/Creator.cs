using System.Collections;
namespace HomeworkCommon;
public class Creator
{
    private static readonly Hashtable buildings = new Hashtable();
    private Creator() { }
    private static int Save(Building building) { buildings.Add(building.Number, building); return building.Number; }
    public static int CreateBuild() { return Save(new Building()); }
    public static int CreateBuild(double height, int floors, int apartments, int entrances) { return Save(new Building(height, floors, apartments, entrances)); }
    public static Building? GetBuilding(int number) { return buildings[number] as Building; }
    public static bool DeleteBuild(int number)
    {
        if (!buildings.ContainsKey(number)) return false;
        buildings.Remove(number); return true;
    }
}

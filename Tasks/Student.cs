class Student
{
    public string Name { get; }
    public string Group { get; }
    public string Key { get { return Group + "|" + Name; } }
    public Student(string name, string group) { Name = name; Group = group; }
    public override string ToString() { return Name + " (группа " + Group + ")"; }
}

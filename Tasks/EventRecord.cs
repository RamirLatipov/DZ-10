class EventRecord
{
    public DateTime DrawDate { get; set; }
    public string Name { get; set; } = "";
    public DateTime EventDate { get; set; }
    public List<string> StudentKeys { get; set; } = new List<string>();
    public List<string> Participants { get; set; } = new List<string>();
}

namespace ZapisNaHurtky.Models;

public class Club
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public int Capacity { get; set; }
}


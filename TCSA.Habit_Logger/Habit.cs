namespace TCSA.Habit_Logger;

public class Habit
{
    public int Id { get; set; }
    public string Exercise { get; set; } = "";
    public string Date { get; set; } = "";
    public int? TimeSpent { get; set; }

}

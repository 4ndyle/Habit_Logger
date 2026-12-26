namespace TCSA.Habit_Logger;

public class Habit
{
    public int Id { get; set; }
    public string Exercise { get; set; } = "";
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public int TimeSpent { get; set; }

}

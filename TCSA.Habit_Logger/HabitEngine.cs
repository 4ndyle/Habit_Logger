using Microsoft.Data.Sqlite;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TCSA.Habit_Logger;

public interface IHabitEngine
{
    void ViewHabits();
    void AddHabit();
    void UpdateHabit();
    void DeleteHabit();
    Habit GetHabitById(int id);
}

public class HabitEngine : IHabitEngine
{
    private readonly string _connectionString;

    public HabitEngine(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void IntializeDatabase()
    {
        using (var connection = new SqliteConnection(_connectionString))
        {
            connection.Open();
            Console.WriteLine(Path.GetFullPath("habitLogger.db"));

            using var command = connection.CreateCommand();

            command.CommandText =
                """
        CREATE TABLE IF NOT EXISTS Habits (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, 
            Exercise TEXT NOT NULL,
            Date TEXT NOT NULL, 
            Time_Spent INTEGER);
        """;

            // Habit Table: (id, date, exercise, time_spent)
            command.ExecuteNonQuery();
        }
    }

    public void AddHabit()
    {
        Console.Clear();

        Console.Write("Enter the exercise: ");
        string exercise = Console.ReadLine();

        Console.Write("Enter the date (yyyy-MM-dd): ");
        string date = Console.ReadLine();
        DateOnly parsedDate;

        while (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out parsedDate))
        {
            Console.WriteLine("Invalid date format. Please use yyyy-MM-dd: ");
            date = Console.ReadLine();
        }

        Console.Write("Enter the time spent (in minutes): ");
        string timeSpent = Console.ReadLine();

        using (var connection = new SqliteConnection(_connectionString))
        {
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                """
            INSERT INTO Habits (Exercise, Date, Time_Spent)
            VALUES (@exercise, @date, @time_spent);
            """;

            command.Parameters.AddWithValue("@exercise", exercise);
            command.Parameters.AddWithValue("@date", parsedDate);
            command.Parameters.AddWithValue("@time_spent", timeSpent);

            command.ExecuteNonQuery();
        }

        Console.Clear();
    }

    public void DeleteHabit()
    {
        Console.Clear();

        using (var connection = new SqliteConnection(_connectionString))
        {
            connection.Open();

            Console.Write("Enter the id of the habit you want to delete: ");
            int id = int.Parse(Console.ReadLine());

            // perform the deletion in the database 
            var command = connection.CreateCommand();
            command.CommandText =
                """
            DELETE FROM Habits WHERE Id = @id;
            """;
            command.Parameters.AddWithValue("@id", id);

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"Habit with id {id} has been deleted.");
            }
            else
            {
                Console.WriteLine($"Habit with id {id} does not exist.");
            }
        }

        Console.Clear();
    }

    public Habit GetHabitById(int id)
    {
        using (var connection = new SqliteConnection(_connectionString))
        {
            connection.Open();

            // get row with id from Habits table
            using var command = connection.CreateCommand();
            command.CommandText =
                """
            SELECT * FROM Habits WHERE Id = @id;
            """;
            command.Parameters.AddWithValue("@id", id);

            // read values from row and map into habit 
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Habit()
                {
                    Exercise = reader.GetString(1),
                    Date = DateOnly.ParseExact(reader.GetString(2), "yyyy-MM-dd"),
                    TimeSpent = reader.GetInt32(3)
                };
            }
        }
        return null;
    }

    public void UpdateHabit()
    {
        Console.Clear();

        Console.Write("Enter the id of the habit you want to update: ");
        int id = int.Parse(Console.ReadLine());
        Console.Clear();

        using (var connection = new SqliteConnection(_connectionString))
        {
            connection.Open();

            // get the habit with id from Habits table
            using var command = connection.CreateCommand();
            Habit chosenHabit = GetHabitById(id);

            if (chosenHabit is null)
            {
                Console.WriteLine($"Habit with id {id} does not exist.");
                return;
            }

            Console.WriteLine($"Current values for habit with id {id}:");
            Console.WriteLine($"Id: {id}, Exercise: {chosenHabit.Exercise}, Date: {chosenHabit.Date}, Time Spent: {chosenHabit.TimeSpent}");


            // get new values to update
            Console.WriteLine("\nEnter new values for the habit (leave blank to keep current value):");

            Console.Write("Enter new exercise: ");
            string newExercise = Console.ReadLine();
            if (!string.IsNullOrEmpty(newExercise))
            {
                chosenHabit.Exercise = newExercise;
            }

            Console.Write("Enter new date (yyyy-MM-dd): ");
            string newDate = Console.ReadLine();
            DateOnly parsedDate;

            while (!DateOnly.TryParseExact(newDate, "yyyy-MM-dd", out parsedDate))
            {
                Console.WriteLine("Invalid date format. Please use yyyy-MM-dd: ");
                newDate = Console.ReadLine();
            }

            if (!string.IsNullOrEmpty(newDate))
            {
                chosenHabit.Date = parsedDate;
            }

            Console.Write("Enter new time spent (in minutes): ");
            string newTimeSpent = Console.ReadLine();
            if (!string.IsNullOrEmpty(newTimeSpent) && int.TryParse(newTimeSpent, out int result))
            {
                chosenHabit.TimeSpent = result;
            }
            

            // perform the update in the database 
            command.CommandText =
                """
            UPDATE Habits 
            SET Exercise = @exercise, Date = @date, Time_Spent = @time_spent
            WHERE id = @id;
            """;

            command.Parameters.AddWithValue("@exercise", chosenHabit.Exercise);
            command.Parameters.AddWithValue("@date", chosenHabit.Date);
            command.Parameters.AddWithValue("@time_spent", chosenHabit.TimeSpent);
            command.Parameters.AddWithValue("@id", id);

            command.ExecuteNonQuery();
        }

        Console.Clear();
    }

    public void ViewHabits()
    {
        Console.Clear();

        using (var connection = new SqliteConnection(_connectionString))
        {
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
            SELECT * FROM Habits;
            """;

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string execise = reader.GetString(1);
                string date = reader.GetString(2);
                int? time_spent = reader.GetInt32(3);

                Console.WriteLine($"Id: {id}, Exercise: {execise}, Date: {date}, Time Spent: {time_spent}");
            }
        }

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        Console.Clear();
    }
}

using Microsoft.Data.Sqlite;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

string connectionString = "Data Source=habitLogger.db";

using (var connection = new SqliteConnection(connectionString))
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

// Show menu options to user for CRUD operations (view, add ,update, delete)
Console.WriteLine("-----------------------------------------------");
Console.WriteLine("Welcome to the Habit Logger!");
Console.WriteLine("-----------------------------------------------\n");

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n-----------------------------------------------");
    Console.WriteLine("Please Select an option:");
    Console.WriteLine("1. View Habits");
    Console.WriteLine("2. Add Habit");
    Console.WriteLine("3. Update Habit");
    Console.WriteLine("4. Delete Habit");
    Console.WriteLine("5. Exit");
    Console.WriteLine("-----------------------------------------------");

    string userChoice = Console.ReadLine();

    switch(userChoice)
    {
        case "1":
            ViewHabits();
            break;
        case "2":
            AddHabits();
            break;
        case "3":
            UpdateHabit();
            break;
        case "4":
            DeleteHabit();
            break;
        case "5":
            isRunning = false;
            break;
    }
 }

void ViewHabits()
{
    Console.Clear();

    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT * FROM Habits;
            """;
        command.ExecuteNonQuery();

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

Habit getHabitWithId(int id)
{
    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();

        // get row with id from Habits table
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT * FROM Habits WHERE Id = @id;
            """;
        command.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();

        // read values from row and map into habit 
        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new Habit()
            {
                exercise = reader.GetString(1),
                date = reader.GetString(2),
                timeSpent = reader.GetInt32(3)
            };
        }
    }

    return null;
}

void AddHabits()
{
    Console.Clear();

    Console.Write("Enter the exercise: ");
    string exercise = Console.ReadLine();

    Console.Write("Enter the date (yyyy-MM-dd): ");
    string date = Console.ReadLine();

    Console.Write("Enter the time spent (in minutes): ");
    string timeSpent = Console.ReadLine();

    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = 
            """
            INSERT INTO Habits (Exercise, Date, Time_Spent)
            VALUES (@exercise, @date, @time_spent);
            """;

        command.Parameters.AddWithValue("@exercise", exercise);
        command.Parameters.AddWithValue("@date", date);
        command.Parameters.AddWithValue("@time_spent", timeSpent);

        command.ExecuteNonQuery();
    }

    Console.Clear();
}

void UpdateHabit()
{
    Console.Clear();

    Console.Write("Enter the id of the habit you want to update: ");
    int id = int.Parse(Console.ReadLine());
    Console.Clear();

    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();

        // get the habit with id from Habits table
        using var command = connection.CreateCommand();
        Habit chosenHabit = getHabitWithId(id);

        if (chosenHabit is null)
        {
            Console.WriteLine($"Habit with id {id} does not exist.");
            return;
        }

        Console.WriteLine($"Current values for habit with id {id}:");
        Console.WriteLine($"Id: {id}, Exercise: {chosenHabit.exercise}, Date: {chosenHabit.date}, Time Spent: {chosenHabit.timeSpent}");


        // get new values to update
        Console.WriteLine("\nEnter new values for the habit (leave blank to keep current value):");

        Console.Write("Enter new exercise: ");
        string newExercise = Console.ReadLine();
        if (!string.IsNullOrEmpty(newExercise)) {
            chosenHabit.exercise = newExercise;
        }

        Console.Write("Enter new date (yyyy-MM-dd): ");
        string newDate = Console.ReadLine();
        if (!string.IsNullOrEmpty(newDate))
        {
            chosenHabit.date = newDate;
        }

        Console.Write("Enter new time spent (in minutes): ");
        string newTimeSpent = Console.ReadLine();
        if (!string.IsNullOrEmpty(newTimeSpent) && int.TryParse(newTimeSpent, out int result))
        {
            chosenHabit.timeSpent = result;
        }

        // perform the update in the database 
        command.CommandText =
            """
            UPDATE Habits 
            SET Exercise = @exercise, Date = @date, Time_Spent = @time_spent
            WHERE id = @id;
            """;

        command.Parameters.AddWithValue("@exercise", chosenHabit.exercise);
        command.Parameters.AddWithValue("@date", chosenHabit.date);
        command.Parameters.AddWithValue("@time_spent", chosenHabit.timeSpent);
        command.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();
    }
}
void DeleteHabit()
{
    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();

        Console.Write("Enter the id of the habit you want to delete: ");
        int id = int.Parse(Console.ReadLine());

        // check if the habit with id exists 
        Habit chosenHabit = getHabitWithId(id);
        if (chosenHabit is null)
        {
            Console.WriteLine($"Habit with id {id} does not exist.");
            return;
        }

        // perform the deletion in the database 
        var command = connection.CreateCommand();
        command.CommandText =
            """
            DELETE FROM Habits WHERE Id = @id;
            """;
        command.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();
    }
}

public class Habit
{
    public int id { get; set; }
    public string exercise { get; set; } = "";
    public string date { get; set; } = "";
    public int? timeSpent { get; set; } 
}
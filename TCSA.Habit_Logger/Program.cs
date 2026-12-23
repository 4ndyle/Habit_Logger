// Start the program and create database if it does not exist
using Microsoft.Data.Sqlite;

string connectionString = "Data Source=habitLogger.db";

using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();
    Console.WriteLine(Path.GetFullPath("habitLogger.db"));

    using var command = connection.CreateCommand();

    // create table if it does not exist 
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
            //AddHabit();
            break;
        case "3":
            //UpdateHabit();
            break;
        case "4":
            //DeleteHabit();
            break;
        case "5":
            isRunning = false;
            break;
    }
 }

void ViewHabits()
{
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
            string notes = reader.GetString(4);

            Console.WriteLine($"Id: {id}, Exercise: {execise}, Date: {date}, Time Spent: {time_spent}");
        }
    }
}

void AddHabits()
{
    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();


    } 
}
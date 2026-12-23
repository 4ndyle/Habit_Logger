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
            Time_Spent INTEGER, 
            Notes TEXT NOT NULL);
        """;

    // Habit Table: (id, date, exercise, time_spent)
    command.ExecuteNonQuery();
}

// Show menu options to user for CRUD operations (view, add ,update, delete)

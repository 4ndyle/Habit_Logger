using TCSA.Habit_Logger;

string connectionString = "Data Source=habitLogger.db";

HabitEngine habitEngine = new HabitEngine(connectionString);
habitEngine.IntializeDatabase();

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
            habitEngine.ViewHabits();
            break;
        case "2":
            habitEngine.AddHabit();
            break;
        case "3":
            habitEngine.UpdateHabit();
            break;
        case "4":
            habitEngine.DeleteHabit();
            break;
        case "5":
            isRunning = false;
            break;
    }
 }
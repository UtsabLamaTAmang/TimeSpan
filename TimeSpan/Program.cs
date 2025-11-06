using System;

class Program
{
    static void Main()
    {
        
        DateTime birthDate = new DateTime(2000, 5, 15); // Example: 15 May 2000

        // Create a DateTime variable for the current date and time
        DateTime currentDate = DateTime.Now;

        
        TimeSpan ageSpan = currentDate - birthDate;

        // Convert days into years (approximate)
        int ageInYears = (int)(ageSpan.TotalDays / 365.25);

        // Add 10 days to the birthdate
        DateTime newDate = birthDate.AddDays(10);

        // Print the results
        Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
        Console.WriteLine($"Current Date: {currentDate.ToShortDateString()}");
        Console.WriteLine($"Your age: {ageInYears} years");
        Console.WriteLine($"Birthdate + 10 days: {newDate.ToShortDateString()}");
    }
}

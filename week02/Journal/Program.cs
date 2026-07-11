using System;

// ===================================================================================
//Brady Disla Martinez
//Assigment: Journal Program
//Week: 2
// SHOWING CREATIVITY AND EXCEEDING REQUIREMENTS:
// 1. A custom secure delimiter (~|~) was implemented instead of a simple comma.
//    This prevents the save file from breaking if the user types commas or quotes in their entries.
// 2. The date format was enhanced to include the exact timestamp (HH:mm) using DateTime.Now,
//    adding more historical value to each journal entry.
// ===================================================================================

class Program
{
    static void Main(string[] args)
    {
        Journal executionJournal = new Journal();
        PromptGenerator promptGen = new PromptGenerator();
        bool running = true;

        Console.WriteLine("Welcome to the Developer Journal Program!");

        while (running)
        {
            Console.WriteLine("\nPlease select one of the following choices:");
            Console.WriteLine("1. Write a new entry");
            Console.WriteLine("2. Display the journal");
            Console.WriteLine("3. Load the journal from a file");
            Console.WriteLine("4. Save the journal to a file");
            Console.WriteLine("5. Quit");
            Console.Write("What would you like to do? ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    string prompt = promptGen.GetRandomPrompt();
                    Console.WriteLine($"\nPrompt: {prompt}");
                    Console.Write("> ");
                    string response = Console.ReadLine();

                    string currentDateTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                    Entry newEntry = new Entry(currentDateTime, prompt, response);
                    executionJournal.AddEntry(newEntry);
                    break;

                case "2":
                    executionJournal.DisplayAll();
                    break;

                case "3":
                    Console.Write("What is the filename? ");
                    string loadFile = Console.ReadLine();
                    executionJournal.LoadFromFile(loadFile);
                    break;

                case "4":
                    Console.Write("What is the filename? ");
                    string saveFile = Console.ReadLine();
                    executionJournal.SaveToFile(saveFile);
                    break;

                case "5":
                    Console.WriteLine("Thank you for using your journal. Goodbye!");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Please choose a number from 1 to 5.");
                    break;
            }
        }
    }
}
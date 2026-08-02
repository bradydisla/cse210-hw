/*
 * EXCEEDING REQUIREMENTS REPORT:
 * 1. Log & Statistics Tracker: Added session tracking in Program.cs to display a dynamic count of how 
 *    many total activities were completed during the user's session upon exiting.
 * 2. Non-Repeating Random Selection: Implemented a smart tracking algorithm in ReflectionActivity.cs 
 *    (`_unusedQuestions`) ensuring no reflection questions repeat until every question has been shown at least once.
 */

using System;

class Program
{
    static void Main(string[] args)
    {
        int breathingCount = 0;
        int reflectionCount = 0;
        int listingCount = 0;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflection activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();
                    breathingCount++;
                    break;
                case "2":
                    ReflectionActivity reflection = new ReflectionActivity();
                    reflection.Run();
                    reflectionCount++;
                    break;
                case "3":
                    ListingActivity listing = new ListingActivity();
                    listing.Run();
                    listingCount++;
                    break;
                case "4":
                    Console.Clear();
                    Console.WriteLine("Thank you for using the Mindfulness Program!");
                    Console.WriteLine("\n--- Session Summary ---");
                    Console.WriteLine($"Breathing Sessions:  {breathingCount}");
                    Console.WriteLine($"Reflection Sessions: {reflectionCount}");
                    Console.WriteLine($"Listing Sessions:    {listingCount}");
                    Console.WriteLine($"Total Completed:     {breathingCount + reflectionCount + listingCount}");
                    Console.WriteLine("-----------------------");
                    Console.WriteLine("Have a peaceful day!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
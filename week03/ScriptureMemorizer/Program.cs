using System;

namespace ScriptureMemorizer
{
    /* BRADY DISLA MARTINEZ
     * EXCEEDING REQUIREMENTS / CREATIVITY SHOWCASE:
     * 1. Specific Target Scripture: Configured the program to use Helaman 5:12 in English, 
     *    handling its complete multi-clause structure smoothly.
     * 2. Smart Hiding Logic (Stretch Challenge): The Scripture class filters words to only randomly 
     *    pick from remaining visible words, preventing the program from wasting turns trying to hide 
     *    already hidden items.
     */
    class Program
    {
        static void Main(string[] args)
        {
            // Initialize the reference and the specific text for Helaman 5:12
            Reference reference = new Reference("Helaman", 5, 12);
            
            string scriptureText = "And now, my sons, remember, remember that it is upon the rock of our " +
                                   "Redeemer, who is Christ, the Son of God, that ye must build your " +
                                   "foundation; that when the devil shall send forth his mighty winds, " +
                                   "yea, his shafts in the whirlwind, yea, when all his hail and his mighty " +
                                   "storm shall beat upon you, it shall have no power over you to drag you " +
                                   "down to the gulf of misery and endless wo, because of the rock upon " +
                                   "which ye are built, which is a sure foundation, a foundation whereon " +
                                   "if men build they cannot fall.";

            Scripture currentScripture = new Scripture(reference, scriptureText);

            // Main interaction loop
            while (true)
            {
                Console.Clear();
                Console.WriteLine(currentScripture.GetDisplayText());
                Console.WriteLine();

                // If everything is already hidden, wrap up and end the program
                if (currentScripture.IsCompletelyHidden())
                {
                    Console.WriteLine("Great job! You have fully memorized Helaman 5:12.");
                    break;
                }

                Console.WriteLine("Press Enter to hide more words, or type 'quit' to end the program.");
                string userInput = Console.ReadLine();

                if (userInput.Trim().ToLower() == "quit")
                {
                    break;
                }

                // Hide 3 words every turn
                currentScripture.HideRandomWords(3);
            }
        }
    }
}
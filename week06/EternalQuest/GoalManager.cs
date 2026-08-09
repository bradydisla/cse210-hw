using System;
using System.Collections.Generic;
using System.IO;

namespace EternalQuest
{
    public class GoalManager
    {
        private List<Goal> _goals;
        private int _score;

        public GoalManager()
        {
            _goals = new List<Goal>();
            _score = 0;
        }

        public void Start()
        {
            string choice = "";
            while (choice != "6")
            {
                DisplayPlayerInfo();
                Console.WriteLine("\nMenu Options:");
                Console.WriteLine("  1. Create New Goal");
                Console.WriteLine("  2. List Goals");
                Console.WriteLine("  3. Save Goals");
                Console.WriteLine("  4. Load Goals");
                Console.WriteLine("  5. Record Event");
                Console.WriteLine("  6. Quit");
                Console.Write("Select a choice from the menu: ");

                choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        CreateGoal();
                        break;
                    case "2":
                        ListGoalDetails();
                        break;
                    case "3":
                        SaveGoals();
                        break;
                    case "4":
                        LoadGoals();
                        break;
                    case "5":
                        RecordEvent();
                        break;
                    case "6":
                        Console.WriteLine("Keep working on your Eternal Quest! Goodbye.");
                        break;
                    default:
                        Console.WriteLine("Invalid selection. Please try again.");
                        break;
                }
            }
        }

        public void DisplayPlayerInfo()
        {
            // Leveling Calculation: Every 500 points equals 1 Level
            int level = (_score / 500) + 1;
            int pointsToNextLevel = 500 - (_score % 500);

            Console.WriteLine($"-------------------------------------------------");
            Console.WriteLine($" You have {_score} points. | Rank: Level {level} Adventurer");
            Console.WriteLine($" ({pointsToNextLevel} pts needed for Level {level + 1})");
            Console.WriteLine($"-------------------------------------------------");
        }

        public void ListGoalNames()
        {
            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {_goals[i].GetShortName()}");
            }
        }

        public void ListGoalDetails()
        {
            Console.WriteLine("The goals are:");
            if (_goals.Count == 0)
            {
                Console.WriteLine("  [No goals registered yet.]");
                return;
            }

            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
            }
        }

        public void CreateGoal()
        {
            Console.WriteLine("The types of Goals are:");
            Console.WriteLine("  1. Simple Goal");
            Console.WriteLine("  2. Eternal Goal");
            Console.WriteLine("  3. Checklist Goal");
            Console.WriteLine("  4. Negative Goal (Bad Habit)");
            Console.Write("Which type of goal would you like to create? ");

            string typeChoice = Console.ReadLine()?.Trim();

            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();

            switch (typeChoice)
            {
                case "1":
                    Console.Write("What is the amount of points associated with this goal? ");
                    int simplePoints = int.Parse(Console.ReadLine() ?? "0");
                    _goals.Add(new SimpleGoal(name, description, simplePoints));
                    break;

                case "2":
                    Console.Write("What is the amount of points associated with this goal? ");
                    int eternalPoints = int.Parse(Console.ReadLine() ?? "0");
                    _goals.Add(new EternalGoal(name, description, eternalPoints));
                    break;

                case "3":
                    Console.Write("What is the amount of points associated with this goal? ");
                    int chkPoints = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("How many times does this goal need to be accomplished for a bonus? ");
                    int target = int.Parse(Console.ReadLine() ?? "1");
                    Console.Write("What is the bonus for accomplishing it that many times? ");
                    int bonus = int.Parse(Console.ReadLine() ?? "0");
                    _goals.Add(new ChecklistGoal(name, description, chkPoints, target, bonus));
                    break;

                case "4":
                    Console.Write("What is the penalty point amount deducted when this habit occurs? ");
                    int penalty = int.Parse(Console.ReadLine() ?? "0");
                    _goals.Add(new NegativeGoal(name, description, penalty));
                    break;

                default:
                    Console.WriteLine("Invalid goal type. Creation aborted.");
                    break;
            }
        }

        public void RecordEvent()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("No goals available to record events for.");
                return;
            }

            Console.WriteLine("The goals are:");
            ListGoalNames();
            Console.Write("Which goal did you accomplish? ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= _goals.Count)
            {
                Goal selectedGoal = _goals[choice - 1];
                int previousLevel = (_score / 500) + 1;
                int pointsGained = selectedGoal.RecordEvent();

                _score += pointsGained;
                int newLevel = (_score / 500) + 1;

                if (pointsGained > 0)
                {
                    Console.WriteLine($"\nCongratulations! You have earned {pointsGained} points!");
                }
                else if (pointsGained < 0)
                {
                    Console.WriteLine($"\nOops! You lost {Math.Abs(pointsGained)} points for triggering a bad habit.");
                }
                else
                {
                    Console.WriteLine("\nThis goal has already been completed!");
                }

                if (newLevel > previousLevel)
                {
                    Console.WriteLine($"*** LEVEL UP! You reached Level {newLevel}! ***");
                }

                Console.WriteLine($"You now have {_score} points.");
            }
            else
            {
                Console.WriteLine("Invalid selection.");
            }
        }

        public void SaveGoals()
        {
            Console.Write("What is the filename for the goal file? ");
            string filename = Console.ReadLine();

            using (StreamWriter writer = new StreamWriter(filename))
            {
                writer.WriteLine(_score);
                foreach (Goal goal in _goals)
                {
                    writer.WriteLine(goal.GetStringRepresentation());
                }
            }
            Console.WriteLine("Goals successfully saved.");
        }

        public void LoadGoals()
        {
            Console.Write("What is the filename for the goal file? ");
            string filename = Console.ReadLine();

            if (!File.Exists(filename))
            {
                Console.WriteLine("File not found.");
                return;
            }

            string[] lines = File.ReadAllLines(filename);
            if (lines.Length == 0) return;

            _goals.Clear();
            _score = int.Parse(lines[0]);

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(':');
                string type = parts[0];
                string[] details = parts[1].Split(',');

                switch (type)
                {
                    case "SimpleGoal":
                        _goals.Add(new SimpleGoal(details[0], details[1], int.Parse(details[2]), bool.Parse(details[3])));
                        break;
                    case "EternalGoal":
                        _goals.Add(new EternalGoal(details[0], details[1], int.Parse(details[2])));
                        break;
                    case "ChecklistGoal":
                        _goals.Add(new ChecklistGoal(details[0], details[1], int.Parse(details[2]), int.Parse(details[4]), int.Parse(details[3]), int.Parse(details[5])));
                        break;
                    case "NegativeGoal":
                        _goals.Add(new NegativeGoal(details[0], details[1], int.Parse(details[2])));
                        break;
                }
            }
            Console.WriteLine("Goals successfully loaded.");
        }
    }
}
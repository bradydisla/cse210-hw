using System;

namespace EternalQuest
{
    public abstract class Goal
    {
        private string _shortName;
        private string _description;
        private int _points;

        public Goal(string name, string description, int points)
        {
            _shortName = name;
            _description = description;
            _points = points;
        }

        public string GetShortName() => _shortName;
        public string GetDescription() => _description;
        public int GetPoints() => _points;

        /// <summary>
        /// Executes the goal logic and returns the points earned (or lost).
        /// </summary>
        public abstract int RecordEvent();

        /// <summary>
        /// Determines if the goal is fully completed.
        /// </summary>
        public abstract bool IsComplete();

        /// <summary>
        /// Returns a formatted representation for console display.
        /// </summary>
        public virtual string GetDetailsString()
        {
            string statusSymbol = IsComplete() ? "[X]" : "[ ]";
            return $"{statusSymbol} {_shortName} ({_description})";
        }

        /// <summary>
        /// Returns a string formatted for file persistence.
        /// </summary>
        public abstract string GetStringRepresentation();
    }
}
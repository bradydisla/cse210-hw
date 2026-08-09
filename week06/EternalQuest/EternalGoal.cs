namespace EternalQuest
{
    public class EternalGoal : Goal
    {
        public EternalGoal(string name, string description, int points)
            : base(name, description, points)
        {
        }

        public override int RecordEvent()
        {
            // Eternal goals are never strictly completed; they reward points every time recorded.
            return GetPoints();
        }

        public override bool IsComplete() => false;

        public override string GetStringRepresentation()
        {
            return $"EternalGoal:{GetShortName()},{GetDescription()},{GetPoints()}";
        }
    }
}
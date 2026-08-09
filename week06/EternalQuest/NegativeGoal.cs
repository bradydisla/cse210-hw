namespace EternalQuest
{
    /// <summary>
    /// Represents a goal aimed at stopping a bad habit. Recording an event deducts points.
    /// </summary>
    public class NegativeGoal : Goal
    {
        public NegativeGoal(string name, string description, int penaltyPoints)
            : base(name, description, penaltyPoints)
        {
        }

        public override int RecordEvent()
        {
            // Returns a negative score delta to penalize bad habit triggers.
            return -GetPoints();
        }

        public override bool IsComplete() => false;

        public override string GetDetailsString()
        {
            return $"[!] {GetShortName()} ({GetDescription()}) [Bad Habit Penalty: -{GetPoints()} pts]";
        }

        public override string GetStringRepresentation()
        {
            return $"NegativeGoal:{GetShortName()},{GetDescription()},{GetPoints()}";
        }
    }
}
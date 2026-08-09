using System;

namespace EternalQuest
{
    /*Brady De Jesus Disla
     * EXCEEDING REQUIREMENTS / CREATIVITY REPORT:
     * 1. Added a custom goal type called `NegativeGoal` (Bad Habit tracker). Instead of awarding points, 
     *    it deducts points whenever recorded to help users manage or eliminate undesirable behaviors.
     * 2. Enhanced the Gamification system by introducing RPG-style Levels & Ranks (every 500 points 
     *    gained earns 1 Level). Included visual "LEVEL UP!" banners when crossing point thresholds.
     * 3. Provided dynamic status tracking that informs the player how many points remain until reaching 
     *    their next level directly within the persistent dashboard header.
     */
    class Program
    {
        static void Main(string[] args)
        {
            GoalManager manager = new GoalManager();
            manager.Start();
        }
    }
}
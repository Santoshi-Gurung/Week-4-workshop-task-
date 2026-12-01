using System;

namespace Week4Workshop
{
    public class Player
    {
        // instance field
        public string playerName = "";
        public int level;
        public int health;

        // Default Constructor
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        // Patameterized constructor
        public Player(string name, int level, int helath)
        {
            this.playerName = playerName;
            this.level = level;
            this.health = health;

        }
        
    }
}
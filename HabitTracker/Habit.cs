using System;
using System.Drawing;

namespace HabitTracker
{
    public class Habit
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Color Color { get; set; }
        public DateTime CreatedDate { get; set; }

        public Habit(string name, string description = "")
        {
            Name = name;
            Description = description;
            Color = Color.LightBlue;
            CreatedDate = DateTime.Now;
        }
    }
}
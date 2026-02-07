using System;
using System.Drawing;

namespace HabitTracker
{
    public class Habit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Color Color { get; set; }
        public DateTime CreatedDate { get; set; }

        public Habit(int id,  string name, string description = "")
        {
            Id = id;
            Name = name;
            Description = description;
            Color = Color.LightBlue;
            CreatedDate = DateTime.Now;
        }
    }
}
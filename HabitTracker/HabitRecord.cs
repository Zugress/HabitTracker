using System;

namespace HabitTracker
{
    public class HabitRecord
    {
        public int HabitId { get; set; }
        public DateTime Date { get; set; }
        public bool IsCompleted { get; set; }
        public string Notes { get; set; }

        public HabitRecord(int habitId, DateTime date)
        {
            HabitId = habitId;
            Date = date.Date;
            IsCompleted = false;
            Notes = "";
        }
    }
}
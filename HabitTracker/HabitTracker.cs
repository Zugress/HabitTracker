using System;
using System.Collections.Generic;
using System.Linq;

namespace HabitTracker
{
    public class HabitTracker
    {
        private List<Habit> habits = new List<Habit>();
        private List<HabitRecord> records = new List<HabitRecord>();
        private int nextHabitId = 1;

        public IEnumerable<Habit> Habits => habits;
        public IEnumerable<HabitRecord> Records => records;

        public int AddHabit(string name, string description = "")
        {
            var habit = new Habit(nextHabitId, name, description);
            habits.Add(habit);
            return nextHabitId++;
        }

        public void RemoveHabit(int habitId)
        {
            habits.RemoveAll(h => h.Id == habitId);
            records.RemoveAll(r => r.HabitId == habitId);
        }

        public void MarkHabit(int habitId, DateTime date, bool completed, string notes = "")
        {
            var record = records.FirstOrDefault(r => r.HabitId == habitId && r.Date == date.Date);

            if (record == null)
            {
                record = new HabitRecord(habitId, date);
                records.Add(record);
            }

            record.IsCompleted = completed;
            record.Notes = notes;
        }

        public bool IsHabitCompleted(int habitId, DateTime date)
        {
            return records.Any(r => r.HabitId == habitId &&
                                   r.Date == date.Date &&
                                   r.IsCompleted);
        }

        public Habit GetHabit(int habitId)
        {
            return habits.FirstOrDefault(h => h.Id == habitId);
        }

        public double GetCompletionRate(int habitId, DateTime startDate, DateTime endDate)
        {
            var habitRecords = records.Where(r => r.HabitId == habitId &&
                                                 r.Date >= startDate.Date &&
                                                 r.Date <= endDate.Date).ToList();

            if (habitRecords.Count == 0) return 0;

            int completed = habitRecords.Count(r => r.IsCompleted);
            return (double)completed / habitRecords.Count * 100;
        }
        public List<Habit> GetHabitsForDate(DateTime date)
        {
            var completedHabitIds = records
                .Where(r => r.Date == date.Date && r.IsCompleted)
                .Select(r => r.HabitId)
                .ToList();

            return habits.Where(h => completedHabitIds.Contains(h.Id)).ToList();
        }
    }
}
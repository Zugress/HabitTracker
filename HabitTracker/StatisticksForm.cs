using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace HabitTracker
{
    public class StatisticsForm : Form
    {
        private HabitTracker tracker;
        private ComboBox cmbHabit;
        private ComboBox cmbPeriod;
        private ListBox lstStats;
        private Label lblSummary;

        public StatisticsForm(HabitTracker tracker)
        {
            this.tracker = tracker;
            SetupForm();
            LoadData();
        }

        private void SetupForm()
        {
            this.Text = "Статистика привычек";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.LightGray,
                Padding = new Padding(10)
            };

            var lblHabit = new Label { Text = "Привычка:", Location = new Point(10, 10), Size = new Size(80, 25) };
            cmbHabit = new ComboBox { Location = new Point(90, 10), Size = new Size(200, 25) };

            var lblPeriod = new Label { Text = "Период:", Location = new Point(310, 10), Size = new Size(80, 25) };
            cmbPeriod = new ComboBox { Location = new Point(390, 10), Size = new Size(150, 25) };
            cmbPeriod.Items.AddRange(new[] { "Неделя", "Месяц", "3 месяца", "Год", "Все время" });
            cmbPeriod.SelectedIndex = 1;

            var btnExport = new Button
            {
                Text = "Экспорт CSV",
                Location = new Point(550, 10),
                Size = new Size(100, 25)
            };

            btnExport.Click += BtnExport_Click;

            lblSummary = new Label
            {
                Location = new Point(10, 45),
                Size = new Size(640, 40),
                Font = new Font("Arial", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            panelTop.Controls.AddRange(new Control[] { lblHabit, cmbHabit, lblPeriod, cmbPeriod, btnExport, lblSummary });

            lstStats = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10),
                BackColor = Color.White
            };

            cmbHabit.SelectedIndexChanged += (s, e) => UpdateStats();
            cmbPeriod.SelectedIndexChanged += (s, e) => UpdateStats();

            this.Controls.Add(lstStats);
            this.Controls.Add(panelTop);
        }

        private void LoadData()
        {
            cmbHabit.Items.Clear();
            foreach (var habit in tracker.Habits)
            {
                cmbHabit.Items.Add(habit.Name);
            }

            if (cmbHabit.Items.Count > 0)
                cmbHabit.SelectedIndex = 0;
        }

        private void UpdateStats()
        {
            if (cmbHabit.SelectedIndex < 0) return;

            lstStats.Items.Clear();
            var habit = tracker.Habits.ElementAt(cmbHabit.SelectedIndex);
            DateTime endDate = DateTime.Now.Date;
            DateTime startDate = endDate;

            switch (cmbPeriod.SelectedItem?.ToString())
            {
                case "Неделя": startDate = endDate.AddDays(-7); break;
                case "Месяц": startDate = endDate.AddMonths(-1); break;
                case "3 месяца": startDate = endDate.AddMonths(-3); break;
                case "Год": startDate = endDate.AddYears(-1); break;
                case "Все время": startDate = habit.CreatedDate.Date; break;
            }

            var dates = Enumerable.Range(0, (endDate - startDate).Days + 1)
                .Select(offset => startDate.AddDays(offset))
                .ToList();

            int completedCount = 0;
            var statsByDay = new System.Collections.Generic.List<string>();

            foreach (var date in dates.OrderByDescending(d => d))
            {
                bool completed = tracker.IsHabitCompleted(habit.Id, date);
                if (completed) completedCount++;

                string status = completed ? "✓" : "✗";
                string dayName = date.ToString("ddd", new System.Globalization.CultureInfo("ru-RU"));
                statsByDay.Add($"{date:dd.MM.yyyy} ({dayName}): {status}");
            }

            var totalCompleted = tracker.Records.Count(r => r.HabitId == habit.Id && r.IsCompleted);
            var totalDays = (DateTime.Now - habit.CreatedDate).Days + 1;
            var percentageAll = totalDays > 0 ? Math.Round((double)totalCompleted / totalDays * 100, 1) : 0;

            var periodCompleted = dates.Count(d => tracker.IsHabitCompleted(habit.Id, d));
            var periodPercentage = dates.Count > 0 ? Math.Round((double)periodCompleted / dates.Count * 100, 1) : 0;

            int currentStreak = GetCurrentStreak(habit.Id);
            int bestStreak = GetBestStreak(habit.Id);

            lstStats.Items.Add("===========================================");
            lstStats.Items.Add($"СТАТИСТИКА: {habit.Name.ToUpper()}");
            lstStats.Items.Add("===========================================");
            lstStats.Items.Add("");
            lstStats.Items.Add($"За период {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}:");
            lstStats.Items.Add($"  Выполнено: {periodCompleted} из {dates.Count} дней ({periodPercentage}%)");
            lstStats.Items.Add($"");
            lstStats.Items.Add($"За все время:");
            lstStats.Items.Add($"  Выполнено: {totalCompleted} из {totalDays} дней ({percentageAll}%)");
            lstStats.Items.Add($"  Текущая серия: {currentStreak} дней");
            lstStats.Items.Add($"  Лучшая серия: {bestStreak} дней");
            lstStats.Items.Add($"  Дата начала: {habit.CreatedDate:dd.MM.yyyy}");
            lstStats.Items.Add("");
            lstStats.Items.Add("===========================================");
            lstStats.Items.Add("ПО ДНЯМ (последние 14 дней):");
            lstStats.Items.Add("");

            var recentDays = statsByDay.Take(14);
            foreach (var dayStat in recentDays)
            {
                lstStats.Items.Add(dayStat);
            }

            lblSummary.Text = $"{habit.Name}: {percentageAll}% выполнения | Серия: {currentStreak} дн. | Лучшая: {bestStreak} дн.";
        }

        private int GetCurrentStreak(int habitId)
        {
            int streak = 0;
            DateTime date = DateTime.Now.Date;

            while (tracker.IsHabitCompleted(habitId, date))
            {
                streak++;
                date = date.AddDays(-1);
            }

            return streak;
        }

        private int GetBestStreak(int habitId)
        {
            int bestStreak = 0;
            int currentStreak = 0;
            var dates = tracker.Records
                .Where(r => r.HabitId == habitId && r.IsCompleted)
                .Select(r => r.Date)
                .OrderBy(d => d)
                .ToList();

            if (dates.Count == 0) return 0;

            DateTime prevDate = dates[0];
            currentStreak = 1;
            bestStreak = 1;

            for (int i = 1; i < dates.Count; i++)
            {
                if ((dates[i] - prevDate).Days == 1)
                {
                    currentStreak++;
                }
                else
                {
                    currentStreak = 1;
                }

                if (currentStreak > bestStreak)
                    bestStreak = currentStreak;

                prevDate = dates[i];
            }

            return bestStreak;
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (cmbHabit.SelectedIndex < 0) return;

            var habit = tracker.Habits.ElementAt(cmbHabit.SelectedIndex);
            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                FileName = $"Привычка_{habit.Name}_{DateTime.Now:yyyyMMdd}.csv",
                DefaultExt = "csv"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportToCsv(habit, saveDialog.FileName);
                    MessageBox.Show($"Данные экспортированы в {saveDialog.FileName}", "Экспорт",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportToCsv(Habit habit, string filePath)
        {
            using (var writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("Дата;Выполнено;Заметки");

                var records = tracker.Records
                    .Where(r => r.HabitId == habit.Id)
                    .OrderBy(r => r.Date);

                foreach (var record in records)
                {
                    string completed = record.IsCompleted ? "Да" : "Нет";
                    writer.WriteLine($"{record.Date:yyyy-MM-dd};{completed};{record.Notes}");
                }
            }
        }
    }
}
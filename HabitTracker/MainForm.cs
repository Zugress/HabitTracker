using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace HabitTracker
{
    public partial class MainForm : Form
    {
        private HabitTracker tracker = new HabitTracker();
        private DateTime currentDate = DateTime.Now;
        private Panel calendarPanel;
        private Panel habitsPanel;
        private Label lblMonth;
        private FlowLayoutPanel habitsListPanel;

        public MainForm()
        {
            SetupUI();
            UpdateCalendar();
            UpdateHabitsList();

            tracker.AddHabit("Утренняя зарядка", "15 минут упражнений");
            tracker.AddHabit("Чтение книги", "30 минут в день");
            tracker.AddHabit("Прогулка", "Прогулка на свежем воздухе");

            tracker.MarkHabit(1, DateTime.Now.AddDays(-1), true);
            tracker.MarkHabit(2, DateTime.Now, true);
            tracker.MarkHabit(1, DateTime.Now, true);

            UpdateCalendar();
            UpdateHabitsList(); 
        }

        private void SetupUI()
        {
            this.Text = "Трекер привычек";
            this.Size = new Size(1340, 900);
            this.StartPosition = FormStartPosition.CenterScreen;

            var controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.LightGray
            };

            var statusPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                BackColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblStatus = new Label
            {
                Text = "Готово",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Arial", 9),
                Padding = new Padding(10, 0, 0, 0)
            };

            var btnPrevMonth = new Button
            {
                Text = "<",
                Size = new Size(50, 30),
                Location = new Point(20, 15)
            };

            var btnNextMonth = new Button
            {
                Text = ">",
                Size = new Size(50, 30),
                Location = new Point(80, 15)
            };

            lblMonth = new Label
            {
                Text = "",
                Location = new Point(140, 15),
                Size = new Size(200, 30),
                Font = new Font("Arial", 12, FontStyle.Bold)
            };

            var btnToday = new Button
            {
                Text = "Сегодня",
                Size = new Size(80, 30),
                Location = new Point(350, 15)
            };

            var btnStats = new Button
            {
                Text = "Статистика",
                Size = new Size(80, 30),
                Location = new Point(440, 15)
            };

            btnStats.Click += BtnStats_Click;
            controlPanel.Controls.Add(btnStats);
            statusPanel.Controls.Add(lblStatus);

            btnPrevMonth.Click += (s, e) => { currentDate = currentDate.AddMonths(-1); UpdateCalendar(); };
            btnNextMonth.Click += (s, e) => { currentDate = currentDate.AddMonths(1); UpdateCalendar(); };
            btnToday.Click += (s, e) => { currentDate = DateTime.Now; UpdateCalendar(); };

            controlPanel.Controls.AddRange(new Control[] { btnPrevMonth, btnNextMonth, lblMonth, btnToday });

            calendarPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true
            };

            habitsPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 250,
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle
            };

            var habitsHeader = new Label
            {
                Text = "Привычки",
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 12, FontStyle.Bold),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White
            };

            var btnAddHabit = new Button
            {
                Text = "+ Добавить",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new Font("Arial", 10)
            };

            btnAddHabit.Click += BtnAddHabit_Click;

            habitsListPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(5)
            };

            habitsPanel.Controls.Add(habitsListPanel);
            habitsPanel.Controls.Add(btnAddHabit);
            habitsPanel.Controls.Add(habitsHeader);

            this.Controls.Add(calendarPanel);
            this.Controls.Add(habitsPanel);
            this.Controls.Add(controlPanel);
            this.Controls.Add(statusPanel);
        }

        private void UpdateCalendar()
        {
            lblMonth.Text = currentDate.ToString("MMMM yyyy");
            calendarPanel.Controls.Clear();

            string[] daysOfWeek = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
            int startY = 10;
            int cellWidth = 150;
            int cellHeight = 140;
            int dayHeaderHeight = 25;

            for (int i = 0; i < 7; i++)
            {
                var dayLabel = new Label
                {
                    Text = daysOfWeek[i],
                    Location = new Point(10 + i * cellWidth, startY),
                    Size = new Size(cellWidth - 5, dayHeaderHeight),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Arial", 9, FontStyle.Bold),
                    BackColor = (i >= 5) ? Color.LightPink : Color.LightGray,
                    BorderStyle = BorderStyle.FixedSingle
                };
                calendarPanel.Controls.Add(dayLabel);
            }

            DateTime firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);
            int startDayOfWeek = ((int)firstDayOfMonth.DayOfWeek + 6) % 7;

            int currentDay = 1;
            int row = 0;

            while (currentDay <= daysInMonth)
            {
                for (int col = 0; col < 7 && currentDay <= daysInMonth; col++)
                {
                    if (row == 0 && col < startDayOfWeek)
                    {
                        continue;
                    }

                    DateTime dayDate = new DateTime(currentDate.Year, currentDate.Month, currentDay);
                    bool isToday = dayDate.Date == DateTime.Now.Date;

                    var dayPanel = new Panel
                    {
                        Location = new Point(10 + col * cellWidth, startY + dayHeaderHeight + row * cellHeight),
                        Size = new Size(cellWidth - 5, cellHeight - 5),
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = isToday ? Color.LightYellow : Color.White,
                        Tag = dayDate
                    };

                    var dayNumber = new Label
                    {
                        Text = currentDay.ToString(),
                        Location = new Point(5, 5),
                        Size = new Size(30, 20),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Arial", 10, FontStyle.Bold),
                        BackColor = isToday ? Color.Gold : Color.LightGray
                    };

                    var habitsList = new ListBox
                    {
                        Location = new Point(5, 30),
                        Size = new Size(cellWidth - 15, 70),
                        Font = new Font("Arial", 8),
                        IntegralHeight = false
                    };

                    var completedHabits = tracker.GetHabitsForDate(dayDate);
                    foreach (var habit in completedHabits)
                    {
                        habitsList.Items.Add($"{habit.Name}");
                    }

                    var btnMark = new Button
                    {
                        Text = "Отметить",
                        Size = new Size(cellWidth - 15, 25),
                        Location = new Point(5, 105),
                        Tag = dayDate,
                        Font = new Font("Arial", 9)
                    };

                    btnMark.Click += (s, e) =>
                    {
                        var markForm = new MarkHabitForm(tracker, dayDate);
                        if (markForm.ShowDialog() == DialogResult.OK)
                        {
                            UpdateCalendar();
                            UpdateHabitsList();
                            UpdateStatus();
                        }
                    };

                    dayPanel.Controls.Add(dayNumber);
                    dayPanel.Controls.Add(habitsList);
                    dayPanel.Controls.Add(btnMark);
                    calendarPanel.Controls.Add(dayPanel);


                    currentDay++;
                }
                row++;
            }

            calendarPanel.Height = startY + dayHeaderHeight + (row + 1) * cellHeight;
        }

        private void UpdateHabitsList()
        {
            habitsListPanel.Controls.Clear();

            foreach (var habit in tracker.Habits)
            {
                var habitPanel = new Panel
                {
                    Size = new Size(230, 70),
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(3),
                    BackColor = Color.White
                };

                var colorBox = new Panel
                {
                    Size = new Size(15, 70),
                    Location = new Point(0, 0),
                    BackColor = habit.Color
                };

                var habitName = new Label
                {
                    Text = habit.Name,
                    Location = new Point(20, 10),
                    Size = new Size(150, 20),
                    Font = new Font("Arial", 10)
                };

                var completedCount = tracker.Records.Count(r => r.HabitId == habit.Id && r.IsCompleted);
                var statsLabel = new Label
                {
                    Text = $"Выполнено: {completedCount}",
                    Location = new Point(20, 35),
                    Size = new Size(150, 15),
                    Font = new Font("Arial", 8),
                    ForeColor = Color.Gray
                };

                var btnDelete = new Button
                {
                    Text = "X",
                    Size = new Size(25, 25),
                    Location = new Point(200, 5),
                    Font = new Font("Arial", 8),
                    Tag = habit.Id
                };

                btnDelete.Click += (s, e) =>
                {
                    if (MessageBox.Show($"Удалить привычку '{habit.Name}'?", "Подтверждение",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        tracker.RemoveHabit(habit.Id);
                        UpdateCalendar();
                        UpdateHabitsList();
                        UpdateStatus();
                    }
                };

                habitPanel.Controls.Add(colorBox);
                habitPanel.Controls.Add(habitName);
                habitPanel.Controls.Add(statsLabel);
                habitPanel.Controls.Add(btnDelete);

                habitsListPanel.Controls.Add(habitPanel);
            }

            if (!tracker.Habits.Any())
            {
                var emptyLabel = new Label
                {
                    Text = "Нет привычек\nДобавьте первую",
                    Size = new Size(230, 50),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Arial", 10, FontStyle.Italic),
                    ForeColor = Color.Gray
                };
                habitsListPanel.Controls.Add(emptyLabel);
            }
        }

        private void BtnAddHabit_Click(object sender, EventArgs e)
        {
            var addForm = new AddHabitForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                int habitId = tracker.AddHabit(addForm.HabitName, addForm.HabitDescription);

                var habit = tracker.GetHabit(habitId);
                if (habit != null)
                {
                    habit.Color = addForm.HabitColor;
                }

                UpdateCalendar();
                UpdateHabitsList();
                UpdateStatus();
            }
        }
        private void BtnStats_Click(object sender, EventArgs e)
        {
            var statsForm = new StatisticsForm(tracker);
            statsForm.ShowDialog();
        }

        private void UpdateStatus()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Panel panel && panel.Dock == DockStyle.Bottom && panel.Height == 30)
                {
                    foreach (Control c in panel.Controls)
                    {
                        if (c is Label lbl)
                        {
                            int totalHabits = tracker.Habits.Count();
                            if (totalHabits == 0)
                            {
                                lbl.Text = "Добавьте первую привычку";
                                return;
                            }

                            int completedToday = tracker.Habits.Count(h => tracker.IsHabitCompleted(h.Id, DateTime.Now));
                            lbl.Text = $"Сегодня выполнено: {completedToday} из {totalHabits} привычек";
                            break;
                        }
                    }
                    break;
                }
            }
        }
    }
}
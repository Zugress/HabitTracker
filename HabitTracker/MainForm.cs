using System;
using System.Drawing;
using System.Windows.Forms;

namespace HabitTracker
{
    public partial class MainForm : Form
    {
        private HabitTracker tracker = new HabitTracker();
        private DateTime currentDate = DateTime.Now;
        private Panel calendarPanel;
        private Panel habitsPanel;
        private Label lblMonth;

        public MainForm()
        {
            SetupUI();
            UpdateCalendar();
        }

        private void SetupUI()
        {
            this.Text = "Трекер привычек";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            var controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.LightGray
            };

            var btnPrevMonth = new Button { Text = "<", Size = new Size(40, 30), Location = new Point(10, 10) };
            var btnNextMonth = new Button { Text = ">", Size = new Size(40, 30), Location = new Point(60, 10) };
            lblMonth = new Label { Location = new Point(110, 15), Size = new Size(150, 20), Font = new Font("Arial", 10, FontStyle.Bold) };
            var btnToday = new Button { Text = "Сегодня", Size = new Size(80, 30), Location = new Point(270, 10) };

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
                Width = 200,
                BackColor = Color.AliceBlue
            };

            var btnAddHabit = new Button
            {
                Text = "+ Добавить привычку",
                Size = new Size(180, 30),
                Location = new Point(10, 10)
            };

            btnAddHabit.Click += BtnAddHabit_Click;

            habitsPanel.Controls.Add(btnAddHabit);

            this.Controls.Add(calendarPanel);
            this.Controls.Add(habitsPanel);
            this.Controls.Add(controlPanel);
        }

        private void UpdateCalendar()
        {
            lblMonth.Text = currentDate.ToString("MMMM yyyy");

            calendarPanel.Controls.Clear();

            string[] daysOfWeek = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
            int startY = 10;

            for (int i = 0; i < 7; i++)
            {
                var dayLabel = new Label
                {
                    Text = daysOfWeek[i],
                    Location = new Point(10 + i * 100, startY),
                    Size = new Size(90, 30),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Arial", 9, FontStyle.Bold),
                    BackColor = (i >= 5) ? Color.LightPink : Color.LightGray
                };
                calendarPanel.Controls.Add(dayLabel);
            }

            var placeholder = new Label
            {
                Text = "ТУТ БУДЕТ КАЛЕНДАРЬ ТУТ БУДЕТ КАЛЕНДАРЬ \b ТУТ БУДЕТ КАЛЕНДАРЬ ТУТ БУДЕТ КАЛЕНДАРЬ",
                Location = new Point(50, 100),
                Size = new Size(500, 200),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 12)
            };
            calendarPanel.Controls.Add(placeholder);
        }

        private void BtnAddHabit_Click(object sender, EventArgs e)
        {
            var addForm = new AddHabitForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                tracker.AddHabit(addForm.HabitName, addForm.HabitDescription);
                UpdateCalendar();
            }
        }
    }
}
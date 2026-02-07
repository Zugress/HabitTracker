using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HabitTracker
{
    public class MarkHabitForm : Form
    {
        private HabitTracker tracker;
        private DateTime selectedDate;
        private CheckedListBox habitsList;
        private TextBox txtNotes;

        public MarkHabitForm(HabitTracker tracker, DateTime date)
        {
            this.tracker = tracker;
            this.selectedDate = date;
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = $"Отметить привычки - {selectedDate:dd.MM.yyyy}";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var lblDate = new Label
            {
                Text = $"Дата: {selectedDate:dd.MM.yyyy}",
                Location = new Point(20, 20),
                Size = new Size(350, 25),
                Font = new Font("Arial", 11, FontStyle.Bold)
            };

            var lblHabits = new Label
            {
                Text = "Привычки:",
                Location = new Point(20, 60),
                Size = new Size(100, 20)
            };

            habitsList = new CheckedListBox
            {
                Location = new Point(20, 85),
                Size = new Size(350, 200),
                CheckOnClick = true
            };

            foreach (var habit in tracker.Habits)
            {
                bool isCompleted = tracker.IsHabitCompleted(habit.Id, selectedDate);
                habitsList.Items.Add(habit.Name, isCompleted);
            }

            var lblNotes = new Label
            {
                Text = "Заметки:",
                Location = new Point(20, 300),
                Size = new Size(100, 20)
            };

            txtNotes = new TextBox
            {
                Location = new Point(20, 325),
                Size = new Size(350, 100),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            var currentRecord = tracker.Records.FirstOrDefault(r =>
                r.Date == selectedDate.Date &&
                tracker.Habits.Any(h => h.Id == r.HabitId));

            if (currentRecord != null)
            {
                txtNotes.Text = currentRecord.Notes;
            }

            var btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(120, 440),
                Size = new Size(100, 30),
                DialogResult = DialogResult.OK
            };

            var btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(230, 440),
                Size = new Size(100, 30),
                DialogResult = DialogResult.Cancel
            };

            btnSave.Click += (s, e) =>
            {
                for (int i = 0; i < habitsList.Items.Count; i++)
                {
                    var habit = tracker.Habits.ElementAt(i);
                    bool isChecked = habitsList.GetItemChecked(i);
                    tracker.MarkHabit(habit.Id, selectedDate, isChecked, txtNotes.Text);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            this.Controls.AddRange(new Control[]
            {
                lblDate, lblHabits, habitsList, lblNotes, txtNotes, btnSave, btnCancel
            });

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HabitTracker
{
    public class AddHabitForm : Form
    {
        public string HabitName { get; private set; }
        public string HabitDescription { get; private set; }
        public Color HabitColor { get; private set; }

        public AddHabitForm()
        {
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Добавить привычку";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var lblName = new Label { Text = "Название:", Location = new Point(20, 20), Size = new Size(100, 20) };
            var txtName = new TextBox { Location = new Point(120, 20), Size = new Size(250, 20) };

            var lblDescription = new Label { Text = "Описание:", Location = new Point(20, 60), Size = new Size(100, 20) };
            var txtDescription = new TextBox
            {
                Location = new Point(120, 60),
                Size = new Size(250, 80),
                Multiline = true
            };

            var lblColor = new Label { Text = "Цвет:", Location = new Point(20, 150), Size = new Size(100, 20) };
            var btnColor = new Button
            {
                Text = "Выбрать цвет",
                Location = new Point(120, 150),
                Size = new Size(100, 30),
                BackColor = Color.LightBlue
            };

            var btnAdd = new Button
            {
                Text = "Добавить",
                Location = new Point(120, 200),
                Size = new Size(100, 30)
            };

            var btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(230, 200),
                Size = new Size(100, 30)
            };

            btnColor.Click += (s, e) =>
            {
                var colorDialog = new ColorDialog();
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    btnColor.BackColor = colorDialog.Color;
                }
            };

            btnAdd.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название привычки", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                HabitName = txtName.Text;
                HabitDescription = txtDescription.Text;
                HabitColor = btnColor.BackColor;

                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.AddRange(new Control[]
            {
                lblName, txtName,
                lblDescription, txtDescription,
                lblColor, btnColor,
                btnAdd, btnCancel
            });

            this.AcceptButton = btnAdd;
            this.CancelButton = btnCancel;
        }
    }
}
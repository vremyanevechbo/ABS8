using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Xml.Serialization;
namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private BindingList<TaskItem> tasks;
        private string dataFile = "tasks.xml";
        private System.Windows.Forms.Timer reminderTimer;
        public Form1()
        {
            InitializeComponent();
            InitializeData();
            InitializeTimer();
        }
        private void InitializeData()
        {
            tasks = new BindingList<TaskItem>();
            LoadTasks();
            dataGridView1.DataSource = tasks;
            ConfigureDataGridView();
            comboBox1.Items.AddRange(new string[] { "Работа", "Личное", "Здоровье", "Финансы", "Образование", "Другое" });
            comboBox1.SelectedIndex = 0;
            comboBox2.Items.AddRange(new string[] { "Высокий", "Средний", "Низкий" });
            comboBox2.SelectedIndex = 1;
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd.MM.yyyy HH:mm";
            dateTimePicker1.ShowUpDown = true;
            dateTimePicker1.Value = DateTime.Now.AddDays(1);
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd.MM.yyyy HH:mm";
            dateTimePicker2.ShowUpDown = true;
            dateTimePicker2.Enabled = false;
        }
        private void InitializeTimer()
        {
            reminderTimer = new System.Windows.Forms.Timer();
            reminderTimer.Interval = 30000;
            reminderTimer.Tick += CheckReminders;
            reminderTimer.Start();
            timer1.Interval = 1000;
            timer1.Start();
        }
        private void ConfigureDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add(new DataGridViewCheckBoxColumn()
            {
                DataPropertyName = "IsCompleted",
                HeaderText = "Выполнено",
                Width = 70
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Title",
                HeaderText = "Задача",
                Width = 150,
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "DueDate",
                HeaderText = "Срок",
                Width = 120,
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Category",
                HeaderText = "Категория",
                Width = 80,
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "PriorityText",
                HeaderText = "Приоритет",
                Width = 80,
                ReadOnly = true
            });
            dataGridView1.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
                {
                    var task = dataGridView1.Rows[e.RowIndex].DataBoundItem as TaskItem;
                    if (task != null)
                    {
                        if (!task.IsCompleted && task.DueDate < DateTime.Now)
                        {
                            e.CellStyle.BackColor = Color.LightCoral;
                            e.CellStyle.ForeColor = Color.DarkRed;
                        }
                        else if (task.IsCompleted)
                        {
                            e.CellStyle.BackColor = Color.LightGreen;
                        }
                        else if (task.Priority == 1)
                        {
                            e.CellStyle.BackColor = Color.LightGoldenrodYellow;
                        }
                    }
                }
            };
        }
        public class TaskItem
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public DateTime DueDate { get; set; }
            public DateTime CreatedDate { get; set; }
            public string Category { get; set; }
            public bool IsCompleted { get; set; }
            public bool HasReminder { get; set; }
            public DateTime ReminderTime { get; set; }
            public int Priority { get; set; }
            public string PriorityText
            {
                get
                {
                    switch (Priority)
                    {
                        case 1: return "Высокий";
                        case 2: return "Средний";
                        case 3: return "Низкий";
                        default: return "Средний";
                    }
                }
            }
            public TaskItem()
            {
                CreatedDate = DateTime.Now;
                IsCompleted = false;
                HasReminder = false;
                Priority = 2;
            }
            public override string ToString()
            {
                return $"{Title} - {DueDate:dd.MM.yyyy HH:mm}";
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            AddTask();
        }
        private void AddTask()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите название задачи!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var newTask = new TaskItem
            {
                Id = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1,
                Title = textBox1.Text,
                Description = richTextBox1.Text,
                DueDate = dateTimePicker1.Value,
                Category = comboBox1.SelectedItem?.ToString() ?? "Другое",
                Priority = comboBox2.SelectedIndex + 1,
                HasReminder = checkBox1.Checked,
                ReminderTime = checkBox1.Checked ? dateTimePicker2.Value : DateTime.MinValue
            };
            tasks.Add(newTask);
            ClearForm();
            SaveTasks();
            UpdateDailyTasks();
            MessageBox.Show("Задача добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            EditTask();
        }
        private void EditTask()
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                var task = dataGridView1.CurrentRow.DataBoundItem as TaskItem;
                if (task != null)
                {
                    textBox1.Text = task.Title;
                    richTextBox1.Text = task.Description;
                    dateTimePicker1.Value = task.DueDate;
                    comboBox1.SelectedItem = task.Category;
                    comboBox2.SelectedIndex = task.Priority - 1;
                    checkBox1.Checked = task.HasReminder;
                    dateTimePicker2.Value = task.HasReminder ? task.ReminderTime : DateTime.Now;
                    dateTimePicker2.Enabled = task.HasReminder;

                    tasks.Remove(task);

                    MessageBox.Show("Задача готова к редактированию. Измените данные и нажмите 'Добавить задачу'", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для редактирования!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DeleteTask();
        }
        private void DeleteTask()
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                var task = dataGridView1.CurrentRow.DataBoundItem as TaskItem;
                if (task != null)
                {
                    if (MessageBox.Show($"Удалить задачу '{task.Title}'?", "Подтверждение",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        tasks.Remove(task);
                        SaveTasks();
                        UpdateDailyTasks();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для удаления!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            ClearCompletedTasks();
        }
        private void ClearCompletedTasks()
        {
            var completedTasks = tasks.Where(t => t.IsCompleted).ToList();
            if (completedTasks.Count > 0)
            {
                if (MessageBox.Show($"Удалить все выполненные задачи ({completedTasks.Count})?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    foreach (var task in completedTasks.ToList())
                    {
                        tasks.Remove(task);
                    }
                    SaveTasks();
                    UpdateDailyTasks();
                }
            }
            else
            {
                MessageBox.Show("Нет выполненных задач для удаления!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void ClearForm()
        {
            textBox1.Clear();
            richTextBox1.Clear();
            dateTimePicker1.Value = DateTime.Now.AddDays(1);
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 1;
            checkBox1.Checked = false;
            dateTimePicker2.Value = DateTime.Now;
            dateTimePicker2.Enabled = false;
        }
        private void CheckReminders(object sender, EventArgs e)
        {
            foreach (var task in tasks)
            {
                if (task.HasReminder && !task.IsCompleted &&
                    task.ReminderTime <= DateTime.Now &&
                    task.ReminderTime > DateTime.Now.AddMinutes(-1))
                {
                    ShowReminder(task);
                }
            }
        }
        private void ShowReminder(TaskItem task)
        {
            notifyIcon1.BalloonTipTitle = "Напоминание о задаче";
            notifyIcon1.BalloonTipText = $"{task.Title}\nСрок: {task.DueDate:dd.MM.yyyy HH:mm}";
            notifyIcon1.ShowBalloonTip(5000);
            if (MessageBox.Show($"НАПОМИНАНИЕ!\n\nЗадача: {task.Title}\n\nОписание: {task.Description}\n\nСрок: {task.DueDate:dd.MM.yyyy HH:mm}\n\nОтметить как выполненную?",
                "Напоминание о задаче", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                task.IsCompleted = true;
                dataGridView1.Refresh();
                SaveTasks();
                UpdateDailyTasks();
            }
        }
        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            UpdateDailyTasks();
        }
        private void UpdateDailyTasks()
        {
            var selectedDate = monthCalendar1.SelectionStart.Date;
            var tasksForDate = tasks.Where(t => t.DueDate.Date == selectedDate).OrderBy(t => t.DueDate).ToList();
            listBox1.Items.Clear();
            foreach (var task in tasksForDate)
            {
                string status = task.IsCompleted ? "✓" : "○";
                string priority = task.Priority == 1 ? "❗" : task.Priority == 2 ? "▲" : "▼";
                listBox1.Items.Add($"{status} {priority} {task.Title} - {task.DueDate:HH:mm}");
            }
            UpdateStatistics();
        }
        private void UpdateStatistics()
        {
            int totalTasks = tasks.Count;
            int completedTasks = tasks.Count(t => t.IsCompleted);
            int overdueTasks = tasks.Count(t => !t.IsCompleted && t.DueDate < DateTime.Now);
            int todayTasks = tasks.Count(t => t.DueDate.Date == DateTime.Today);
            label1.Text = $"Всего задач: {totalTasks} | Выполнено: {completedTasks}";
            label2.Text = $"Просрочено: {overdueTasks} | Сегодня: {todayTasks}";
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePicker2.Enabled = checkBox1.Checked;
        }
        private void SaveTasks()
        {
            try
            {
                using (var writer = new StreamWriter(dataFile))
                {
                    var serializer = new XmlSerializer(typeof(List<TaskItem>));
                    serializer.Serialize(writer, tasks.ToList());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadTasks()
        {
            if (File.Exists(dataFile))
            {
                try
                {
                    using (var reader = new StreamReader(dataFile))
                    {
                        var serializer = new XmlSerializer(typeof(List<TaskItem>));
                        var loadedTasks = (List<TaskItem>)serializer.Deserialize(reader);
                        tasks = new BindingList<TaskItem>(loadedTasks);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 0)
            {
                var task = dataGridView1.Rows[e.RowIndex].DataBoundItem as TaskItem;
                if (task != null)
                {
                    task.IsCompleted = !task.IsCompleted;
                    dataGridView1.Refresh();
                    SaveTasks();
                    UpdateDailyTasks();
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateDailyTasks();
            UpdateStatistics();
        }
        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
            this.Focus();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Text = $"Менеджер задач - {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
        }
        // Остальные методы-заглушки
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void dateTimePicker2_ValueChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void tabPage2_Click(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}
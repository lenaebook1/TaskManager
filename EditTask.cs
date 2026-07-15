using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TAskManager
{
    public partial class EditTask : UserControl
    {
        public EditTask()
        {
            InitializeComponent();
            dateTimePicker1.Visible = false;
            dateTimePicker1.MinDate = DateTime.Today;
            // dateTimePicker2.MinDate = DateTime.Today;
            dateTimePicker2.Enabled = false;
            checkBox2.Checked = false;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged;
        }

        public event Action<TaskItem> SaveEdit;
        public event Action CancelEdit;

        // загрузка данных задачи 
        private int idEditingTask;

        public void LoadTaskData(TaskItem task)
        {
            if (task == null)
            {
                MessageBox.Show("Данные задачи не загружены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            idEditingTask = task.Id;

            lblTitle.Text = textBox1.Text = task.Title;
            lblDescription.Text = textBox2.Text = task.Description;
            if (task.Deadline.HasValue)
            {
                label3.Visible = true;
                dateTimePicker2.Visible = true;
                dateTimePicker2.Value = task.Deadline.Value;
                label5.Visible = false;
                
            }
            else
            {
                label3.Visible = false;             
                dateTimePicker2.Visible = false;   
                label5.Visible = true;
            }
            checkBox2.Checked = false;
            dateTimePicker1.Visible = false;

            bool isCompleted = task.IsCompleted;
            if (isCompleted)
            {
                label4.Visible = true;
                label4.Text = "Выполнена";
                label4.ForeColor = Color.Black;
                checkBox1.Checked = true;
            }
            else
            {
                label4.Visible = true;
                label4.Text = "Не выполнена";
                label4.ForeColor = Color.Black;
                checkBox1.Checked = false;
            }
        }

        // применить изменения 
        public void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Задача должна иметь название!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime? deadline = null;
            if (checkBox2.Checked)
            {
                deadline = dateTimePicker1.Value;
            }

            // создаем объект задачи 
            var taskItem = new TaskItem
            {
                Id = idEditingTask,
                Title = textBox1.Text,
                Description = textBox2.Text,
                Deadline = deadline,
                IsCompleted = checkBox1.Checked,
            };

            SaveEdit?.Invoke(taskItem);

        }

        // указать срок 
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePicker1.Visible = checkBox2.Checked;
        }

        // отмена
        private void button2_Click(object sender, EventArgs e)
        {
            CancelEdit?.Invoke();
        }
    } 
}

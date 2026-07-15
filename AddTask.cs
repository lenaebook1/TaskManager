using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TAskManager
{
    public partial class AddTask : UserControl
    {
        public AddTask()
        {
            InitializeComponent();
            dateTimePicker2.Visible = false;
            dateTimePicker2.MinDate = DateTime.Today;
            label3.Visible = false;

        }

        // передача данных на главную форму 
        public event Action <TaskItem> SaveTask;
        public event Action Cancel;

        public static bool ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return false; 
            }
            return true; 
        }

        // сохранение 
        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateTitle(textBox1.Text))
            {
                MessageBox.Show("Задача должна иметь название!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime? deadline = null;
            if (checkBox2.Checked)
            {
                deadline = dateTimePicker2.Value;   
            }

            // создаем объект задачи 
            TaskItem taskItem = new TaskItem
            {
                Title = textBox1.Text,
                Description = textBox2.Text,
                Deadline = deadline,
                IsCompleted = false,
                CreatedAt = DateTime.Now
            };

            SaveTask?.Invoke(taskItem);

            Clear();
        }

        private void Clear()
        {
            textBox1?.Clear();
            textBox2?.Clear();
            checkBox2.Checked = false;
        }

        // отмена
        private void button2_Click(object sender, EventArgs e)
        {
            Cancel?.Invoke();
        }

        // указать срок 
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePicker2.Visible = true;
            label3.Visible = true;
        }
    }
    }


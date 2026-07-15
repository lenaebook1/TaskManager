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
    public partial class TaskCardControl : UserControl
    {
        private TaskItem _task;
        public TaskCardControl()
        {
            InitializeComponent();
        }

        // загрузка данных о задаче 
        public void LoadTask(TaskItem task)
        {
            _task = task;

            lblTitle.Text = task.Title;
            lblDescription.Text = task.Description ?? "-";
            if (task.Deadline.HasValue)
            {
                label2.Visible = false;
                label1.Visible = true;
                dateTimePicker1.Visible = true;
                dateTimePicker1.Value = task.Deadline.Value;
            }
            else
            {
                label1.Visible = false;
                dateTimePicker1.Visible = false;
                label2.Visible = true;
            }
            checkBox1.Checked = task.IsCompleted;
            checkBox1.Enabled = false;  // пользователь не может изменить

            // цвет текста статуса в зависимости от статуса
            lblStatus.Text = task.IsCompleted ? "Выполнена" : "Не выполнена";
            lblStatus.ForeColor = task.IsCompleted ? Color.Green : Color.Red;

            // цвет заднего фона в зависимости от статуса
            this.BackColor = task.IsCompleted ? Color.FromArgb(220, 255, 220) : Color.FromArgb(255, 240, 240);
        }

        // верни результат выражения справа 
        public TaskItem Task => _task;
        //public TaskItem Task
        //{
        //    get { return _task; }
        //}

        public event Action<int> Edit;
        // редактирование задачи
        private void button1_Click(object sender, EventArgs e)
        {
            Edit?.Invoke(_task.Id);
        }


        // делегат - тип данных, ссылка на метод. позволяет передать метод в другой метод
        // объявляем событие с делегатом Actoin - не возвращает значения 
        public event Action<int> Delete; //  типа я могу отправить запрос главной форме на удаление задачи с таким-то int id
        private void button2_Click(object sender, EventArgs e)
        {
            Delete?.Invoke(_task.Id);
            //var result = MessageBox.Show($"Вы уверены, что хотите удалить задачу '{_task.Title}'?", "Поддтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //if (result == DialogResult.Yes)
            //{
            //    Delete?.Invoke(_task.Id); 
            //}
        }

    
    }
}

using Npgsql;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TAskManager
{
    public partial class Form1 : Form
    {

        private string _dbConnection = "Host = localhost; Port = 5432; Username = postgres; Password = ; Database = taskdb";

        // экземпляр репозитория
        private TaskRepository _repository;

        public Form1()
        {
            InitializeComponent();

            _repository = new TaskRepository(_dbConnection);

            LoadTasksInList(); // загрузка всех задач в лист 

            textBoxSearch.TextChanged += textBoxSearch_TextChanged; // подпсика на поиск
        }

        // загрузка задач в лист + ПОИСК НА СТОРОНЕ КЛИЕНТА
        public List<TaskItem> AllTasks = new List<TaskItem>();

        private void LoadTasksInList()
        {
            textBoxSearch.Enabled = true;
            try
            {
                AllTasks = _repository.GetAllTasks();
                GetSearchingTask(AllTasks);
                Diagram();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки задач: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // вывод этих задач в панель 
        private void GetSearchingTask(List<TaskItem> tasksToDisplay)
        {
            flowLayoutPanelCards.Controls.Clear();

            foreach (var task in tasksToDisplay)
            {
                TaskCardControl card = new TaskCardControl();
                card.LoadTask(task);

                // подписки на события (если на катрточке нажали удалить, то вызови метод)
                card.Delete += (id) => DeleteTask(id);
                card.Edit += (id) => OpenEditPanel(id);

                flowLayoutPanelCards.Controls.Add(card);
            }

            if (tasksToDisplay.Count == 0)
            {
                var lbl = new System.Windows.Forms.Label
                {
                    Text = "Задачи не найдены",
                    AutoSize = true,
                    ForeColor = Color.Black,
                    Margin = new Padding(10)
                };
                flowLayoutPanelCards.Controls.Add(lbl);
            }
        }

        // динамический поиск 
        public void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string search = textBoxSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(search))
            {
                GetSearchingTask(AllTasks);
                return;
            }
            // фильтрация 
            //    var filter = AllTasks.Where(t =>
            //    t.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            //    (t.Description != "-" && t.Description.Contains(search, StringComparison.OrdinalIgnoreCase))
            //).ToList();
            var filter = AllTasks.Where(t =>
                                            t.Title.ToLower().Contains(search) ||
                                            t.Description.ToLower().Contains(search)
                                            ).ToList();
            GetSearchingTask(filter);
        }

        // метод для удаления задачи 
        public void DeleteTask(int id)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить эту задачу?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) return;

            try
            {

                // возвращаем true если удалено 
                bool success = _repository.DeleteTask(id);

                if (success)
                {
                    AllTasks.RemoveAll(t => t.Id == id);
                    LoadTasksInList();

                    // перерисовка задач только через другое - запускает поиск с пустым текстом 
                    //textBoxSearch_TextChanged(null, EventArgs.Empty); 
                }
                else
                {
                    MessageBox.Show("Не удалось удалить задачу.", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // открытие панели редактирования
        public void OpenEditPanel(int id)
        {
            try
            {
                TaskItem taskToEdit = _repository.GetTaskById(id);

                if (taskToEdit == null)
                {
                    MessageBox.Show("Задача не найдена!", "Ошибка");
                    return;
                }

                //panel1.Controls.Clear();
                flowLayoutPanelCards.Controls.Clear();
                var editControl = new EditTask();
                editControl.LoadTaskData(taskToEdit);

                editControl.SaveEdit += SaveEditingTask;
                editControl.CancelEdit += Cancel;

                flowLayoutPanelCards.Controls.Add(editControl);
                flowLayoutPanelCards.Visible = true;

                textBoxSearch.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия задачи: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // применение изменений 
        public void SaveEditingTask(TaskItem taskItem)
        {
            try
            {
                bool success = _repository.UpdateTask(taskItem);

                if (success)
                {
                    // находим задачу с таким id и если не null обновляем 
                    var existingTask = AllTasks.FirstOrDefault(t => t.Id == taskItem.Id);
                    if (existingTask != null)
                    {
                        existingTask.Title = taskItem.Title;
                        existingTask.Description = taskItem.Description;
                        existingTask.Deadline = taskItem.Deadline;
                        existingTask.IsCompleted = taskItem.IsCompleted;
                    }
                    // тут мы меняем старую задачу на новую (taskItem)
                    // все это нужно, потому что мы обновили в бд, но наш AllTask это как бы кэш, там то мы еще не обновили 
 
                    textBoxSearch_TextChanged(null, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Не удалось сохранить изменения.", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // отмена редактирования и добавления
        public void Cancel()
        {
            flowLayoutPanelCards.Controls.Clear();
            LoadTasksInList();
        }

        
        // открытие панели добавления задачи
        public void OpenAddPanel()
        {
            flowLayoutPanelCards.Controls.Clear();
            var addControl = new AddTask();

            addControl.SaveTask += SaveAddingTask;
            addControl.Cancel += Cancel;

            flowLayoutPanelCards.Controls.Add(addControl);

            textBoxSearch.Enabled = false;


        }

        // сохранение изменений
        private void SaveAddingTask(TaskItem taskItem)
        {
            try
            {
                bool success = _repository.AddTask(taskItem);

                if (success)
                {
                    LoadTasksInList();
                }
                else
                {
                    MessageBox.Show("Не удалось добавить задачу.", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            OpenAddPanel();
        }

        // диаграмма
        private void Diagram()
        {
            if (AllTasks.Count == 0)
            {
                plotView1.Model = null;
                return;
            }

            try
            {
                // поле для модельки
                var model = new PlotModel {
                    Padding = new OxyThickness(20),
                    Background = OxyColor.FromRgb(98, 148, 112) };

                // данные
                int completed = AllTasks.Count(t => t.IsCompleted);
                int notCompleted = AllTasks.Count(t => !t.IsCompleted);

                // пончик
                var pieSeries = new PieSeries { 
                    StrokeThickness = 2.0, // рамка между слайсами
                    InsideLabelPosition = 0.8, // надписи внутри
                    AngleSpan = 360, 
                    StartAngle = 0 };

                // IsExploded = true - выдран из круга 
                if (completed > 0) pieSeries.Slices.Add(new PieSlice("Выполнены", completed) { IsExploded = true, Fill = OxyColors.Green });
                if (notCompleted > 0) pieSeries.Slices.Add(new PieSlice("Не выполнены", notCompleted) { Fill = OxyColors.Orange });

                model.Series.Add(pieSeries);

                plotView1.Model = model;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в воспроизведении графика:\n{ex.Message}\n\nStack:\n{ex.StackTrace}", "Ошибка");
                plotView1.Model = null;
            }
        }




    }


}


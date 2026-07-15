using System;
using System.Collections.Generic;
using Npgsql;

namespace TAskManager
{
    public class TaskRepository
    {
        private string _connectionString;

        public TaskRepository(string connectionString)
        {
            _connectionString = connectionString; // передали строку подключения 
        }

        // все задачи в лист 
        public List<TaskItem> GetAllTasks()
        {
            var tasks = new List<TaskItem>();

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var sql = "SELECT id, title, description, deadline, is_completed FROM public.tasks ORDER BY id Desc";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var task = new TaskItem
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? "-" : reader.GetString(2),
                            Deadline = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3),
                            IsCompleted = reader.GetBoolean(4)
                        };
                        tasks.Add(task);
                    }
                }
            }
            return tasks;
        }

        // id задачи для передачи 
        public TaskItem GetTaskById(int id)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var sql = "SELECT id, title, description, deadline, is_completed FROM public.tasks WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TaskItem
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Description = reader.IsDBNull(2) ? "-" : reader.GetString(2),
                                Deadline = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3),
                                IsCompleted = reader.GetBoolean(4)
                            };
                        }
                    }
                }
            }
            return null; 
        }

        // удаление
        public bool DeleteTask(int id)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var sql = "DELETE FROM public.tasks WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    int rowsAffected = cmd.ExecuteNonQuery(); // 1 или 0
                    return rowsAffected > 0; // true если удалено 
                }
            }
        }

        // обновление
        public bool UpdateTask(TaskItem task)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var sql = @"UPDATE public.tasks 
                            SET title = @title, description = @description, 
                                deadline = @deadline, is_completed = @isCompleted 
                            WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("title", task.Title);
                    cmd.Parameters.AddWithValue("description", string.IsNullOrEmpty(task.Description) ? (object)DBNull.Value : task.Description);

                    if (task.Deadline.HasValue)
                        cmd.Parameters.AddWithValue("deadline", task.Deadline);
                    else
                        cmd.Parameters.AddWithValue("deadline", DBNull.Value);

                    cmd.Parameters.AddWithValue("isCompleted", task.IsCompleted);
                    cmd.Parameters.AddWithValue("id", task.Id);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        // добавление 
        public bool AddTask(TaskItem task)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var sql = @"INSERT INTO public.tasks (title, description, deadline, is_completed, created_at) 
                            VALUES (@title, @description, @deadline, @isCompleted, @createdAt)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("title", task.Title);
                    cmd.Parameters.AddWithValue("description", string.IsNullOrEmpty(task.Description) ? (object)DBNull.Value : task.Description);

                    if (task.Deadline.HasValue)
                        cmd.Parameters.AddWithValue("deadline", task.Deadline.Value);
                    else
                        cmd.Parameters.AddWithValue("deadline", DBNull.Value);

                    cmd.Parameters.AddWithValue("isCompleted", task.IsCompleted);
                    cmd.Parameters.AddWithValue("createdAt", task.CreatedAt);

                    // проверка успешности sql запроса. если больше 0, то ок
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}
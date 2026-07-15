using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAskManager
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? Deadline { get; set; }
        //public bool IsOverdue()
        //{
        //    if (!Deadline.HasValue)
        //    {
        //        return false;
        //    }
        //    return Deadline.Value < DateTime.Today;
        //}
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

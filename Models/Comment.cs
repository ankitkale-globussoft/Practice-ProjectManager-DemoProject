using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_ProjectManager.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public string Message { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;

        public int TaskItemId { get; set; }

        public TaskItem TaskItem { get; set; }

    }
}

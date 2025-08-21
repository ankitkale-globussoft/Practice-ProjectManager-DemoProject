using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_ProjectManager.Models
{
    public enum TaskStatus
    {
        ToDo,
        InProgress,
        InReview,
        Completed
    }

    public enum PriorityLevel
    {
        VeryHigh,
        High,
        Medium,
        Least,
        VeryLeast
    }

    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string AssignedTo { get; set; }

        public PriorityLevel Priority { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }

        public string Description { get; set; }

        public TaskStatus Status { get; set; } = TaskStatus.ToDo;

        public int ProjectId { get; set; }
        public Project Project { get; set; }

        public List<Comment> Comments { get; set; }

        public int CreatedById { get; set; }
        public User CreatedBy { get; set; }
    }
}

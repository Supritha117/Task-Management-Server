using System;
using DomainTaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Domain.Models
{
    public class TaskEntry
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public double HoursWorked { get; set; }
        public DomainTaskStatus Status { get; set; } = DomainTaskStatus.Pending;

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}

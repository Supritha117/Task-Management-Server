using System;

namespace TaskManagement.Application.DTOs
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public double HoursWorked { get; set; }
        public string Status { get; set; } = "Pending";
        public int UserId { get; set; }
    }
}

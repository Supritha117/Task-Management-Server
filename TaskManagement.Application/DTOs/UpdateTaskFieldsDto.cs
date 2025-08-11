namespace TaskManagement.Application.DTOs
{
    public class UpdateTaskFieldsDto
    {
        public string? Title { get; set; }
        public DateTime Date { get; set; }
        public int HoursWorked { get; set; }
    }
}

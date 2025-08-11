using System.Collections.Generic;

namespace TaskManagement.Domain.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public Role? Role { get; set; } 
        public ICollection<TaskEntry> Tasks { get; set; } = new List<TaskEntry>();
    }
}

using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Domain.Models;

namespace TaskManagement.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskEntry>> GetTasksByUserIdAsync(int userId);
        Task<IEnumerable<TaskEntry>> GetAllTasksAsync();
        Task<TaskEntry?> GetTaskByIdAsync(int id);
        Task AddTaskAsync(TaskEntry task);
        Task UpdateTaskAsync(TaskEntry task);
        Task DeleteTaskAsync(int id);
        Task SaveChangesAsync();
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Models;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;
        public TaskRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<TaskEntry>> GetTasksByUserIdAsync(int userId) =>
            await _context.Tasks.Where(t => t.UserId == userId).ToListAsync();

        public async Task<IEnumerable<TaskEntry>> GetAllTasksAsync() =>
            await _context.Tasks.Include(t => t.User).ToListAsync();

        public async Task<TaskEntry?> GetTaskByIdAsync(int id) =>
            await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        public async Task AddTaskAsync(TaskEntry task) => await _context.Tasks.AddAsync(task);

        public async Task UpdateTaskAsync(TaskEntry task)
        {
            _context.Tasks.Update(task);
            await Task.CompletedTask;
        }

        public async Task DeleteTaskAsync(int id)
        {
            var entity = await GetTaskByIdAsync(id);
            if (entity != null) _context.Tasks.Remove(entity);
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}

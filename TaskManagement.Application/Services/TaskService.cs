using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Models;
using TaskStatusAlias = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository taskRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TaskDto>> GetTasksByUserIdAsync(int userId)
        {
            var tasks = await _taskRepository.GetTasksByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _taskRepository.GetAllTasksAsync();
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int id)
        {
            var task = await _taskRepository.GetTaskByIdAsync(id);
            return task == null ? null : _mapper.Map<TaskDto>(task);
        }

        public async Task AddTaskAsync(TaskDto taskDto)
        {
            var task = _mapper.Map<TaskEntry>(taskDto);
            await _taskRepository.AddTaskAsync(task);
            await _taskRepository.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(TaskDto taskDto)
        {
            var task = _mapper.Map<TaskEntry>(taskDto);
            await _taskRepository.UpdateTaskAsync(task);
            await _taskRepository.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id)
        {
            await _taskRepository.DeleteTaskAsync(id);
            await _taskRepository.SaveChangesAsync();
        }

        public async Task UpdateTaskStatusAsync(int id, string status)
        {
            var task = await _taskRepository.GetTaskByIdAsync(id);
            if (task != null && Enum.TryParse<TaskStatusAlias>(status, true, out var newStatus))
            {
                task.Status = newStatus;
                await _taskRepository.UpdateTaskAsync(task);
                await _taskRepository.SaveChangesAsync();
            }
        }
    }
}

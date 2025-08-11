using AutoMapper;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Models;
using TaskStatusAlias = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Application.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<TaskEntry, TaskDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
            CreateMap<TaskDto, TaskEntry>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (TaskStatusAlias) System.Enum.Parse(typeof(TaskStatusAlias), src.Status)));
        }
    }
}

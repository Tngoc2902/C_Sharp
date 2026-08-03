using AutoMapper;
using TodoApp.Application.DTOs;
using TodoApp.Domain.Entities;

namespace TodoApp.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Root Task → TodoItemDto
            CreateMap<TodoItems, TodoItemDto>()
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()));
        }
    }
}

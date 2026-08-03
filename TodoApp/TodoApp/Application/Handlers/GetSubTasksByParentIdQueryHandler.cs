using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TodoApp.API.Mappings;
using TodoApp.Application.DTOs;
using TodoApp.Application.Queries;
using TodoApp.Infrastructure.Persistence;

namespace TodoApp.Application.Handlers
{
    public class GetSubTasksByParentIdQueryHandler : IRequestHandler<GetSubTasksByParentIdQuery, List<TodoItemDto>>
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public GetSubTasksByParentIdQueryHandler(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<TodoItemDto>> Handle(GetSubTasksByParentIdQuery request, CancellationToken cancellationToken)
        {
            var subtasks = await _context.TodoItems
                .Where(t => t.ParentId == request.ParentId)
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<TodoItemDto>>(subtasks);
        }
    }
}

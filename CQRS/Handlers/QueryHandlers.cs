using MediatR;
using CQRSRecordDemo.CQRS.Queries;
using CQRSRecordDemo.Data;
using CQRSRecordDemo.Models;
using System.Threading;

namespace CQRSRecordDemo.CQRS.Handlers;

public class QueryHandlers : IRequestHandler<GetTaskByIdQuery, TaskItem?>, IRequestHandler<GetAllTasksQuery, IEnumerable<TaskItem>>
{
    private readonly ITaskRepository _repo;
    public QueryHandlers(ITaskRepository repo) => _repo = repo;

    public async Task<TaskItem?> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetByIdAsync(request.Id);
    }

    public async Task<IEnumerable<TaskItem>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetAllAsync();
    }
}

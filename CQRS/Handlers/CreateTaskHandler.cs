using MediatR;
using CQRSRecordDemo.CQRS.Commands;
using CQRSRecordDemo.Data;
using CQRSRecordDemo.Models;
using System.Threading;

namespace CQRSRecordDemo.CQRS.Handlers;

public class CreateTaskHandler : IRequestHandler<CreateTaskCommand, TaskItem>
{
    private readonly ITaskRepository _repo;

    public CreateTaskHandler(ITaskRepository repo) => _repo = repo;

    public async Task<TaskItem> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var item = new TaskItem(Guid.NewGuid(), request.Name, request.Description, request.Assignee, request.Reviewer, request.Deadline);
        return await _repo.CreateAsync(item);
    }
}

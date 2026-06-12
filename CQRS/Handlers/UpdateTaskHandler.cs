using MediatR;
using CQRSRecordDemo.CQRS.Commands;
using CQRSRecordDemo.Data;
using CQRSRecordDemo.Models;
using System.Threading;

namespace CQRSRecordDemo.CQRS.Handlers;

public class UpdateTaskHandler : IRequestHandler<UpdateTaskCommand, bool>
{
    private readonly ITaskRepository _repo;
    public UpdateTaskHandler(ITaskRepository repo) => _repo = repo;

    public async Task<bool> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var item = new TaskItem(request.Id, request.Name, request.Description, request.Assignee, request.Reviewer, request.Deadline);
        return await _repo.UpdateAsync(item);
    }
}

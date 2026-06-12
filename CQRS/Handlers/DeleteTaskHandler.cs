using MediatR;
using CQRSRecordDemo.CQRS.Commands;
using CQRSRecordDemo.Data;
using System.Threading;

namespace CQRSRecordDemo.CQRS.Handlers;

public class DeleteTaskHandler : IRequestHandler<DeleteTaskCommand, bool>
{
    private readonly ITaskRepository _repo;
    public DeleteTaskHandler(ITaskRepository repo) => _repo = repo;

    public async Task<bool> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        return await _repo.DeleteAsync(request.Id);
    }
}

using MediatR;

namespace CQRSRecordDemo.CQRS.Commands;

public record UpdateTaskCommand(Guid Id, string Name, string Description, string Assignee, string Reviewer, DateTime Deadline) : IRequest<bool>;

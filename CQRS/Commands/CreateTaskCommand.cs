using MediatR;
using CQRSRecordDemo.Models;

namespace CQRSRecordDemo.CQRS.Commands;

public record CreateTaskCommand(string Name, string Description, string Assignee, string Reviewer, DateTime Deadline) : IRequest<TaskItem>;

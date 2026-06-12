using MediatR;
using CQRSRecordDemo.Models;

namespace CQRSRecordDemo.CQRS.Queries;

public record GetAllTasksQuery() : IRequest<IEnumerable<TaskItem>>;

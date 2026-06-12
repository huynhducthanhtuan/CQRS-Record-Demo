using MediatR;
using CQRSRecordDemo.Models;

namespace CQRSRecordDemo.CQRS.Queries;

public record GetTaskByIdQuery(Guid Id) : IRequest<TaskItem?>;

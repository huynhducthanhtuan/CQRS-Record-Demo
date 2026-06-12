using MediatR;

namespace CQRSRecordDemo.CQRS.Commands;

public record DeleteTaskCommand(Guid Id) : IRequest<bool>;

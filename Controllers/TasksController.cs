using Microsoft.AspNetCore.Mvc;
using MediatR;
using CQRSRecordDemo.CQRS.Commands;
using CQRSRecordDemo.CQRS.Queries;
using CQRSRecordDemo.Models;

namespace CQRSRecordDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<TaskItem>> Create(CreateTaskCommand cmd)
    {
        var created = await _mediator.Send(cmd);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, UpdateTaskCommand cmd)
    {
        if (id != cmd.Id) return BadRequest();
        var ok = await _mediator.Send(cmd);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var ok = await _mediator.Send(new DeleteTaskCommand(id));
        return ok ? NoContent() : NotFound();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskItem>> GetById(Guid id)
    {
        var item = await _mediator.Send(new GetTaskByIdQuery(id));
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetAll()
    {
        var items = await _mediator.Send(new GetAllTasksQuery());
        return Ok(items);
    }
}

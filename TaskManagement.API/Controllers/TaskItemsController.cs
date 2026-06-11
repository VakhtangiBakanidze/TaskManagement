using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskItemsController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;

    public TaskItemsController(ITaskItemService taskItemService)
    {
        _taskItemService = taskItemService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<TaskItemDto>>> GetAll(
        [FromQuery] QueryParametersDto parameters)
    {
        var result = await _taskItemService.GetAllAsync(parameters);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItemDto>> GetById(int id)
    {
        var task = await _taskItemService.GetByIdAsync(id);
        if (task == null) return NotFound($"Task {id} ვერ მოიძებნა");
        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskItemDto>> Create([FromBody] CreateTaskItemDto dto)
    {
        var created = await _taskItemService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TaskItemDto>> Update(int id, [FromBody] UpdateTaskItemDto dto)
    {
        var updated = await _taskItemService.UpdateAsync(id, dto);
        if (updated == null) return NotFound($"Task {id} ვერ მოიძებნა");
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _taskItemService.DeleteAsync(id);
        if (!result) return NotFound($"Task {id} ვერ მოიძებნა");
        return NoContent();
    }
}
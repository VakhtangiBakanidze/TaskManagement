using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<CommentDto>>> GetAll(
        [FromQuery] QueryParametersDto parameters)
    {
        var result = await _commentService.GetAllAsync(parameters);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CommentDto>> GetById(int id)
    {
        var comment = await _commentService.GetByIdAsync(id);
        if (comment == null) return NotFound($"Comment {id} ვერ მოიძებნა");
        return Ok(comment);
    }

    [HttpPost]
    public async Task<ActionResult<CommentDto>> Create([FromBody] CreateCommentDto dto)
    {
        var created = await _commentService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CommentDto>> Update(int id, [FromBody] UpdateCommentDto dto)
    {
        var updated = await _commentService.UpdateAsync(id, dto);
        if (updated == null) return NotFound($"Comment {id} ვერ მოიძებნა");
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _commentService.DeleteAsync(id);
        if (!result) return NotFound($"Comment {id} ვერ მოიძებნა");
        return NoContent();
    }
}
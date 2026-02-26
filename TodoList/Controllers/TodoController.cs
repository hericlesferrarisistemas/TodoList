using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoList.Data;
using TodoList.DTOs;
using TodoList.Models;

namespace TodoList.Controllers;

[ApiController]
[Route("[controller]")]

public class TodoController : Controller
{
    private TodoContext _context;
    public TodoController(TodoContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult> Get(int skip, int take)
    {
        var todos = await _context.Todos
            .Where(t => t.DeletedAt == null)
            .Select(t => new TodoResponseDto
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                Status = t.Status
            }).ToListAsync();

        return Ok(todos.Skip(skip).Take(take));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var todo = await _context.Todos
            .Where(t => t.Id == id && t.DeletedAt == null)
            .Select(t => new TodoResponseDto
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                Status = t.Status
            }).FirstOrDefaultAsync();
        if (todo == null)
        {
            return NotFound();
        }
        return Ok(todo);
    }

    [HttpPost]
    public async Task<ActionResult> Post(TodoRequestDto requestDto)
    {

       var todo = new Todo
       {
           Name = requestDto.Name,
           Description = requestDto.Description
       };

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { Id = todo.Id}, requestDto);
    }

    [HttpPatch("/finish/{id}")]
    public async Task<ActionResult> Patch(int id)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id);

        if (todo is null) return NotFound();
        if (todo.Status == StatusTodo.Finished) return BadRequest("The task is now complete");
        if (todo.DeletedAt is not null) return BadRequest("This task is now deleted");

        todo.Status = StatusTodo.Finished;

        await _context.SaveChangesAsync();

        return NoContent();

    }

}


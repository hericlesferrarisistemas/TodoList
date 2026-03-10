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

        return CreatedAtAction(nameof(GetById), new { Id = todo.Id }, requestDto);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null);

        if (todo == null) return NotFound();

        todo.DeletedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Put(int id, TodoRequestDto requestDto)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null);
        if (todo == null) return NotFound();

        todo.Name = requestDto.Name;
        todo.Description = requestDto.Description;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("/finish/{id}")]
    public async Task<ActionResult> Patch(int id)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null);

        if (todo is null) return NotFound();
        if (todo.Status == StatusTodo.Finished) return BadRequest("The task is now complete");
        if (todo.DeletedAt is not null) return BadRequest("This task is now deleted");
        if (todo.Status == StatusTodo.Created) return BadRequest("You cannot complete this task because its status is created");
        if (todo.Status == StatusTodo.Pending) return BadRequest("The task is paused. Start it and try again");

        todo.Status = StatusTodo.Finished;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("/start/{id}")]
    public async Task<ActionResult> PatchStart(int id)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null);

        if (todo is null) return NotFound();
        if (todo.Status == StatusTodo.Finished) return BadRequest("The task is now complete");
        if (todo.DeletedAt is not null) return BadRequest("This task is now deleted");
        if (todo.Status == StatusTodo.InProgress) return BadRequest("This task is already in progress");

        todo.Status = StatusTodo.InProgress;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("/pause/{id}")]
    public async Task<ActionResult> PatchPause(int id)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null);
        if (todo is null) return NotFound();
        if (todo.Status == StatusTodo.Finished) return BadRequest("The task is now complete");
        if (todo.DeletedAt is not null) return BadRequest("This task is now deleted");
        if (todo.Status == StatusTodo.Pending) return BadRequest("This task is already paused!");
        if (todo.Status == StatusTodo.Created) return BadRequest("The task has not yet started, so you can't pause it.");

        todo.Status = StatusTodo.Pending;

        await _context.SaveChangesAsync();

        return NoContent();
    }
}


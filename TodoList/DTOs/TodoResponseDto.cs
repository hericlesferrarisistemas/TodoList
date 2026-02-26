using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TodoList.Models;

namespace TodoList.DTOs;

public class TodoResponseDto
{
    public int Id { get; set;  }
    public string Name { get; set; }  = string.Empty;
    public string Description { get; set; } = string.Empty;
    public StatusTodo Status { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace TodoList.Models;

public class Todo
{
    [Key, Required]
    public int Id { get; init; }
    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? DeletedAt { get; set; }
    public StatusTodo Status { get; set; }
}

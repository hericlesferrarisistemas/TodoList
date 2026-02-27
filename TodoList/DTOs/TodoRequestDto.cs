using System.ComponentModel.DataAnnotations;

namespace TodoList.DTOs;

public class TodoRequestDto
{
    [Required, StringLength(50)]
    public string Name { get; set; }
    
    [Required, StringLength(500)]
    public string Description { get; set; }

}

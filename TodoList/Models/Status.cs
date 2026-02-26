using System.Text.Json.Serialization;

namespace TodoList.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StatusTodo
{
    Pending = 1,
    InProgress = 2,
    Finished = 3
}

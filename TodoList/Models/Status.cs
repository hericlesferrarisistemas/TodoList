using System.Text.Json.Serialization;

namespace TodoList.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StatusTodo
{
    Created = 0,
    Pending = 1,
    InProgress = 2,
    Finished = 3
}

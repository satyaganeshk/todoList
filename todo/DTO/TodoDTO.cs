using System.Text.Json.Serialization;
namespace todo.DTO
{
    public class TodoDTO
    {
        [JsonPropertyName("id")]
        public string? id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("isCompleted")]
        public bool IsCompleted { get; set; }

    }
}

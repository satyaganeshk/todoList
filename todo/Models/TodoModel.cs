using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace todo.Models
{
    public class TodoModel
    {
        [Required] public string id { get; set; }
        [Required]public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        [JsonIgnore]
        public string dType { get; set; }

        public TodoModel()
        {
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

    }
}

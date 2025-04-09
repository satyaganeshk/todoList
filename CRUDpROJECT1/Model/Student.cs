using Newtonsoft.Json;

namespace CosmosCrudDemo.Models
{
    public class Student
    {
        internal string id;

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("age")]
        public int Age { get; set; }

        [JsonProperty("course")]
        public string Course { get; set; }
    }
}

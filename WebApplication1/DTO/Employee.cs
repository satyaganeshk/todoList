using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Task_M.DTO
{
    public class EmployeeDTO
    {
        

        [JsonProperty(PropertyName = "Name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "Grade", NullValueHandling = NullValueHandling.Ignore)]
        public string Grade { get; set; }
    }
}

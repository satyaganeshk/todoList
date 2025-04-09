using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Task_M.Entity
{
    public class Employee
    {


        [JsonProperty(PropertyName = "active", NullValueHandling = NullValueHandling.Ignore)]
        public bool Active { get; set; }

        [JsonProperty(PropertyName = "archieved", NullValueHandling = NullValueHandling.Ignore)]
        public bool Archieved { get; set; }

        [JsonProperty(PropertyName = "version", NullValueHandling = NullValueHandling.Ignore)]
        public int Version { get; set; }

        [JsonProperty(PropertyName = "id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "uId", NullValueHandling = NullValueHandling.Ignore)]
        public string UId { get; set; }

        [JsonProperty(PropertyName = "Name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "Grade", NullValueHandling = NullValueHandling.Ignore)]
        public string Grade { get; set; }

        [JsonProperty(PropertyName = "updateBy", NullValueHandling = NullValueHandling.Ignore)]
        public string UpdateBy { get; set; }


        [JsonProperty(PropertyName = "updateByName", NullValueHandling = NullValueHandling.Ignore)]
        public string UpdateByName { get; set; }

        [JsonProperty(PropertyName = "updateOn", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime UpdateOn { get; set; }

        [JsonProperty(PropertyName = "createdBy", NullValueHandling = NullValueHandling.Ignore)]
        public string CreatedBy { get; set; }


        [JsonProperty(PropertyName = "documentType", NullValueHandling = NullValueHandling.Ignore)]
        public string DocumentType { get; set; }

        [JsonProperty(PropertyName = "createdByName", NullValueHandling = NullValueHandling.Ignore)]
        public string CreatedByName { get; set; }

        [JsonProperty(PropertyName = "createdOn", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime CreatedOn { get; set; }



    }
}

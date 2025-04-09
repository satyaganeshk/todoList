using Newtonsoft.Json;

public class StudentEntity
{
    [JsonProperty("id")]
    public string Id { get; set; }

    public string UId { get; set; }
    public string DocumentType { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
}

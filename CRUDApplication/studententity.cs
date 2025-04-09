using System.ComponentModel.DataAnnotations;

namespace CRUDApplication.Entity
{
    public class studententity
    {
        public int id { get; set; }
        [Required]
        public string name { get; set; }
        public int age { get; set; }
        [Required]
        public string phoneNumber { get; set; } = string.Empty;
        public string email { get; set; }
    }

}

using System.ComponentModel.DataAnnotations;

namespace Developer.Test.Web.Models
{
    public class User
    {
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]

        public string Surname { get; set; } = string.Empty;
        [Phone]
        [Required]

        public string CellPhoneNumber { get; set; } = string.Empty;
    }
}

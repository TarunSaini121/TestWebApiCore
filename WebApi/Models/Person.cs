using System.ComponentModel.DataAnnotations;

namespace WebApi.Models
{
    public class Person
    {
        
        public int Id { get; set; }
        [Required(ErrorMessage ="{0} is  a required field ")]
        [MinLength(3,ErrorMessage = "{0} must be atleat {1} character long")]
        [MaxLength(10, ErrorMessage = "{0} must be max {1} character long")]
        public string Name { get; set; }
        [EmailAddress(ErrorMessage ="Please use correct email address")]
        public string Email { get; set; }

    }
}

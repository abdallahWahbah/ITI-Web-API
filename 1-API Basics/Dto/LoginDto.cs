using System.ComponentModel.DataAnnotations;

namespace _1_API_Basics.Dto
{
    public class LoginDto
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
}

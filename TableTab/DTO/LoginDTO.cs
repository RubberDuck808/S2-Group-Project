using System.ComponentModel.DataAnnotations;

namespace DTO 
{
    public class LoginDTO
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        // Optional: "Remember Me" checkbox??
        // [Display(Name = "Remember me?")]
        // public bool RememberMe { get; set; }
    }
}
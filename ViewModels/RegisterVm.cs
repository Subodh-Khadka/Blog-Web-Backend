using System.ComponentModel.DataAnnotations;

namespace BlogWebApp.ViewModels
{
    public class RegisterVm
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }

        public string? Role { get; set; }
    }
}

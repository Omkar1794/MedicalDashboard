using System.ComponentModel.DataAnnotations;

namespace MedicalDashboard.DTOs
{
    public class RegisterDto
    {
        [Required] public string FullName { get; set; }
        [Required, EmailAddress] public string Email { get; set; }
        [Required] public string Gender { get; set; }
        [Required] public string PhoneNumber { get; set; }
        [Required] public string Password { get; set; }
    }
}

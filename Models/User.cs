using System.ComponentModel.DataAnnotations;

namespace MedicalDashboard.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required] public string FullName { get; set; }
        [Required, EmailAddress] public string Email { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        [Required] public string PasswordHash { get; set; }
        public string ProfileImagePath { get; set; } = "/uploads/default-avatar.png";
    }
}

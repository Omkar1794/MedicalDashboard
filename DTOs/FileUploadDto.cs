using System.ComponentModel.DataAnnotations;

namespace MedicalDashboard.DTOs
{
    public class FileUploadDto
    {
        [Required] public string FileType { get; set; }
        [Required] public string FileName { get; set; }
        [Required] public IFormFile File { get; set; }
    }
}

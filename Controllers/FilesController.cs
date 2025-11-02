using MedicalDashboard.Data;
using MedicalDashboard.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace MedicalDashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public FilesController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] string fileType, [FromForm] string fileName, [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var uploadsPath = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsPath);

            var filePath = Path.Combine(uploadsPath, Guid.NewGuid() + Path.GetExtension(file.FileName));

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            var userId = 1; // For now, replace with real user from auth session
            var newFile = new MedicalFile { FileName = fileName, FileType = fileType, FilePath = filePath, UserId = userId };

            _db.MedicalFiles.Add(newFile);
            await _db.SaveChangesAsync();

            return Ok(new { message = "File uploaded successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetFiles()
        {
            var files = await _db.MedicalFiles.ToListAsync();
            return Ok(files);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFile(int id)
        {
            var file = await _db.MedicalFiles.FindAsync(id);
            if (file == null) return NotFound();

            if (System.IO.File.Exists(file.FilePath))
                System.IO.File.Delete(file.FilePath);

            _db.MedicalFiles.Remove(file);
            await _db.SaveChangesAsync();

            return Ok("File deleted.");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
namespace FileHandlingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly string _uploadpath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
        [HttpPost("uploads")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File is empty");
            }
            var extentions = Path.GetExtension(file.FileName);
            var allowedExtentions = new[] { ".jpg", ".png", ".pdf" };
            if (!allowedExtentions.Contains(extentions.ToLower())) return BadRequest("Invalid file type.");
            var fileName = $"{Guid.NewGuid()}{extentions}";
            var filePath = Path.Combine(_uploadpath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";
            return Ok(new { message = "File uploaded successfully", url = fileUrl });
        }
        [HttpGet("download/{fileName}")]
        public IActionResult DownloadFile(string fileName)
        {
            var filePath = Path.Combine(_uploadpath, fileName);
            if (!System.IO.File.Exists(filePath)) return BadRequest("File not found");
            var bytes = System.IO.File.ReadAllBytes(filePath);
            return File(bytes, "application/octetstream", fileName);
        }
        [HttpPost("upload-multiple")]
        public async Task<IActionResult> UploadmultipleFiles(List<IFormFile> files)
        {
            if (files == null || files.Count == 0) return BadRequest("Files are empty");
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
            var uploadedFiles = new List<string>();
            long totalFileSize = 5*1024*1024;
            foreach (var file in files)
            {
                if (file.Length > totalFileSize) return BadRequest($"File {file.FileName} exceeds the 5 MB size limit.");
                var extention = Path.GetExtension(file.FileName);
                var allowedExtentions = new[] { ".jpg", ".png", ".pdf", ".xlsx" };
                if (!allowedExtentions.Contains(extention.ToLower())) return BadRequest("Invalid File type");
                var fileName=$"{Guid.NewGuid()}{extention}";
                var filePath = Path.Combine(uploadPath, fileName);
                using(var stream=new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";
                uploadedFiles.Add(fileUrl); 
            }
            return Ok(new {message="Files Uploaded Successfully",url=uploadedFiles});
        }
    }
}

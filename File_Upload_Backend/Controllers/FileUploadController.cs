using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace File_Upload_Test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            try
            {
                Console.WriteLine(file.FileName);
                if (file == null || file.Length == 0)
                {
                    return BadRequest("No file uploaded");
                }

                var permittedExtensions = new[] { ".pdf", ".png" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (string.IsNullOrEmpty(fileExtension) || !permittedExtensions.Contains(fileExtension))
                {
                    return BadRequest("Invalid file format");
                }

                var uniqueFilename = $"{Guid.NewGuid()}{fileExtension}";
                var targetPath = "./Files/";
                Directory.CreateDirectory(targetPath);
                var saveFilePath = Path.Combine(targetPath, uniqueFilename);

                using (var stream = new FileStream(saveFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return Ok("File upload successful");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }
    }
}

using System;
using System.IO;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Authorization;
using Coursefeedback.Authorization;
using Coursefeedback.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Abp.UI;

namespace Coursefeedback.Web.Host.Controllers
{
    [Route("api/feedback-files")]
    [AbpMvcAuthorize(PermissionNames.Pages_Feedbacks)]
    public class FeedbackFilesController : CoursefeedbackControllerBase
    {
        private static readonly string[] AllowedExtensions = new[] { ".pdf", ".png", ".jpg", ".jpeg" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        private readonly IWebHostEnvironment _environment;

        public FeedbackFilesController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(MaxFileSizeBytes)]
        public async Task<UploadProofFileOutput> UploadAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new UserFriendlyException("File was not provided.");
            }

            if (file.Length > MaxFileSizeBytes)
            {
                throw new UserFriendlyException("File is too large.");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (Array.IndexOf(AllowedExtensions, extension) < 0)
            {
                throw new UserFriendlyException("Unsupported file type.");
            }

            var uploadsFolder = Path.Combine(_environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", "feedback");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = $"/uploads/feedback/{uniqueFileName}";

            return new UploadProofFileOutput
            {
                FileName = file.FileName,
                FilePath = relativePath,
                FileUrl = relativePath
            };
        }

        public class UploadProofFileOutput
        {
            public string FileName { get; set; } = string.Empty;
            public string FilePath { get; set; } = string.Empty;
            public string FileUrl { get; set; } = string.Empty;
        }
    }
}


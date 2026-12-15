using Microsoft.Identity.Client;
using MVC_project.Abstractions;

namespace MVC_project.Services
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];
        private readonly ILogger _logger;
        private IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        private string GetFolderPath(string FolderName)
        {
            return Path.Combine(_env.ContentRootPath, FolderName);
        }
        public bool Delete(string FileName, string FolderName)
        {
            if(string.IsNullOrEmpty(FileName) || string.IsNullOrEmpty(FolderName))
            {
                return false;
            }
            try
            {
                var FilePath = Path.Combine(GetFolderPath(FolderName), FileName);
                if(!File.Exists(FilePath))
                {
                    return false;
                }
                else
                {
                    File.Delete(FilePath);
                    return true;
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete file {FileName}");
                return false;
            }
        }

        public (Stream FileStream, string ContentType)? GetFile(string FileName, string FolderName)
        {
            if (string.IsNullOrEmpty(FileName) || string.IsNullOrEmpty(FolderName))
            {
                return null;
            }
            var FilePath = Path.Combine(GetFolderPath(FolderName), FileName);
            if (!File.Exists(FilePath))
            {
                return null;
            }
            else
            {
                var ContentType = Path.GetExtension(FileName).ToLower() switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    _ => "application/octet-stream"
                };
                var fs = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                return (fs, ContentType);
            }
        }

        public async Task<string?> UploadAsync(Stream FileStream, string FileName, string FolderName, CancellationToken ct = default)
        {
            if(FileStream is null || !FileStream.CanRead || FileStream.Length == 0)
            {
                return null;
            }
            if (FileStream.Length > MaxFileSize)
                return null;

            var extension = Path.GetExtension(FileName).ToLowerInvariant();
            if(string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"Reject to upload extension {extension} is not allowed");
                return null;
            }
            var FolderPath = GetFolderPath(FolderName);
            Directory.CreateDirectory(FolderPath);
            var StoredFileName = $"{Guid.NewGuid()}{extension}";
            var FilePath = Path.Combine(FolderPath, StoredFileName);
            try
            {
                await using var fs = new FileStream(FilePath, FileMode.CreateNew, FileAccess.Write);
                await FileStream.CopyToAsync(fs, ct);
                return StoredFileName;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"Failed to Upload File {FileName}");
                return null;
            }
        }
    }
}

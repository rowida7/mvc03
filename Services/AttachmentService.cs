using Microsoft.VisualBasic.FileIO;

namespace mvc03.Services.Contract
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private readonly string[] AllowedExtensions = [".png", ".jpg", ".jpeg"];
        private ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _environment;

        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }



        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead)
                return null!;

            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning($"File Must be Maximum 5MB");
                return null!;
            }

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"File type is not supported ");
                return null!;
            }

            var fullFolderPath = Path.Combine(_environment.ContentRootPath, folderName);
            Directory.CreateDirectory(fullFolderPath);

            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(fullFolderPath, storedFileName);


            try
            {
                await using var fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;
            }
            catch (Exception)
            {
                _logger.LogError($"Can't Upload File {storedFileName}");
                return null!;
            }


        }

        public bool DeleteAsync(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return false;

            try
            {
                var folderPath = Path.Combine(_environment.ContentRootPath, folderName);
                var filePath = Path.Combine(folderPath, Path.GetFileName(fileName));

                if (!File.Exists(filePath))
                    return false;

                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed To Remove File");
                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return null;

            var folderPath = Path.Combine(_environment.ContentRootPath, folderName);
            var filePath = Path.Combine(folderPath, Path.GetFileName(fileName));
            var extension = Path.GetExtension(fileName);
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, contentType);

        }
    }
}

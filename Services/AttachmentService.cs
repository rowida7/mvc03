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
            if(string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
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
            catch(Exception)
            {
                _logger.LogError($"Can't Upload File {storedFileName}");
                return null!;
            }
                 
            
        }
    }
}

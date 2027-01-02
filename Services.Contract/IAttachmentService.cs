namespace mvc03.Services.Contract
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);
        bool DeleteAsync(string fileName, string folderName);
        (Stream stream , string contentType)? GetFile(string fileName, string folderName);
    }
}

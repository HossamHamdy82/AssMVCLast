namespace MVC_project.Abstractions
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream FileStream, string FileName, string FolderName, CancellationToken ct = default);
        bool Delete(string FileName, string FolderName);
        (Stream FileStream, string ContentType)? GetFile(string FileName, string FolderName);
    }
}

namespace GymMangmentSystemDemo_02.Service.Contract
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream filestream, string filename, string foldername, CancellationToken ct);
        bool Delete(string filename, string foldername);
        (Stream stream, string contentType)? GetFile(string filename, string foldername);
    }
}

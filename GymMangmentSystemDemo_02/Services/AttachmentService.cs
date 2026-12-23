using GymMangmentSystemDemo_02.Service.Contract;

namespace GymMangmentSystemDemo_02.Services
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowExtensions = [".jpg", ".png", ".jpeg"]; 
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger,IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }
   
        public async Task<string?> UploadAsync(Stream filestream, string filename, string foldername, CancellationToken ct)
        {
            if (filestream is null || !filestream.CanRead)
                return null;

            if (filestream.Length > MaxFileSize)
            {
                _logger.LogWarning($"Rejected Upload file too large:{filestream.Length}");
                return null;
            }
            var extension = Path.GetExtension(filename.ToLowerInvariant());
            if (string.IsNullOrEmpty(extension) || !AllowExtensions.Contains(extension))
            {
                _logger.LogWarning($"Extension invalid:{extension}");
                return null;
            }
            var uploadfolder = Path.Combine(_env.ContentRootPath, foldername);
            Directory.CreateDirectory(uploadfolder);
            var storedfilename = $"{Guid.NewGuid()}{extension}";
            var filepath = Path.Combine(uploadfolder, storedfilename);
            try
            {
                await using var fs = new FileStream(filepath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await filestream.CopyToAsync(fs, ct);
                return storedfilename;
            }
            catch(Exception)

            {
                _logger.LogError($"failed to Upload{filename}");
                return null;
            }
        }
        public bool Delete(string filename, string foldername)
        {
            if (string.IsNullOrEmpty(filename) || string.IsNullOrEmpty(foldername))
                return false;

            try
            {
                var folderpath = Path.Combine(_env.ContentRootPath, foldername);
                var filePath = Path.Combine(folderpath, Path.GetFileName(filename));

                if (!File.Exists(filePath))
                    return false;

                File.Delete(filePath);
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogWarning(ex, "Failed to remove file from server");
                return false;
            }

        }

        public (Stream stream, string contentType)?GetFile(string filename, string foldername)
        {
            if (string.IsNullOrEmpty(filename) || string.IsNullOrEmpty(foldername))
                return null;

            var folderpath = Path.Combine(_env.ContentRootPath, foldername);
            var filePath = Path.Combine(folderpath, Path.GetFileName(filename));

            if (!File.Exists(filePath))
                return null;

            var extension = Path.GetExtension(filename);
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
               _ => "application/octet-stream"

            };

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            return (stream, contentType);




        }

    }
}

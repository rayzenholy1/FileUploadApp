namespace FileUploadApp.Services;

public interface IFileService
{
    Task<(string storedFileName, string contentType, long fileSize)> SaveFileAsync(IFormFile file, string subfolder);
    void DeleteFile(string storedFileName, string subfolder);
    string GetFileUrl(string storedFileName, string subfolder, HttpRequest request);
    bool IsValidImage(IFormFile file);
}

public class FileService : IFileService
{
    private readonly IWebHostEnvironment _env;
    private readonly string[] _allowedImageTypes = { "image/jpeg", "image/png", "image/webp", "image/gif" };
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    public FileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public bool IsValidImage(IFormFile file)
    {
        if (file.Length == 0 || file.Length > MaxFileSizeBytes)
            return false;

        if (!_allowedImageTypes.Contains(file.ContentType.ToLower()))
            return false;

        return true;
    }

    public async Task<(string storedFileName, string contentType, long fileSize)> SaveFileAsync(IFormFile file, string subfolder)
    {
        var uploadPath = Path.Combine(_env.WebRootPath, "uploads", subfolder);

        if (!Directory.Exists(uploadPath))
            Directory.CreateDirectory(uploadPath);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var storedFileName = $"{Guid.NewGuid()}{extension}";
        var fullPath = Path.Combine(uploadPath, storedFileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return (storedFileName, file.ContentType, file.Length);
    }

    public void DeleteFile(string storedFileName, string subfolder)
    {
        var filePath = Path.Combine(_env.WebRootPath, "uploads", subfolder, storedFileName);

        if (File.Exists(filePath))
            File.Delete(filePath);
    }

    public string GetFileUrl(string storedFileName, string subfolder, HttpRequest request)
    {
        return $"{request.Scheme}://{request.Host}/uploads/{subfolder}/{storedFileName}";
    }
}

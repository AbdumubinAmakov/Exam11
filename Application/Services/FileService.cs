using Application.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Application.Services;

public class FileService : IFileService
{
    private readonly IWebHostEnvironment _env;

    private readonly string[] _allowedContentTypes =
    {
        "image/jpeg",
        "image/png"
    };

    private const long MaxFileSize = 5 * 1024 * 1024;

    public FileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string?> UploadAsync(IFormFile file, string folderName)
    {
        if (file == null || file.Length == 0)
            return null;

        if (file.Length > MaxFileSize)
            return null;

        if (!_allowedContentTypes.Contains(file.ContentType))
            return null;

        var webRootPath = _env.WebRootPath;

        if (string.IsNullOrWhiteSpace(webRootPath))
            webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        var uploadsFolder = Path.Combine(webRootPath, "uploads", folderName);

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return Path.Combine(folderName, fileName).Replace("\\", "/");
    }

    public Task<bool> DeleteAsync(string filePath)
    {
        var webRootPath = _env.WebRootPath;

        if (string.IsNullOrWhiteSpace(webRootPath))
            webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        var fullPath = Path.Combine(webRootPath, "uploads", filePath);

        if (!File.Exists(fullPath))
            return Task.FromResult(false);

        File.Delete(fullPath);
        return Task.FromResult(true);
    }
}
namespace WebApplication1.Services;

public interface IFileService
{
    Task<string?> SaveAsync(IFormFile? file, string folder);
    void Delete(string? path);
}

public class FileService(IWebHostEnvironment env) : IFileService
{
    public async Task<string?> SaveAsync(IFormFile? file, string folder)
    {
        if (file is null || file.Length == 0)
        {
            return null;
        }

        var uploads = Path.Combine(env.WebRootPath, folder.Trim('/'));
        Directory.CreateDirectory(uploads);

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var name = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploads, name);

        await using var stream = File.Create(fullPath);
        await file.CopyToAsync(stream);

        return $"/{folder.Trim('/')}/{name}";
    }

    public void Delete(string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        var safeRelative = path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(env.WebRootPath, safeRelative);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}

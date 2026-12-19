namespace Meleh.API.Services;

public class ImageStorage(IWebHostEnvironment environment, ILogger<ImageStorage> logger)
{
    public const long MaxImageSize = 5 * 1024 * 1024;

    public async Task<string?> SaveAsync(IFormFile image)
    {
        if (image.Length == 0 || image.Length > MaxImageSize) return null;
        using var buffer = new MemoryStream();
        await image.CopyToAsync(buffer);
        var bytes = buffer.ToArray();
        string? extension = GetExtension(bytes);
        if (extension == null) return null;
        var directory = Path.Combine(environment.WebRootPath, "Images");
        Directory.CreateDirectory(directory);
        var name = Path.ChangeExtension(Path.GetRandomFileName(), extension);
        await File.WriteAllBytesAsync(Path.Combine(directory, name), bytes);
        return name;
    }

    // Удалять можно только файл этой API-папки, не произвольный путь из URL.
    public void Delete(string? url, HostString host)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || !uri.Authority.Equals(host.Value, StringComparison.OrdinalIgnoreCase)
            || !uri.AbsolutePath.StartsWith("/Images/", StringComparison.Ordinal)) return;
        var name = Uri.UnescapeDataString(uri.AbsolutePath["/Images/".Length..]);
        if (string.IsNullOrEmpty(name) || name.Contains('/') || name.Contains('\\') || name is "." or "..") return;
        try { File.Delete(Path.Combine(environment.WebRootPath, "Images", name)); }
        catch (IOException ex) { logger.LogWarning(ex, "Не удалось удалить старое изображение {FileName}", name); }
        catch (UnauthorizedAccessException ex) { logger.LogWarning(ex, "Нет доступа к старому изображению {FileName}", name); }
    }

    private static string? GetExtension(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return ".png";
        if (bytes.StartsWith(new byte[] { 255, 216, 255 })) return ".jpg";
        if (bytes.StartsWith("GIF87a"u8) || bytes.StartsWith("GIF89a"u8)) return ".gif";
        if (bytes.Length >= 12 && bytes[..4].SequenceEqual("RIFF"u8) && bytes.Slice(8, 4).SequenceEqual("WEBP"u8)) return ".webp";
        return null;
    }
}

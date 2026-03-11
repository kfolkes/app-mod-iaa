// MIGRATION: WebForms static image handler → REST API with Blob Storage backend
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly ILogger<MediaController> _logger;

    public MediaController(IConfiguration config, ILogger<MediaController> logger)
    {
        _config = config;
        _logger = logger;
    }

    // MIGRATION: /Pics/{filename} static file → GET /api/media/{filename}
    [HttpGet("{fileName}")]
    [Authorize(Policy = "Reader")]
    public async Task<IActionResult> GetImage(string fileName, CancellationToken ct = default)
    {
        var connectionString = _config.GetConnectionString("BlobStorage");
        if (string.IsNullOrEmpty(connectionString))
        {
            // Fallback: serve from local wwwroot/images during development
            var localPath = Path.Combine("wwwroot", "images", fileName);
            if (!System.IO.File.Exists(localPath))
                return NotFound();
            var contentType = GetContentType(fileName);
            var stream = System.IO.File.OpenRead(localPath);
            return File(stream, contentType);
        }

        var blobClient = new BlobClient(connectionString, "product-images", fileName);
        if (!await blobClient.ExistsAsync(ct))
            return NotFound();

        var download = await blobClient.DownloadStreamingAsync(cancellationToken: ct);
        return File(download.Value.Content, download.Value.Details.ContentType);
    }

    [HttpPost]
    [Authorize(Policy = "MediaAdmin")]
    [RequestSizeLimit(10 * 1024 * 1024)] // 10MB max
    public async Task<IActionResult> UploadImage(
        IFormFile file, CancellationToken ct = default)
    {
        if (file.Length == 0) return BadRequest("Empty file");

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp" };
        if (!allowedTypes.Contains(file.ContentType))
            return BadRequest("Only JPEG, PNG, and WebP images are allowed");

        var connectionString = _config.GetConnectionString("BlobStorage");
        if (string.IsNullOrEmpty(connectionString))
        {
            // Dev fallback: save locally
            var localDir = Path.Combine("wwwroot", "images");
            Directory.CreateDirectory(localDir);
            var localPath = Path.Combine(localDir, file.FileName);
            using var stream = System.IO.File.Create(localPath);
            await file.CopyToAsync(stream, ct);
            return Ok(new { url = $"/api/media/{file.FileName}" });
        }

        var containerClient = new BlobContainerClient(connectionString, "product-images");
        await containerClient.CreateIfNotExistsAsync(cancellationToken: ct);
        var blob = containerClient.GetBlobClient(file.FileName);
        await blob.UploadAsync(file.OpenReadStream(), overwrite: true, cancellationToken: ct);

        _logger.LogInformation("Uploaded image: {FileName} ({Size} bytes)", file.FileName, file.Length);
        return Ok(new { url = blob.Uri.ToString() });
    }

    private static string GetContentType(string fileName) => Path.GetExtension(fileName).ToLower() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => "application/octet-stream"
    };
}

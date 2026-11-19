using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UploadController(
    IWebHostEnvironment environment,
    EcommerceDbContext dbContext) : ControllerBase
{
    //أقصى حجم مسموح للصورة هو 5 ميجابايت عشان محدش يرفع ملفات ضخمة تملى هارد السيرفر
    private const long MaxFileSize = 5 * 1024 * 1024;

    //مسموح فقط بالامتدادات دي
    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".gif" }; 

    //Documentation
    [HttpPost("banner")]
    [RequestSizeLimit(MaxFileSize)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxFileSize)]
    [Consumes("multipart/form-data")]
    [EndpointSummary("Upload a banner image")]
    [EndpointDescription("Uploads a JPG, PNG, or GIF banner image and returns its stored filename.")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]

    //عملية الرفع صورة البانر
    public async Task<IActionResult> UploadBannerImage(
        IFormFile? file,
        [FromForm] string? imageName,
        CancellationToken cancellationToken)
    {
        return await UploadImageAsync("banners", file, imageName, cancellationToken);
    }

    //Documentation
    [HttpPost("product")]
    [RequestSizeLimit(MaxFileSize)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxFileSize)]
    [Consumes("multipart/form-data")]
    [EndpointSummary("Upload a product image")]
    [EndpointDescription("Uploads a JPG, PNG, or GIF image for an existing product.")]
    [ProducesResponseType(typeof(ProductImageUploadResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]

    //عملية الرفع صورة المنتج
    public async Task<IActionResult> UploadProductImage(
        [Required] IFormFile? image,
        [Required, FromForm(Name = "image_name")] string? imageName,
        [Required, FromForm(Name = "product_id")] int? productId,
        CancellationToken cancellationToken)
    {
        if (productId is null or <= 0)
        {
            return BadRequest("product_id must be a positive product ID.");
        }

        if (!await dbContext.Products.AnyAsync(product => product.ProductId == productId, cancellationToken))
        {
            return NotFound("The specified product was not found.");
        }

        return await UploadImageAsync("products", image, imageName, cancellationToken, productId);
    }


    //رفع الصورة و الاعدادات الخاصة بها
    private async Task<IActionResult> UploadImageAsync(
        string imageType,
        IFormFile? file,
        string? imageName,
        CancellationToken cancellationToken,
        int? productId = null)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("A non-empty image file is required.");
        }

        if (file.Length > MaxFileSize)
        {
            return BadRequest("The image must be 5 MB or smaller.");
        }

        if (string.IsNullOrWhiteSpace(imageName) ||
            imageName.Length > 100 ||
            !imageName.All(character =>
                char.IsAsciiLetterOrDigit(character) || character is '-' or '_'))
        {
            return BadRequest("imageName must contain only letters, numbers, hyphens, or underscores.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(extension))
        {
            return BadRequest("Only JPG, JPEG, PNG, and GIF images are allowed.");
        }

//عشان نضمن إن المجرى ده يتقفل ويتدمر من الذاكرة تلقائياً فور ما نخلص قراءة عشان ما يحصلش تسريب في موارد السيرفر
        await using (var content = file.OpenReadStream())
        {
            //هنا حددنا حد أدنى للبايتات اللي لازم نقراها حسب نوع الصورة؛ ملفات الـ PNG بتتحقق من أول 8 بايتات، بينما باقي الصور (مثل الـ JPG والـ GIF) بتحتاج نقرا أول 3 إلى 6 بايتات بس عشان نتاكد من هويتها.
            var signature = new byte[8];
            var minimumBytes = extension.Equals(".png", StringComparison.OrdinalIgnoreCase) ? 8 : 3;
            //الأمر السحري ده بيقرا البايتات الفعلية من جوه محتوى الملف بناءً على الحد الأدنى المطلوب، وبيخزنها جوه مصفوفة
            var bytesRead = await content.ReadAtLeastAsync(
                signature,
                minimumBytes,
                throwOnEndOfStream: false,
                cancellationToken);

            //هنا بناخد البايتات اللي قرناها ونبعتها لدالة الفحص لو طلعوا مش مطابقيـن للبايتات الحقيقية المعروفة عالمياً للنوع ده، بيرفض الملف فوراً ويقول للعميل: "الملف ده كداب ومحتواه مش بينتمي للنوع ده!
            if (!HasValidSignature(extension, signature, bytesRead))
            {
                return BadRequest("The uploaded file content does not match its image type.");
            }
        }

        var fileName = imageName + extension.ToLowerInvariant();
        var uploadsDirectory = productId is null
            ? Path.Combine(environment.ContentRootPath, "Images", imageType)
            : Path.Combine(environment.ContentRootPath, "Images", imageType, productId.Value.ToString());
        Directory.CreateDirectory(uploadsDirectory);
        var imagePath = Path.Combine(uploadsDirectory, fileName);

        try
        {
            await using var destination = new FileStream(
                imagePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true);
            await file.CopyToAsync(destination, cancellationToken);
        }
        catch (IOException) when (System.IO.File.Exists(imagePath))
        {
            return Conflict("An image with this name already exists.");
        }

        if (productId is not null)
        {
            var imageUrl = $"/images/{imageType}/{productId.Value}/{fileName}";
            dbContext.ProductImages.Add(new Ecommerce.Api.Entities.ProductImage
            {
                ProductId = productId.Value,
                ImageName = imageName,
                ImageUrl = imageUrl
            });

            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                System.IO.File.Delete(imagePath);
                throw;
            }

            return Ok(new ProductImageUploadResponse(productId.Value, imageName, imageUrl));
        }

        return Ok(fileName);
    }

    private static bool HasValidSignature(string extension, byte[] signature, int bytesRead)
    {
        if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
        {
            return bytesRead >= 8 &&
                signature.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        }

        if (extension.Equals(".gif", StringComparison.OrdinalIgnoreCase))
        {
            return bytesRead >= 6 &&
                (signature.AsSpan(0, 6).SequenceEqual("GIF87a"u8) ||
                 signature.AsSpan(0, 6).SequenceEqual("GIF89a"u8));
        }

        return bytesRead >= 3 &&
            signature[0] == 0xFF &&
            signature[1] == 0xD8 &&
            signature[2] == 0xFF;
    }
}

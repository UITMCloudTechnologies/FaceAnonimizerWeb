using System.Security.Claims;
using FaceAnonimizer.Web.Models;
using FaceAnonimizer.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaceAnonimizer.Web.Controllers;

[Authorize]
public class AnonimizationController(
    IBlobStorageReaderService blobStorageReaderService,
    IBlobStorageWriterService blobStorageWriterService,
    AnonimizationCosmosDbService anonimizationCosmosDbService,
    ServiceBusQueueService serviceBusQueueService)
    : Controller
{
    private readonly List<string> _allowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".avif", ".webp"];

    private const long MaxTotalSize = 100 * 1024 * 1024;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var anonymizations = await anonimizationCosmosDbService.GetAnonymizationsByUserIdAsync(userId);

        var viewModel = anonymizations
            .OrderByDescending(a => a.DateRequested)
            .Select(a => new AnonimizationViewModel
            {
                Id = a.Id,
                Name = a.Name,
                DateRequested = a.DateRequested,
                DateCompleted = a.DateCompleted,
                Status = a.Status,
                FileCount = a.InputFiles.Count,
                TotalSizeInKb = a.InputFiles.Sum(f => f.Size) / 1024.0
            })
            .ToList();

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult New() => View("Request", new AnonimizationRequestModel());

    [HttpPost]
    public async Task<IActionResult> Upload(AnonimizationRequestModel model)
    {
        var totalSize = model.Files?.Sum(x => x.Length) ?? 0;
        if (totalSize > MaxTotalSize)
            ModelState.AddModelError(nameof(model.Files), "Total file size exceeds 100 MB.");

        var extensions = model.Files?.Select(x => Path.GetExtension(x.FileName).ToLowerInvariant());
        if (extensions?.Any(x => !_allowedExtensions.Contains(x)) == true)
            ModelState.AddModelError(nameof(model.Files), "One of the files is not supported.");

        if (!ModelState.IsValid)
            return View("Request", model);

        var anonimization = new AnonimizationDbModel
        {
            Name = model.UploadName,
            DateRequested = DateTime.UtcNow,
            UserId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier),
            Status = "Requested"
        };

        foreach (var inputFile in model.Files!)
        {
            var inputAnonimizationFile = new AnonimizationFile
            {
                Id = $"{anonimization.Id}_{Guid.NewGuid()}",
                OriginalName = inputFile.FileName,
                Size = inputFile.Length
            };

            await blobStorageWriterService.UploadFileAsync(inputFile, inputAnonimizationFile.Id);

            anonimization.InputFiles.Add(inputAnonimizationFile);
        }

        await anonimizationCosmosDbService.CreateAnonimizationAsync(anonimization);
        await serviceBusQueueService.SendMessageAsync(anonimization.Id);

        return RedirectToAction("Index", "Anonimization");
    }

    public async Task<IActionResult> Details(string id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var anonymization = await anonimizationCosmosDbService.GetAnonymizationByIdAndUserIdAsync(id, userId);

        if (anonymization == null)
            return NotFound();

        var viewModel = new AnonimizationDetailsViewModel
        {
            AnonimizationName = anonymization.Name,
            DateRequested = anonymization.DateRequested,
            DateCompleted = anonymization.DateCompleted,
            Status = anonymization.Status,
            Files = anonymization.InputFiles.Select(file => new FileDetailViewModel
            {
                Id = file.Id,
                OriginalName = file.OriginalName,
                OriginalSize = file.Size,
                AnonymizedSize = anonymization.OutputFiles.FirstOrDefault(x=>x.OriginalName == file.OriginalName)?.Size,
                ThumbnailUrl = blobStorageReaderService.GetBlobSasUrl(file.Id),
                DownloadUrl = Url.Action("DownloadFile", new { blobName = file.Id, originalName = file.OriginalName })
            }).ToList()
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> DownloadFile(string blobName, string originalName)
    {
        try
        {
            var blobStream = await blobStorageReaderService.DownloadFileAsync(blobName);
            return File(blobStream, "application/octet-stream", originalName);
        }
        catch (FileNotFoundException)
        {
            return NotFound("File not found");
        }
    }
}
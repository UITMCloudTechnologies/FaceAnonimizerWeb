namespace FaceAnonimizer.Web.Models;

public class FileDetailViewModel
{
    public string Id { get; set; }
    public string OriginalName { get; set; }
    public long OriginalSize { get; set; }
    public long? AnonymizedSize { get; set; }
    public string ThumbnailUrl { get; set; }
    public string DownloadUrl { get; set; }
}
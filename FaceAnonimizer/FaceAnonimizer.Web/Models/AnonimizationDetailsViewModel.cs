namespace FaceAnonimizer.Web.Models;

public class AnonimizationDetailsViewModel
{
    public string AnonimizationName { get; set; }
    public DateTime DateRequested { get; set; }
    public DateTime? DateCompleted { get; set; }
    public string Status { get; set; }
    public List<FileDetailViewModel> Files { get; set; } = [];
}
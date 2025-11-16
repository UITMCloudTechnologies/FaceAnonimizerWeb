namespace FaceAnonimizer.Web.Models;

public class AnonimizationViewModel
{
    public string Id { get; set; }
    public string Name { get; set; }
    public DateTime DateRequested { get; set; }
    public DateTime? DateCompleted { get; set; }
    public string Status { get; set; }
    public int FileCount { get; set; }
    public double TotalSizeInKb { get; set; }
}
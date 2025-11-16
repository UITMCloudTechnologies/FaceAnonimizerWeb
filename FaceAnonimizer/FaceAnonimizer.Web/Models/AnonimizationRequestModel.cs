using System.ComponentModel.DataAnnotations;

namespace FaceAnonimizer.Web.Models;

public class AnonimizationRequestModel
{
    [Required(ErrorMessage = "Anonimization name is required")]
    public string UploadName { get; set; }

    [Required(ErrorMessage = "Add at least one file")]
    public List<IFormFile> Files { get; set; }
}
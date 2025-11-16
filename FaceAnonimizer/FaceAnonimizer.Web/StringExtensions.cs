namespace FaceAnonimizer.Web;

public static class StringExtensions
{
    public static string ToEnglish(this string value) =>
        value switch
        {
            "InProgress" => "In progress",
            "Requested" => "Requested",
            "Completed" => "Completed",
            _ => value
        };
}
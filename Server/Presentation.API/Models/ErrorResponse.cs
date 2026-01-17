namespace Presentation.API.Models
{
    public class ErrorResponse
    {
        public string Error { get; set; } = string.Empty;
        public string? Details { get; set; }
        public int StatusCode { get; set; }
    }
}

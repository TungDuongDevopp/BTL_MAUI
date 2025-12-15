namespace NganSach.Api.Models
{
    public class ApiError
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
    }
}

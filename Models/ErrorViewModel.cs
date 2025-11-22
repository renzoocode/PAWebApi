// ============================================================
// FILE: Models/ErrorViewModel.cs
// Create folder "Models" if it doesn't exist, then add this file
// ============================================================
namespace ProjectApplication.webapi.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
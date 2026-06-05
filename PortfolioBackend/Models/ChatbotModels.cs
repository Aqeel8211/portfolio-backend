using System;

namespace PortfolioBackend.Models
{
    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;
    }

    public class ChatResponse
    {
        public string Reply { get; set; } = string.Empty;
        public string Mode { get; set; } = "online"; // "online" or "offline"
        public bool Success { get; set; }
        public string? Error { get; set; }
    }

    public class DialogflowSettings
    {
        public string ProjectId { get; set; } = string.Empty;
        public string JsonPath { get; set; } = string.Empty;
        public string LanguageCode { get; set; } = "en";
    }
}
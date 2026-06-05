using System;
using System.Collections.Generic;
using System.Linq;

namespace PortfolioBackend.Services
{
    public class LocalAIService
    {
        private readonly Dictionary<string, Func<string, string>> _responseHandlers;
        private readonly List<string> _skills;
        private readonly List<ProjectInfo> _projects;

        public LocalAIService()
        {
            _skills = new List<string>
            {
                "ASP.NET MVC",
                "C#",
                "Entity Framework",
                "React",
                "JavaScript",
                "PostgreSQL",
                "SQL Server",
                "Bootstrap",
                "Tailwind CSS",
                ".NET Core Web API"
            };

            _projects = new List<ProjectInfo>
            {
                new ProjectInfo { Name = "Netflix-like Frontend", Description = "Designed a responsive frontend similar to Netflix interface" },
                new ProjectInfo { Name = "Full Stack Portfolio", Description = "This portfolio website with AI chatbot integration" },
                new ProjectInfo { Name = "Registration App", Description = "Full stack registration application with database integration" },
                new ProjectInfo { Name = "E-Commerce Platform", Description = "Full-stack e-commerce solution with payment integration" }
            };

            _responseHandlers = new Dictionary<string, Func<string, string>>
            {
                { "hello|hi|hey|greetings", (msg) => "Hello! 👋 I'm Muhammad Aqeel's virtual assistant. I can tell you about his skills, projects, experience, or education. What would you like to know?" },
                { "skill|technologies|tech stack|expertise|what can you do", (msg) => GetSkillsResponse() },
                { "project|work|developed|built|created|portfolio", (msg) => GetProjectsResponse() },
                { "education|study|university|college|degree", (msg) => "🎓 Muhammad Aqeel is currently in his 7th semester of BS Computer Science." },
                { "experience|years|background", (msg) => "💼 Muhammad Aqeel has experience in building web applications with .NET framework and modern JavaScript technologies." },
                { "contact|email|reach|hire", (msg) => "📧 You can contact Muhammad Aqeel through the contact form on this portfolio, email directly, or LinkedIn. He's available for freelance work and full-time opportunities!" },
                { "name|who are you|your name|about you", (msg) => "I'm Muhammad Aqeel's AI assistant. I can tell you all about his skills, projects, and experience in .NET development!" }
            };
        }

        public string GetResponse(string userMessage)
        {
            var message = userMessage.ToLowerInvariant();

            // Check each pattern
            foreach (var handler in _responseHandlers)
            {
                if (System.Text.RegularExpressions.Regex.IsMatch(message, handler.Key))
                {
                    return handler.Value(message);
                }
            }

            // Default response
            return "I can help you learn about Muhammad Aqeel's:\n\n" +
                   "• 💻 Technical skills\n" +
                   "• 🚀 Projects he's worked on\n" +
                   "• 🎓 Education\n" +
                   "• 💼 Experience\n" +
                   "• 📞 Contact information\n\n" +
                   "What would you like to know?";
        }

        private string GetSkillsResponse()
        {
            return $"Muhammad Aqeel specializes in:\n\n{string.Join("\n", _skills.Select(s => "• " + s))}";
        }

        private string GetProjectsResponse()
        {
            return $"Here are some projects he's worked on:\n\n{string.Join("\n\n", _projects.Select(p => $"• {p.Name}: {p.Description}"))}";
        }

        private class ProjectInfo
        {
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
        }
    }
}
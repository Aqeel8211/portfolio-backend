using System.Threading.Tasks;
using PortfolioBackend.Models;

namespace PortfolioBackend.Services
{
    public interface IDialogflowService
    {
        Task<ChatResponse> GetResponseAsync(string message, string sessionId);
    }
}
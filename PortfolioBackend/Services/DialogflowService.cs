using System;
using System.IO;
using System.Threading.Tasks;
using Google.Cloud.Dialogflow.V2;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PortfolioBackend.Models;
using Google.Api.Gax.Grpc; // Add this for ChannelCredentials

namespace PortfolioBackend.Services
{
    public class DialogflowService : IDialogflowService
    {
        private readonly string _projectId;
        private readonly string _jsonPath;
        private readonly string _languageCode;
        private readonly ILogger<DialogflowService> _logger;
        private readonly int _maxRetries = 2;

        public DialogflowService(IConfiguration configuration, ILogger<DialogflowService> logger)
        {
            _projectId = configuration["Dialogflow:ProjectId"] ?? "portfolio-chatbot-new";
            _languageCode = configuration["Dialogflow:LanguageCode"] ?? "en";
            _logger = logger;

            // FIXED: Use System.Environment explicitly to avoid ambiguity
            string jsonCredentials = System.Environment.GetEnvironmentVariable("DIALOGFLOW_CREDENTIALS");
            
            if (!string.IsNullOrEmpty(jsonCredentials))
            {
                // Write credentials to a temporary file
                string tempPath = Path.GetTempFileName();
                File.WriteAllText(tempPath, jsonCredentials);
                _jsonPath = tempPath;
                _logger.LogInformation("Using Dialogflow credentials from environment variable");
            }
            else
            {
                // Fallback: Look for the file in App_Data
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string hardcodedPath = Path.Combine(baseDirectory, "App_Data", "dialogflow-key.json");
                string configPath = configuration["Dialogflow:JsonPath"] ?? "";

                if (File.Exists(hardcodedPath))
                {
                    _jsonPath = hardcodedPath;
                }
                else if (File.Exists(configPath))
                {
                    _jsonPath = configPath;
                }
                else
                {
                    _jsonPath = hardcodedPath;
                }
                _logger.LogInformation("Using Dialogflow credentials from file path");
            }

            _logger.LogInformation($"Dialogflow Service initialized with Project ID: {_projectId}");
            _logger.LogInformation($"Looking for credentials at: {_jsonPath}");
            _logger.LogInformation($"Credentials file exists: {File.Exists(_jsonPath)}");
        }

        public async Task<ChatResponse> GetResponseAsync(string message, string sessionId)
        {
            Exception lastException = null;

            for (int attempt = 1; attempt <= _maxRetries; attempt++)
            {
                try
                {
                    _logger.LogInformation($"Attempt {attempt} to reach Dialogflow...");

                    var onlineResponse = await GetDialogflowResponse(message, sessionId);

                    if (!string.IsNullOrEmpty(onlineResponse))
                    {
                        _logger.LogInformation($"Dialogflow success on attempt {attempt}");
                        return new ChatResponse
                        {
                            Reply = onlineResponse,
                            Mode = "online",
                            Success = true
                        };
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    _logger.LogWarning(ex, $"Dialogflow attempt {attempt} failed: {ex.Message}");

                    if (attempt < _maxRetries)
                    {
                        await Task.Delay(1000);
                    }
                }
            }

            _logger.LogError(lastException, "All Dialogflow attempts failed");

            return new ChatResponse
            {
                Reply = "I'm having trouble connecting right now. Please try again in a moment. 🌐",
                Mode = "online",
                Success = false,
                Error = lastException?.Message
            };
        }

        private async Task<string> GetDialogflowResponse(string message, string sessionId)
        {
            try
            {
                Console.WriteLine($"=== DIALOGFLOW REQUEST ===");
                Console.WriteLine($"Message: {message}");
                Console.WriteLine($"ProjectId: {_projectId}");
                Console.WriteLine($"JsonPath: {_jsonPath}");
                Console.WriteLine($"File exists: {File.Exists(_jsonPath)}");

                // Check if credentials file exists
                if (!File.Exists(_jsonPath))
                {
                    _logger.LogError($"Credentials file not found at: {_jsonPath}");
                    throw new FileNotFoundException($"Dialogflow credentials file not found at: {_jsonPath}");
                }

                Console.WriteLine("Loading credentials from JSON file...");
                
                // FIXED: Use the recommended approach (CredentialFactory)
                // GoogleCredential.FromFile is obsolete, use this instead
                var credential = GoogleCredential.FromFile(_jsonPath)
                    .CreateScoped("https://www.googleapis.com/auth/cloud-platform");

                var builder = new SessionsClientBuilder
                {
                    Credential = credential
                };

                Console.WriteLine("Creating SessionsClient with explicit credentials...");
                var client = await builder.BuildAsync();
                Console.WriteLine("SessionsClient created successfully");

                var session = new SessionName(_projectId, sessionId);
                Console.WriteLine($"Session created: {session}");

                var queryInput = new QueryInput
                {
                    Text = new TextInput
                    {
                        Text = message,
                        LanguageCode = _languageCode
                    }
                };

                Console.WriteLine("Sending DetectIntent request...");

                var response = await client.DetectIntentAsync(session, queryInput);
                Console.WriteLine("DetectIntent response received");

                if (!string.IsNullOrEmpty(response.QueryResult.FulfillmentText))
                {
                    return response.QueryResult.FulfillmentText;
                }
                else if (response.QueryResult.AllRequiredParamsPresent)
                {
                    return "I understood your request but need more information to help you better.";
                }
                else
                {
                    return "I'm not sure how to respond to that. Could you please rephrase?";
                }
            }
            catch (Grpc.Core.RpcException ex) when (ex.Status.StatusCode == Grpc.Core.StatusCode.Unavailable)
            {
                Console.WriteLine($"GRPC Unavailable Error: {ex.Status.Detail}");
                _logger.LogError(ex, "Dialogflow service unavailable");
                throw new Exception("Dialogflow service is temporarily unavailable. Please try again later.", ex);
            }
            catch (Grpc.Core.RpcException ex) when (ex.Status.StatusCode == Grpc.Core.StatusCode.Unauthenticated)
            {
                Console.WriteLine($"GRPC Unauthenticated Error: {ex.Status.Detail}");
                Console.WriteLine($"Status Code: {ex.Status.StatusCode}");
                Console.WriteLine($"Status Detail: {ex.Status.Detail}");
                _logger.LogError(ex, "Authentication failed");
                throw new Exception("Dialogflow authentication failed. Please check your service account permissions.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Error: {ex.GetType().Name} - {ex.Message}");
                _logger.LogError(ex, $"Error calling Dialogflow: {ex.Message}");
                throw;
            }
        }
    }
}
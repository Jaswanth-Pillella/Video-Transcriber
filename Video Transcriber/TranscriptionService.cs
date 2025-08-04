using System.Text;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Video_Transcriber
{
    public class TranscriptionService
    {
        private static readonly string _apiKey;
        private static readonly string _apiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";
        //private static readonly HttpClient client = new HttpClient(); //suitable for future if i include bulk operations
        static TranscriptionService()
        {
            var builder = new ConfigurationBuilder().AddUserSecrets<TranscriptionService>();
            var config = builder.Build();
            _apiKey = config["GeminiApiKey"] ?? throw new InvalidOperationException("GeminiApiKey not found in user secrets");
        }
        public static async Task<string?> TranscribeAudio(string audioPath)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                throw new InvalidOperationException("API key is null or empty");
            }
            if (!File.Exists(audioPath))
            {
                throw new FileNotFoundException("Audio file not found", audioPath);
            }
            string prompt = "Transcribe the following audio to text in English.";
            //only for files less than 20mb base64 will work if greater than 20mb should use files API
            string base64Audio = Convert.ToBase64String(File.ReadAllBytes(audioPath));
            var request = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            new {text = prompt},
                            new
                            {
                                inlineData = new
                                {
                                    mimeType = "audio/mp3",
                                    data = base64Audio
                                }
                            }
                        }
                    }
                }
            };
            var json = JsonConvert.SerializeObject(request);
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("x-goog-api-key", _apiKey);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(_apiUrl, content);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error: {response.StatusCode}");
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Response: {errorContent}");
                return null;
            }
            else
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<GeminiResponse>(responseContent);
                var text = result?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;
                if (!string.IsNullOrEmpty(text))
                {
                    return text;
                }
                Console.WriteLine("transcription failed");
                return null;
            }
        }
    }

    public class GeminiResponse
    {
        [JsonProperty("candidates")]
        public List<Candidate>? Candidates { get; set; }
    }

    public class Candidate
    {
        [JsonProperty("content")]
        public Content? Content { get; set; }
    }

    public class Content
    {
        [JsonProperty("parts")]
        public List<Parts>? Parts { get; set; }
    }
    public class Parts
    {
        [JsonProperty("text")]
        public string? Text { get; set; }
    }
}
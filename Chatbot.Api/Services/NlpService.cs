using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Chatbot.Api.Models;

namespace Chatbot.Api.Services
{
    public class NlpService
    {
        private readonly string _apiKey;
        private readonly string _endpoint;
        private readonly string _model;
        private readonly HttpClient _http;

        public NlpService(IConfiguration config)
        {
            _apiKey = config["NLP:ApiKey"];
            _endpoint = config["NLP:Endpoint"];
            _model = config["NLP:Model"];

            _http = new HttpClient();
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        public async Task<NlpResult> ProcessAsync(string message)
        {
            var body = new
            {
                model = _model,
                messages = new[]
                {
                    new { role = "user", content = message }
                }
            };

            var json = JsonSerializer.Serialize(body);

            var request = new HttpRequestMessage(HttpMethod.Post, _endpoint);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            // Auth header already added in constructor

            var response = await _http.SendAsync(request);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Groq API Error: {response.StatusCode}\n{responseJson}");

            }

            using var doc = JsonDocument.Parse(responseJson);

            string reply = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return new NlpResult
            {
                Intent = "general",
                Reply = reply,
                Confidence = 1.0
            };
        }
    }
}

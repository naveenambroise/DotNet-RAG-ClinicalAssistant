using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace Services;

public class OpenAiClient
{
    private readonly HttpClient _http;
    private readonly string _key;

    public OpenAiClient(IConfiguration config)
    {
        _http = new HttpClient();
        _key = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? config["OPENAI_API_KEY"] ?? "";
        if (string.IsNullOrEmpty(_key))
            Console.WriteLine("Warning: OPENAI_API_KEY not set — LLM calls will fail.");
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _key);
    }

    public async Task<string> ChatAsync(string prompt)
    {
        var payload = new
        {
            model = "gpt-4o-mini",
            messages = new[] { new { role = "user", content = prompt } },
            temperature = 0.2
        };
        var resp = await _http.PostAsync("https://api.openai.com/v1/chat/completions",
            new StringContent(JsonConvert.SerializeObject(payload), System.Text.Encoding.UTF8, "application/json"));
        resp.EnsureSuccessStatusCode();
        var body = await resp.Content.ReadAsStringAsync();
        dynamic obj = JsonConvert.DeserializeObject(body)!;
        return (string)obj.choices[0].message.content;
    }

    public async Task<float[]> GetEmbeddingAsync(string text)
    {
        var payload = new { model = "text-embedding-3-small", input = text };
        var resp = await _http.PostAsync("https://api.openai.com/v1/embeddings",
            new StringContent(JsonConvert.SerializeObject(payload), System.Text.Encoding.UTF8, "application/json"));
        resp.EnsureSuccessStatusCode();
        var body = await resp.Content.ReadAsStringAsync();
        dynamic obj = JsonConvert.DeserializeObject(body)!;
        var arr = obj.data[0].embedding;
        return ((IEnumerable<object>)arr).Select(x => Convert.ToSingle(x)).ToArray();
    }
}

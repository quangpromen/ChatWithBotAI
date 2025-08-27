using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ChatWithGPT_WinForms.Services
{
    public class ChatService
    {
        private readonly HttpClient _http;

        public ChatService(string baseUrl)
        {
            _http = new HttpClient { BaseAddress = NormalizeBaseUri(baseUrl) };
        }

        private static Uri NormalizeBaseUri(string input)
        {
            // Mặc định nếu bỏ trống
            if (string.IsNullOrWhiteSpace(input)) input = "http://127.0.0.1:1234";
            input = input.Trim();

            // Bỏ dấu / cuối nếu có
            input = input.TrimEnd('/');

            // Đảm bảo có /v1
            if (!input.EndsWith("/v1", StringComparison.OrdinalIgnoreCase))
                input += "/v1";

            // Thêm / cuối để PostAsync("chat/completions") được
            input += "/";

            return new Uri(input);
        }

        // Gửi kèm lịch sử (role, content)
        public async Task<string> SendWithHistoryAsync(
            string modelName,
            string systemPrompt,
            IEnumerable<(string role, string content)> historyAndNew)
        {
            var msgs = new List<object> { new { role = "system", content = systemPrompt ?? "" } };
            foreach (var (role, content) in historyAndNew)
            {
                if (string.IsNullOrWhiteSpace(content)) continue;
                msgs.Add(new { role, content });
            }

            var req = new { model = modelName, messages = msgs };

            var contentHttp = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");
            var resp = await _http.PostAsync("chat/completions", contentHttp);
            var str = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode) return $"[Lỗi] {resp.StatusCode}: {str}";

            using var doc = JsonDocument.Parse(str);
            if (!doc.RootElement.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
                return "[Không có phản hồi]";

            var msg = choices[0].GetProperty("message");
            return msg.GetProperty("content").GetString()?.Trim() ?? "[Trống]";
        }
    }
}

using ChatWithGPT_WinForms.Model;
using ChatWithGPT_WinForms.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ChatWithGPT_WinForms.Presenters
{
    public class ChatPresenter
    {
        private readonly ChatHistoryService _history = new();
        private readonly ChatService _chat;

        public ChatPresenter(string baseUrl)
        {
            _chat = new ChatService(baseUrl);
        }

        public List<ChatSession> LoadSessions() => _history.LoadSessions();
        public ChatSession NewSession(string title = "Phiên mới") => _history.StartNewSession(title);
        public void SelectSession(int sessionId) => _history.SwitchSession(sessionId);
        public List<ChatMessage> LoadMessages(int sessionId) => _history.LoadMessages(sessionId);
        public void RenameSession(int sessionId, string title) => _history.RenameSession(sessionId, title);
        public void DeleteSession(int sessionId) => _history.DeleteSession(sessionId);

        // Gửi có history để bot nhớ
        public async Task<string> SendWithHistoryAsync(
            int sessionId, string modelName, string systemPrompt, string userInput, int historyLimit = 20)
        {
            var all = _history.LoadMessages(sessionId);
            var recent = all.OrderBy(m => m.Timestamp)
                            .TakeLast(historyLimit)
                            .Select(m => (m.Role, m.Content))
                            .ToList();

            recent.Add(("user", userInput));
            _history.SaveMessage("user", userInput);

            var reply = await _chat.SendWithHistoryAsync(modelName, systemPrompt, recent);

            _history.SaveMessage("assistant", reply);
            return reply;
        }
    }
}

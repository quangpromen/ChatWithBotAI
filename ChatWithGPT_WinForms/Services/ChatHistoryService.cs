using ChatWithGPT_WinForms.Data;
using ChatWithGPT_WinForms.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatWithGPT_WinForms.Services
{
    public class ChatHistoryService
    {
        private readonly ChatRepository _repo = new();
        public ChatSession? CurrentSession { get; private set; }

        public List<ChatSession> LoadSessions() => _repo.GetAllSessions();

        public ChatSession StartNewSession(string? title = null)
        {
            title ??= "Phiên mới";
            CurrentSession = _repo.CreateSession(title);
            return CurrentSession;
        }

        public void SwitchSession(int sessionId)
        {
            CurrentSession = new ChatSession { Id = sessionId };
        }

        public List<ChatMessage> LoadMessages(int sessionId)
            => _repo.GetMessages(sessionId);

        public void SaveMessage(string role, string content)
        {
            if (CurrentSession == null) return;
            _repo.AddMessage(new ChatMessage
            {
                Role = role,
                Content = content,
                SessionId = CurrentSession.Id,
                Timestamp = DateTime.UtcNow
            });

            // Nếu tiêu đề là "Phiên mới" -> đặt tiêu đề theo câu đầu user
            if (role == "user")
            {
                // Lấy 6-8 từ đầu làm nhan đề ngắn
                var title = content.Trim();
                if (title.Length > 100) title = title[..100];
                if (CurrentSession.Title == "Phiên mới")
                    _repo.RenameSession(CurrentSession.Id, title);
            }
        }

        public void RenameSession(int sessionId, string title)
            => _repo.RenameSession(sessionId, title);

        public void DeleteSession(int sessionId)
            => _repo.DeleteSession(sessionId);
    }
}

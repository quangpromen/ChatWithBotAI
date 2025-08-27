using ChatWithGPT_WinForms.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatWithGPT_WinForms.Data
{
    public class ChatRepository
    {
        public ChatSession CreateSession(string title)
        {
            using var db = new AppDbContext();
            var s = new ChatSession { Title = title };
            db.Sessions.Add(s);
            db.SaveChanges();
            return s;
        }

        public void RenameSession(int sessionId, string newTitle)
        {
            using var db = new AppDbContext();
            var s = db.Sessions.Find(sessionId);
            if (s == null) return;
            s.Title = newTitle;
            db.SaveChanges();
        }

        public void DeleteSession(int sessionId)
        {
            using var db = new AppDbContext();
            var s = new ChatSession { Id = sessionId };
            db.Sessions.Attach(s);
            db.Sessions.Remove(s);
            db.SaveChanges(); // sẽ xoá cascade messages
        }

        public List<ChatSession> GetAllSessions()
        {
            using var db = new AppDbContext();
            return db.Sessions
                     .OrderByDescending(x => x.CreatedAt)
                     .ToList();
        }

        public List<ChatMessage> GetMessages(int sessionId)
        {
            using var db = new AppDbContext();
            return db.Messages
                     .Where(m => m.SessionId == sessionId)
                     .OrderBy(m => m.Timestamp)
                     .ToList();
        }

        public void AddMessage(ChatMessage msg)
        {
            using var db = new AppDbContext();
            db.Messages.Add(msg);
            db.SaveChanges();
        }
    }
}

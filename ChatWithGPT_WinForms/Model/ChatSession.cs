using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatWithGPT_WinForms.Model
{
    public class ChatSession
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<ChatMessage>? Messages { get; set; }
    }
}

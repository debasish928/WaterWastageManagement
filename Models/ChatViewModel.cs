using System;
using System.Collections.Generic;

namespace ChatBotWebApp.Models
{
    public class ChatMessage
    {
        public string Sender { get; set; } // "User" or "Bot"
        public string Text { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class ChatViewModel
    {
        public string Message { get; set; }
        public string Response { get; set; }
        public List<ChatMessage> History { get; set; } = new List<ChatMessage>();
    }
}

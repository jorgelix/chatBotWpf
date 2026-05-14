using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chatBotWpf
{
    internal class ChatMessage
    {
        
        public string Sender { get; set; }

        
        public string Message { get; set; }

        public DateTime TimeSent { get; set; }

        
        // It sets the sender and message, and records the current time automatically
        public ChatMessage(string sender, string message)
        {
            Sender = sender;
            Message = message;
            TimeSent = DateTime.Now;
        }

     
        //  hours and minutes in 24 hour format 
        public string FormatMessage()
        {
            return $"[{TimeSent:HH:mm}] {Sender}: {Message}";
        }
    }
}

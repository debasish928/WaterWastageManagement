using ChatBotWebApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.Json.Serialization;

namespace WebAppChatBot.Controllers
{
    public class ChatController : Controller
    {
        IConfiguration _config;
        public ChatController(IConfiguration config)
        {
            _config = config;
        }

        // GET: Chat - Renders the initial view and loads history from session
        public ActionResult Index()
        {
            var model = new ChatViewModel();
            var historyJson = HttpContext.Session.GetString("ChatHistory");
            if (!string.IsNullOrWhiteSpace(historyJson))
            {
                try
                {
                    model.History = JsonConvert.DeserializeObject<List<ChatMessage>>(historyJson) ?? new List<ChatMessage>();
                }
                catch
                {
                    model.History = new List<ChatMessage>();
                }
            }
            return View(model);
        }

        // POST: Chat - Handles user submission and API communication, updates history and session
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ChatViewModel model)
        {
            // Restore existing history from session so we can append to it
            var historyJson = HttpContext.Session.GetString("ChatHistory");
            if (!string.IsNullOrWhiteSpace(historyJson))
            {
                try
                {
                    model.History = JsonConvert.DeserializeObject<List<ChatMessage>>(historyJson) ?? new List<ChatMessage>();
                }
                catch
                {
                    model.History = new List<ChatMessage>();
                }
            }

            if (model.History == null)
                model.History = new List<ChatMessage>();

            // Validation: Ensure the user didn't submit an empty text box
            if (string.IsNullOrWhiteSpace(model.Message))
            {
                ModelState.AddModelError("", "Please type a message.");
                return View(model);
            }

            // Add user message to history
            model.History.Add(new ChatMessage { Sender = "User", Text = model.Message, Timestamp = DateTime.Now });

            // Authentication credential for Google Cloud Services
            string apiKey = _config["ExternalServices:ApiKey"]?.ToString() ?? string.Empty;

            // System prompt instructions telling the AI how to behave
            string prompt = "You are a helpful AI assistant. Answer the user's message clearly and politely.\n\n" + model.Message;

            // Target API endpoint
            string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key=" + apiKey;

            var requestBody = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };

            string jsonData = JsonConvert.SerializeObject(requestBody);

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";

                using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(jsonData);
                }

                string responseText;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        responseText = reader.ReadToEnd();
                    }
                }

                dynamic result = JsonConvert.DeserializeObject(responseText);

                if (result.candidates != null && result.candidates[0].content.parts[0].text != null)
                {
                    model.Response = result.candidates[0].content.parts[0].text.ToString();
                }
                else
                {
                    model.Response = "No response could be generated.";
                }
            }
            catch (Exception ex)
            {
                model.Response = "Error: " + ex.Message;
            }

            // Add bot response to history and persist
            model.History.Add(new ChatMessage { Sender = "Bot", Text = model.Response, Timestamp = DateTime.Now });
            HttpContext.Session.SetString("ChatHistory", JsonConvert.SerializeObject(model.History));

            // Clear the textarea after the message has been processed
            model.Message = string.Empty;

            return View(model);
        }
    }
}

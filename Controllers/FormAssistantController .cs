using WaterWastageManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using WaterWastageManagement.Models;

namespace FormAsitance.Controllers
{
    public class FormAssistantController : Controller
    {
        IConfiguration _config;
        public FormAssistantController(IConfiguration config)
        {
            _config = config;
        }
        public ActionResult Index()
        {
            return View(new FormAssistantViewModel());
        }

        // POST: FormAssistant - Intercepts state configurations to prompt external models
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(FormAssistantViewModel model)
        {
            // Fallback Boundary Validation
            if (string.IsNullOrWhiteSpace(model.Prompt))
            {
                ModelState.AddModelError("", "Please describe what you want to generate.");
                return View(model);
            }

            // Authentication credential key for Google Cloud platforms
            string apiKey = _config["ExternalServices:ApiKey"]?.ToString() ?? string.Empty;

            // Enforcing safe fallback defaults for unselected option controls
            if (string.IsNullOrWhiteSpace(model.Tone))
            {
                model.Tone = "Professional";
                model.Tone = "Frindly";
            }

            // String framing optimization to guarantee contextual style consistency
            string finalPrompt =
                "Generate well-written text for use in a form, email, or application. " +
                "Tone: " + model.Tone + ". " +
                "User request: " + model.Prompt;

            // Direct target endpoint path utilizing the lightweight gemini-2.5-flash processing network
            string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key=" + apiKey;

            // Structuring an anonymous dynamic collection matching Gemini's multi-layered nested JSON specification
            var requestBody = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = finalPrompt } } }
                }
            };

            // Convert object trees to standardized JSON serialization strings
            string jsonData = JsonConvert.SerializeObject(requestBody);

            try
            {
                // Instantiate explicit HTTP communication boundaries
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";

                // Streams payload structures outbound down across the transmission line 
                using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(jsonData);
                }

                string responseText;
                // Capture incoming message arrays out from the active network response stream
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        responseText = reader.ReadToEnd();
                    }
                }

                // Unpack flat text patterns back into addressable structured objects dynamically
                dynamic result = JsonConvert.DeserializeObject(responseText);

                // Deep traversal verification sequence ensuring safe content structural node isolation
                if (result.candidates != null && result.candidates[0].content.parts[0].text != null)
                {
                    model.Output = result.candidates[0].content.parts[0].text.ToString();
                }
                else
                {
                    model.Output = "No content could be generated.";
                }
            }
            catch (Exception ex)
            {
                // Standard exception intercept formatting to help students visually debug key faults inside production environments
                model.Output = "Error: " + ex.Message;
            }

            // Return updated structural objects directly back to the visual rendering engine 
            return View(model);
        }

    }
}


namespace WaterWastageManagement.Models
{
    public class FormAssistantViewModel
    {
        // Tracks what specific context details the user needs generated
        public string Prompt { get; set; }
        // Tracks tone context instructions: Formal, Friendly, orProfessional
        public string Tone { get; set; }
        // Receives and stores the text block parsed out from the GeminiAPI payload
        public string Output { get; set; }
    }
}

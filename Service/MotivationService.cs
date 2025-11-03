namespace MotivationAgent.Service
{
    public class MotivationService
    {
        public string GenerateResponse(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return "Please tell me how you're feeling so I can motivate you 😊";

            message = message.ToLower();

            if (message.Contains("tired"))
                return "Don’t give up! Rest a bit, then rise stronger 💪";
            if (message.Contains("sad"))
                return "It’s okay to feel down sometimes. Remember — your story isn’t over 🌈";
            if (message.Contains("happy"))
                return "That’s awesome! Keep spreading good vibes 🌟";
            if (message.Contains("angry"))
                return "Take a deep breath. Calmness gives you control 🧘‍♂️";

            return "Keep going, you’re doing great 🚀";
        }
    }
}

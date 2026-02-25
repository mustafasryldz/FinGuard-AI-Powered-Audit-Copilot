namespace FinGuard.Infrastructure.Services
{
    public class AiSettingsManager
    {
        // Varsayılan olarak sistem Cloud (Gemini) ile başlar
        public bool UseLocalAi { get; set; } = false;
    }
}

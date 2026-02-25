using FinGuard.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace FinGuard.Infrastructure.Services
{
    public class AiAuditService : IAiAuditService
    {
        private readonly string _apiKey;
        private readonly AiSettingsManager _settings;
        private static readonly HttpClient _httpClient = new HttpClient();

        public AiAuditService(IConfiguration configuration, AiSettingsManager settings)
        {
            _apiKey = configuration["AiSettings:GeminiApiKey"] ?? "";
            _settings = settings; // Arayüzden gelen butona göre karar verecek
        }

        public async Task<(int RiskScore, string Analysis, bool IsFlagged)> AnalyzeTransactionAsync(string description, decimal amount, string userFullName)
        {
            var prompt = $@"
                Sen bir banka müfettişisin (Fraud Detection AI). Görevin kara para aklama (AML) ve yasa dışı bahis tespiti yapmaktır.
                Sen acımasız bir banka müfettişisin. 

                KURALLAR:
                1. Eğer açıklamada 'bahis', 'yasa dışı', 'illegal', 'dark web', 'fidye', 'kara para', 'şike', 'dolandırıcılık' gibi kelimeler geçiyorsa Risk Skoru KESİNLİKLE 80-100 arası olmalı ve IsFlagged true olmalıdır.
                2. Ticari ödemeler (tasarım, yazılım, danışmanlık, maaş) ve gündelik işlemler (yemek, kira, borç) tutarı ne olursa olsun GÜVENLİDİR. Risk Skoru 0-20 arası olmalıdır.
                3. Tutarın eksi (-) veya artı (+) olması sadece paranın yönünü belirtir. Sadece tutara bakarak bir işlemi şüpheli olarak İŞARETLEME.
                4. Bireysel ödemelerde tutarın miktarı 100.000 altındaysa GÜVENLİDİR.

                İşlem Detayları:
                Müşteri: {userFullName}
                Tutar: {amount} TL
                Açıklama: {description}

                Lütfen SADECE aşağıdaki formatta JSON dön:
                {{
                    ""RiskScore"": 0-100 arası sayı, 
                    ""Analysis"": ""Kısa analiz metni"",
                    ""IsFlagged"": true/false
                }}";

            // Şalter kontrolü! Hangi beyin kullanılacak?
            if (_settings.UseLocalAi)
            {
                return await AnalyzeWithOllamaAsync(prompt);
            }
            else
            {
                return await AnalyzeWithGeminiAsync(prompt);
            }
        }

        private async Task<(int RiskScore, string Analysis, bool IsFlagged)> AnalyzeWithGeminiAsync(string prompt)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";
            var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };

            try
            {
                var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(url, content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode) return (0, "Gemini API Reddedildi.", false);

                using var jsonDoc = JsonDocument.Parse(responseString);
                var responseText = jsonDoc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString()?.Trim();

                return ParseJsonResponse(responseText);
            }
            catch (Exception ex) { return (0, $"Gemini Hatası: {ex.Message}", false); }
        }

        private async Task<(int RiskScore, string Analysis, bool IsFlagged)> AnalyzeWithOllamaAsync(string prompt)
        {
            try
            {
                // Bilgisayarındaki Lokal Ollama servisine istek atıyoruz
                var requestBody = new
                {
                    model = "llama3", // Bilgisayarına kurduğun modele göre (llama3, phi3 vb.) değiştirebilirsin
                    prompt = prompt,
                    stream = false,
                    format = "json" // Lokal LLM'i JSON dönmeye zorluyoruz
                };

                var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("http://localhost:11434/api/generate", content);

                if (!response.IsSuccessStatusCode) return (0, "Ollama yanıt vermiyor (Açık mı?).", false);

                var responseString = await response.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(responseString);
                var responseText = jsonDoc.RootElement.GetProperty("response").GetString()?.Trim();

                return ParseJsonResponse(responseText);
            }
            catch (Exception ex) { return (0, $"Lokal AI Hatası: {ex.Message} (Lütfen Ollama'yı başlatın)", false); }
        }

        // Ortak JSON Temizleme Metodu
        private (int RiskScore, string Analysis, bool IsFlagged) ParseJsonResponse(string? responseText)
        {
            if (string.IsNullOrEmpty(responseText)) return (0, "AI'dan boş yanıt döndü.", false);

            responseText = responseText.Replace("```json", "").Replace("```", "").Trim();
            int s = responseText.IndexOf('{'), e = responseText.LastIndexOf('}');
            if (s != -1 && e != -1 && e > s) responseText = responseText.Substring(s, e - s + 1);

            var auditResult = JsonSerializer.Deserialize<AuditResultDto>(responseText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (auditResult != null) return (auditResult.RiskScore, auditResult.Analysis, auditResult.IsFlagged);

            return (0, "JSON dönüştürme hatası.", false);
        }

        private class AuditResultDto
        {
            public int RiskScore { get; set; }
            public string Analysis { get; set; } = string.Empty;
            public bool IsFlagged { get; set; }
        }
    }
}
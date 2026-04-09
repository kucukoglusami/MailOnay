using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MailOtpLibrary
{
    public class OpenAiService
    {
        private readonly string _apiKey;
        private static readonly HttpClient _http = new HttpClient();

        public OpenAiService(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task<string> GenerateMailBodyAsync(string recipientName, string otpCode, string appName)
        {
            string prompt = $@"
Aşağıdaki bilgilerle Türkçe, profesyonel ve kısa bir doğrulama maili yaz:
- Alıcı adı: {recipientName}
- Uygulama adı: {appName}
- OTP kodu: {otpCode}
- Kodun geçerlilik süresi: 10 dakika
Sadece mail gövdesini yaz, konu satırı yazma. Samimi ama kurumsal bir dil kullan.";

            return await CallGroqAsync(prompt);
        }

        public async Task<string> AnalyzeOtpAttemptAsync(string email, string enteredCode, bool wasCorrect)
        {
            string prompt = $@"
Bir kullanıcı OTP doğrulama denemesi yaptı:
- E-posta: {email}
- Girilen kod: {enteredCode}
- Sonuç: {(wasCorrect ? "DOĞRU" : "YANLIŞ")}
Bu girişim hakkında 1-2 cümleyle kısa bir güvenlik notu yaz. Türkçe.";

            return await CallGroqAsync(prompt);
        }

        private async Task<string> CallGroqAsync(string userMessage)
        {
            var requestBody = new
            {
                model = "llama-3.3-70b-versatile",   // Groq'un ücretsiz modeli
                messages = new[]
                {
                    new { role = "system", content = "Sen profesyonel bir yazılım asistanısın." },
                    new { role = "user",   content = userMessage }
                },
                max_tokens = 400
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            // Sadece bu URL değişti
            var response = await _http.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Groq API hatası: {responseJson}");

            var parsed = JObject.Parse(responseJson);
            return parsed["choices"][0]["message"]["content"].ToString().Trim();
        }
    }
}

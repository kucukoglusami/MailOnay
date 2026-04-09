using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace MailOtpLibrary
{
    /// Form projenizden sadece bu sınıfı kullanın.
    public class OtpManager
    {
        private readonly OpenAiService _ai;
        private readonly MailService _mail;
        private readonly OtpService _otp;

        private readonly string _appName;

        public OtpManager(string openAiApiKey, string gmailAddress, string gmailAppPassword, string appName)
        {
            _ai = new OpenAiService(openAiApiKey);
            _mail = new MailService(gmailAddress, gmailAppPassword);
            _otp = new OtpService();
            _appName = appName;
        }

        public async Task SendOtpAsync(string toEmail, string toName)
        {
            string code = _otp.GenerateAndStore(toEmail);
            string mailBody = await _ai.GenerateMailBodyAsync(toName, code, _appName);

            string htmlBody = $"<p>{mailBody.Replace("\n", "<br/>")}</p>";

            await _mail.SendAsync(toEmail, toName, $"{_appName} - Doğrulama Kodunuz", htmlBody);
        }

        public async Task<VerifyResult> VerifyOtpAsync(string email, string enteredCode)
        {
            OtpResult result = _otp.Verify(email, enteredCode);
            bool success = result == OtpResult.Success;

            string aiNote = await _ai.AnalyzeOtpAttemptAsync(email, enteredCode, success);

            return new VerifyResult
            {
                Result = result,
                Success = success,
                AiNote = aiNote
            };
        }
    }

    public class VerifyResult
    {
        public OtpResult Result { get; set; }
        public bool Success { get; set; }
        public string AiNote { get; set; }
    }
}

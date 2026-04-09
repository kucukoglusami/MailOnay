using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MailOtpLibrary
{
    public class OtpService
    {
        private static readonly Dictionary<string, (string Code, DateTime Expiry)> _store
            = new Dictionary<string, (string, DateTime)>();

        private static readonly Random _rng = new Random();

        public string GenerateAndStore(string email)
        {
            string code = _rng.Next(100000, 999999).ToString();
            _store[email.ToLower()] = (code, DateTime.UtcNow.AddMinutes(10));
            return code;
        }

        public OtpResult Verify(string email, string inputCode)
        {
            string key = email.ToLower();

            if (!_store.ContainsKey(key))
                return OtpResult.NotFound;

            var entry = _store[key];

            if (DateTime.UtcNow > entry.Expiry)
            {
                _store.Remove(key);
                return OtpResult.Expired;
            }

            if (entry.Code != inputCode.Trim())
                return OtpResult.WrongCode;

            _store.Remove(key); // tek kullanım
            return OtpResult.Success;
        }
    }

    public enum OtpResult
    {
        Success,
        WrongCode,
        Expired,
        NotFound
    }
}


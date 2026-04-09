using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using System.Security.Cryptography.X509Certificates;
using MailKit.Security;
using MimeKit;

namespace MailOtpLibrary
{
    public class MailService
    {
        private readonly string _senderEmail;
        private readonly string _appPassword;

        public MailService(string senderEmail, string appPassword)
        {
            _senderEmail = senderEmail;
            _appPassword = appPassword;
        }

        public async Task SendAsync(string toEmail, string toName, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Doğrulama Sistemi", _senderEmail));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = htmlBody };

            using (var client = new SmtpClient())
            {
                // Sertifika doğrulama hatasını atla
                client.ServerCertificateValidationCallback =
                    (sender, certificate, chain, errors) => true;

                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_senderEmail, _appPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }
    }
}

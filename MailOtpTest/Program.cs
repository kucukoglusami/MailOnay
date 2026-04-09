using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using MailOtpLibrary;

namespace MailOtpTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunTest().GetAwaiter().GetResult();
        }

        static async Task RunTest()
        {
            var manager = new OtpManager(
                openAiApiKey: ConfigurationManager.AppSettings["OpenAiApiKey"],
                gmailAddress: ConfigurationManager.AppSettings["GmailAddress"],
                gmailAppPassword: ConfigurationManager.AppSettings["GmailAppPassword"],
                appName: ConfigurationManager.AppSettings["AppName"]
            );

            Console.Write("Test e-posta adresin: ");
            string email = Console.ReadLine();

            Console.Write("Adın: ");
            string name = Console.ReadLine();

            Console.WriteLine("\nKod gönderiliyor...");
            try
            {
                await manager.SendOtpAsync(email, name);
                Console.WriteLine("Mail gönderildi! Gelen kutunu kontrol et.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Hata: " + ex.Message);
                Console.ReadKey();
                return;
            }

            Console.Write("\nMaildeki kodu gir: ");
            string code = Console.ReadLine();

            Console.WriteLine("\nDoğrulanıyor...");
            try
            {
                var result = await manager.VerifyOtpAsync(email, code);

                if (result.Success)
                    Console.WriteLine("DOĞRU KOD!");
                else
                    Console.WriteLine($"Sonuç: {result.Result}");

                Console.WriteLine("\nAI Notu: " + result.AiNote);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Hata: " + ex.Message);
            }

            Console.WriteLine("\nBitti. Çıkmak için bir tuşa bas.");
            Console.ReadKey();
        }

    }
}

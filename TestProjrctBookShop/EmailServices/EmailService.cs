using MailKit.Net.Smtp;
using MimeKit;

namespace TestProjrctBookShop.EmailServices
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Haitham", "haithamalgobery5@gmail.com"));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            message.Body = new TextPart("plain")
            {
                Text = body
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(_config["SMTP:Host"], int.Parse(_config["SMTP:Port"]), false);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}

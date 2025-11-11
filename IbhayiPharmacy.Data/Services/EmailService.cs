using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Services
{
    public class EmailService : IEmailService
    {
        public async Task SendAsync(string to, string subject, string body)
        {
            // Use your existing SendEmail logic
            SendEmail(to, subject, body);
            await Task.CompletedTask;
        }

        public void SendEmail(string toEmail, string subject, string body)
        {
            var fromEmail = "katlegonokane375@gmail.com";
            var fromPassword = "ouva zhss maxv rboh"; // Generated from Google App Passwords

            using var smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(fromEmail, fromPassword),
                EnableSsl = true
            };
            var message = new MailMessage(fromEmail, toEmail, subject, body);
            smtp.Send(message);
        }
    }

}

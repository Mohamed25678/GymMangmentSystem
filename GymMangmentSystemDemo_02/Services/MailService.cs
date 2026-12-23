using GymMangmentSystemDemo_02.Service.Contract;
using GymMangmentSystemDemo_02.Settings;
using GymMangmentSystemDemo_02.Temblets;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net.Mail;
using IMailService = GymMangmentSystemDemo_02.Service.Contract.IMailService;

namespace GymMangmentSystemDemo_02.Services
{
    public class MailService : IMailService
    {
        private readonly MailSettings _Settings;
        public MailService(IOptions<MailSettings>options)
                {

            _Settings = options.Value;
                }

        public async Task SendEmail(Email email)
        {
            var mail = new MimeMessage();
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.From.Add(new MailboxAddress(_Settings.DisplayName,"abdelzaherkvmohammed@gmail.com"));
            mail.Body = new TextPart("html")
            {
                Text = email.Body
            };


            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            await smtp.ConnectAsync(_Settings.Host, _Settings.Port, MailKit.Security.SecureSocketOptions.StartTls);
            

            await smtp.AuthenticateAsync(_Settings.Email,_Settings.Password);

            await smtp.SendAsync(mail);

            await smtp.DisconnectAsync(true);

        }
    }
}

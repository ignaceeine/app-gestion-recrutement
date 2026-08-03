using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace AppGestionRecrutement
{
    public static class EmailService
    {
        private const string SmtpHost = "codeur.sn";
        private const int SmtpPort = 465;
        private const string SmtpUser = "noreply@codeur.sn";
        private const string SmtpPassword = "k2Wz%7dAuI(gK9";
        private const string FromAddress = "noreply@codeur.sn";

        public static void EnvoyerOtp(string emailDestinataire, string nomDestinataire, string otp)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("AppGestionRecrutement", FromAddress));
            message.To.Add(new MailboxAddress(nomDestinataire, emailDestinataire));
            message.Subject = "Code de réinitialisation de votre mot de passe";

            message.Body = new TextPart("plain")
            {
                Text = $"Bonjour {nomDestinataire},\n\nVotre code de vérification est : {otp}\n\nCe code expire dans 10 minutes."
            };

            using (var client = new SmtpClient())
            {
                client.Connect(SmtpHost, SmtpPort, SecureSocketOptions.SslOnConnect);
                client.Authenticate(SmtpUser, SmtpPassword);
                string reponse = client.Send(message);
                client.Disconnect(true);

                System.Windows.Forms.MessageBox.Show("Réponse serveur SMTP : " + reponse, "Debug SMTP");
            }
        }
    }
}


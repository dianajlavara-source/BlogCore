using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace BlogCore.Utilidades
{
    public class EmailSender:IEmailSender
    {
        private readonly IConfiguration _config;
        public EmailSender(IConfiguration config)
        {
            _config = config;
        }
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var emailEmisor = _config.GetValue<string>("ConfiguracionesEmail:email");
            var password = _config.GetValue<string>("ConfiguracionesEmail:password");
            var host = _config.GetValue<string>("ConfiguracionesEmail:host");
            var puerto = _config.GetValue<int>("ConfiguracionesEmail:puerto");

            using (var smtpClient = new SmtpClient(host, puerto))
            {
                smtpClient.EnableSsl = true;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(emailEmisor, password);

                using (var mensaje = new MailMessage())
                {
                    mensaje.From = new MailAddress(emailEmisor);
                    mensaje.To.Add(email);
                    mensaje.Subject = subject;

                    // ESTA ES LA CLAVE: Crear una vista HTML explícita
                    // Esto le dice al servidor: "Este contenido ES HTML, interprétalo"
                    AlternateView htmlView = AlternateView.CreateAlternateViewFromString(
                        htmlMessage,
                        System.Text.Encoding.UTF8,
                        "text/html"
                    );

                    mensaje.AlternateViews.Add(htmlView);

                    // Mantenemos esto por compatibilidad
                    mensaje.IsBodyHtml = true;
                    mensaje.Body = htmlMessage;

                    await smtpClient.SendMailAsync(mensaje);
                }
            }
        }
    }
}

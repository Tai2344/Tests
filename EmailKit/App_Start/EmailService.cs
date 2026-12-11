using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;

namespace TuProyecto
{
    public class EmailService : IIdentityMessageService
    {
        public async Task SendAsync(IdentityMessage message)
        {
            var host = Leer("Smtp:Host");
            var puerto = int.Parse(Leer("Smtp:Port"));
            var ssl = bool.Parse(Leer("Smtp:Ssl"));
            var remitente = Leer("Smtp:From");
            var usuario = ConfigurationManager.AppSettings["Smtp:User"];
            var clave = ConfigurationManager.AppSettings["Smtp:Password"];

            using (var cliente = new SmtpClient(host, puerto))
            {
                cliente.EnableSsl = ssl;

                if (!string.IsNullOrEmpty(usuario))
                {
                    cliente.Credentials = new NetworkCredential(usuario, clave);
                }

                using (var correo = new MailMessage(
                    remitente, message.Destination, message.Subject, message.Body))
                {
                    correo.IsBodyHtml = true;
                    await cliente.SendMailAsync(correo);
                }
            }
        }

        private static string Leer(string clave)
        {
            var valor = ConfigurationManager.AppSettings[clave];
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new InvalidOperationException(
                    "Falta la configuración de correo: " + clave +
                    ". Revise Secrets.config.");
            }
            return valor;
        }
    }
}

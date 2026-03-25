using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace PlataformaCursos_backend.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendPasswordResetEmail(string toEmail, string resetToken)
        {
            try
            {
                var frontendUrl = _configuration["FrontendUrl"];
                var resetLink = $"{frontendUrl}/reset-password?token={resetToken}";

                var subject = "Recuperación de Contraseña - Plataforma de Cursos";
                var body = $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <style>
                            body {{ font-family: Arial, sans-serif; line-height: 1.6; }}
                            .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                            .header {{ background-color: #4CAF50; color: white; padding: 10px; text-align: center; }}
                            .content {{ padding: 20px; }}
                            .button {{ display: inline-block; padding: 10px 20px; background-color: #4CAF50; color: white; text-decoration: none; border-radius: 5px; }}
                            .footer {{ margin-top: 20px; font-size: 12px; color: #777; text-align: center; }}
                        </style>
                    </head>
                    <body>
                        <div class='container'>
                            <div class='header'>
                                <h2>Plataforma de Cursos</h2>
                            </div>
                            <div class='content'>
                                <h3>Recuperación de Contraseña</h3>
                                <p>Hemos recibido una solicitud para restablecer tu contraseña.</p>
                                <p>Haz clic en el siguiente enlace para crear una nueva contraseña:</p>
                                <p><a href='{resetLink}' class='button'>Restablecer Contraseña</a></p>
                                <p>O copia y pega este enlace en tu navegador:</p>
                                <p><a href='{resetLink}'>{resetLink}</a></p>
                                <p><strong>Este enlace expirará en 1 hora.</strong></p>
                                <p>Si no solicitaste este cambio, puedes ignorar este correo.</p>
                            </div>
                            <div class='footer'>
                                <p>Saludos,<br/>Equipo de Plataforma de Cursos</p>
                            </div>
                        </div>
                    </body>
                    </html>
                ";

                var smtpServer = _configuration["EmailSettings:SmtpServer"];
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
                var senderEmail = _configuration["EmailSettings:SenderEmail"];
                var senderPassword = _configuration["EmailSettings:SenderPassword"];

                using var client = new SmtpClient(smtpServer, smtpPort);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(senderEmail, senderPassword);

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail ?? ""),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
                _logger.LogInformation($"Correo de recuperación enviado a {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al enviar correo a {toEmail}");
                return false;
            }
        }
    }
}
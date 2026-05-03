
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Infrastructure.Service;
public interface IEmailService
{
    Task SendOrderConfirmationAsync(string email, string orderNumber, decimal totalAmount);
    Task SendOrderShippedAsync(string email, string orderNumber, string trackingNumber);
    Task SendOrderDeliveredAsync(string email, string orderNumber);
    Task SendWelcomeEmailAsync(string email, string userName);
    Task SendPasswordResetAsync(string email, string resetToken);
    Task SendEmailRemindrsAsync(string email, string orderNumber);
}

public class EmailService(IOptions<EmailSettings> emailSettings , ILogger<EmailService> logger) : IEmailService
{

 public async Task SendOrderConfirmationAsync(string email, string orderNumber, decimal totalAmount)
 {
 
        var subject = $"تأكيد الطلب #{orderNumber}";
        var body = $@"
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; direction: rtl; }}
                    .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background: #4f46e5; color: white; padding: 20px; text-align: center; }}
                    .content {{ padding: 20px; }}
                    .order-details {{ background: #f3f4f6; padding: 15px; border-radius: 8px; }}
                    .footer {{ text-align: center; padding: 20px; color: #6b7280; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h2>شكراً لتسوقك معنا!</h2>
                    </div>
                    <div class='content'>
                        <p>تم استلام طلبك بنجاح</p>
                        <div class='order-details'>
                            <h3>تفاصيل الطلب</h3>
                            <p><strong>رقم الطلب:</strong> {orderNumber}</p>
                            <p><strong>المبلغ الإجمالي:</strong> {totalAmount:C}</p>
                            <p><strong>حالة الطلب:</strong> قيد المعالجة</p>
                        </div>
                        <p>سنقوم بإعلامك عند شحن الطلب.</p>
                    </div>
                    <div class='footer'>
                        <p>جميع الحقوق محفوظة &copy; 2026</p>
                    </div>
                </div>
            </body>
            </html>";
           await SendEmailAsync(email, subject, body);

 }

 public async Task SendOrderDeliveredAsync(string email, string orderNumber)
 {
   var subject = $"تم توصيل طلبك #{orderNumber}";
        var body = $@"
            <html>
            <body>
                <div style='font-family: Arial, sans-serif; direction: rtl;'>
                    <h2>تم توصيل طلبك!</h2>
                    <p>نأمل أن تكون راضياً عن منتجاتنا. لا تنسى تقييم تجربتك!</p>
                </div>
            </body>
            </html>";
           await SendEmailAsync(email,subject,body);
 }

 public async  Task SendOrderShippedAsync(string email, string orderNumber, string trackingNumber)
 {  
  var subject = $"تم شحن طلبك #{orderNumber}";
        var body = $@"
            <html>
            <body>
                <div style='font-family: Arial, sans-serif; direction: rtl;'>
                    <h2>تم شحن طلبك!</h2>
                    <p>رقم الطلب: {orderNumber}</p>
                    <p>رقم التتبع: {trackingNumber}</p>
                    <p>يمكنك تتبع طلبك من خلال الرابط التالي.</p>
                </div>
            </body>
            </html>";

        await SendEmailAsync(email, subject, body);
 }
 public async Task SendPasswordResetAsync(string email, string resetToken)
 {
 var subject = "إعادة تعيين كلمة المرور";
        var resetLink = $"http://localhost:5211/api/change-password{resetToken}";
        var body = $@"
            <html>
            <body>
                <div style='font-family: Arial, sans-serif; direction: rtl;'>
                    <h2>إعادة تعيين كلمة المرور</h2>
                    <p>لقد تلقينا طلباً لإعادة تعيين كلمة المرور الخاصة بك.</p>
                    <a href='{resetLink}' style='background: #4f46e5; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;'>
                        إعادة تعيين كلمة المرور
                    </a>
                    <p>هذا الرابط صالح لمدة ساعة واحدة.</p>
                </div>
            </body>
            </html>";

        await SendEmailAsync(email, subject, body); }

 public async Task SendWelcomeEmailAsync(string email, string userName)
 {
   var subject = "مرحباً بك في متجرنا!";
        var body = $@"
            <html>
            <body>
                <div style='font-family: Arial, sans-serif; direction: rtl;'>
                    <h2>مرحباً {userName}!</h2>
                    <p>شكراً لانضمامك إلينا. استمتع بتجربة تسوق مميزة!</p>
                    <a href='http://localhost:5211/api/Products' style='background: #4f46e5; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;'>
                        تأكيد البريد الإلكتروني
                    </a>
                </div>
            </body>
            </html>";

        await SendEmailAsync(email, subject, body);
 }

 public async Task SendEmailRemindrsAsync(string email, string orderNumber)
    {
        var subject ="تذكير: أكمل طلبك";
        var body = $@"
            <html>
            <body>
                <div style='font-family: Arial, sans-serif; direction: rtl;'>
                    <h2>لا تنسى إكمال طلبك</h2>
                    <p>لا تنسى إكمال طلبك رقم {orderNumber}. الخصم 10% على طلبك الأول!</p>
                    
                </div>
            </body>
            </html>";

        await SendEmailAsync(email, subject, body);
    }
   private async Task SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(emailSettings.Value.FromEmail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart("html") { Text = body };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(emailSettings.Value.SmtpServer, emailSettings.Value.SmtpPort, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(emailSettings.Value.SmtpUser, emailSettings.Value.SmtpPassword);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            logger.LogInformation($"Email sent successfully to {to}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"Failed to send email to {to}");
            throw;
        }
    }

}
public class EmailSettings
{
    public string SmtpServer { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public string SmtpUser { get; set; } = string.Empty;
    public string SmtpPassword { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
}
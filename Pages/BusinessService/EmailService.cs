using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace WebApplication2.Pages.BusinessService
{
    public class EmailService : IEmailService
    {
        private readonly string _smtpServer = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _smtpUsername = "ducanchuoi321@gmail.com"; // Replace with your email
        private readonly string _smtpPassword = "mrrg iavi dfbc cwjh"; // Replace with your app password
        private readonly string _fromEmail = "ducanchuoi321@gmail.com"; // Replace with your email

        public async Task<bool> SendPasswordResetEmailAsync(string email, string otpCode, string username)
        {
            try
            {
                using var client = new SmtpClient(_smtpServer, _smtpPort)
                {
                    Credentials = new NetworkCredential(_smtpUsername, _smtpPassword),
                    EnableSsl = true
                };

                var subject = "Mã xác thực đặt lại mật khẩu - FindTree";
                var body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
                        <div style='background: linear-gradient(135deg, #4CAF50, #45a049); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0;'>
                            <h1 style='margin: 0; font-size: 28px;'>🔐 Đặt lại mật khẩu</h1>
                        </div>
                        <div style='background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px;'>
                            <p style='font-size: 16px; color: #333;'>Xin chào <strong>{username}</strong>,</p>
                            <p style='font-size: 16px; color: #333;'>Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn.</p>
                            
                            <div style='background: white; border: 2px dashed #4CAF50; padding: 20px; margin: 20px 0; text-align: center; border-radius: 8px;'>
                                <p style='margin: 0; font-size: 14px; color: #666;'>Mã xác thực của bạn:</p>
                                <h2 style='margin: 10px 0; font-size: 32px; color: #4CAF50; letter-spacing: 5px; font-weight: bold;'>{otpCode}</h2>
                            </div>
                            
                            <p style='font-size: 14px; color: #666;'>⚠️ <strong>Lưu ý quan trọng:</strong></p>
                            <ul style='font-size: 14px; color: #666;'>
                                <li>Mã này có hiệu lực trong <strong>10 phút</strong></li>
                                <li>Không chia sẻ mã này với bất kỳ ai</li>
                                <li>Nhập mã vào trang xác thực để tiếp tục</li>
                            </ul>
                            
                            <p style='font-size: 14px; color: #666;'>Nếu bạn không yêu cầu đặt lại mật khẩu, vui lòng bỏ qua email này.</p>
                            
                            <div style='margin-top: 30px; padding-top: 20px; border-top: 1px solid #ddd; text-align: center;'>
                                <p style='margin: 0; font-size: 14px; color: #999;'>Trân trọng,<br><strong>Đội ngũ FindTree</strong></p>
                            </div>
                        </div>
                    </body>
                    </html>";

                var message = new MailMessage
                {
                    From = new MailAddress(_fromEmail, "FindTree"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                message.To.Add(email);

                await client.SendMailAsync(message);
                return true;
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error sending email: {ex.Message}");
                return false;
            }
        }
    }
}

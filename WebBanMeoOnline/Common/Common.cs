using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace WebBanMeoOnline.Common
{
    public class Common
    {
        private static string password = ConfigurationManager.AppSettings["Password"];
        private static string Email = ConfigurationManager.AppSettings["Email"];
        public static bool SendMail(string name, string subject, string content,
            string toMail)
        {
            bool rs = false;
            try
            {
                MailMessage message = new MailMessage();
                var smtp = new SmtpClient();
                {
                    smtp.Host = "smtp.gmail.com"; //máy chủ SMTP của Gmail
                    smtp.Port = 587; //port number
                    smtp.EnableSsl = true; //kích hoạt mã hoá SSL
                    smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;//gửi email thông qua mạng Internet tới máy chủ SMTP

                    smtp.UseDefaultCredentials = false;//không sử dụng thông tin đăng nhập của hệ thống
                    smtp.Credentials = new NetworkCredential()
                    {
                        UserName = Email,
                        Password = password
                    };
                }
                MailAddress fromAddress = new MailAddress(Email, name);
                message.From = fromAddress;
                message.To.Add(toMail);
                message.Subject = subject;
                message.IsBodyHtml = true;
                message.Body = content;
                smtp.Send(message);
                rs = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                rs = false;
            }
            return rs;
        }
        
    }
}
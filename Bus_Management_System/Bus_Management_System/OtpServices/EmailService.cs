

//using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
//using System.Net.Mail;

//using System.Net.Mail;

namespace Bus_Management_System.OtpServices
{
    public class EmailService
    {

        public async Task SendOtp(string email, string otp)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("EasyTripBD", "shahidulislampolok@gmail.com"));

            message.To.Add(new MailboxAddress("", email));

            message.Subject = "Email Verification OTP";

            message.Body = new TextPart("plain")
            {
                Text = $"Your OTP code is: {otp}\n\nThis OTP will expire in 5 minutes."
            };

            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync("shahidulislampolok@gmail.com", "elckhbvkzricsapa");

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);

        }


        public void SendTicket(string email, byte[] pdf)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Bus", "shahidulislampolok@gmail.com"));
            message.To.Add(new MailboxAddress("", email));
            message.Subject = "Your Ticket";

            var body = new BodyBuilder();
            body.TextBody = "Your ticket has been confirmed.";

            body.Attachments.Add("Ticket.pdf", pdf);

            message.Body = body.ToMessageBody();

            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                client.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                client.Authenticate("shahidulislampolok@gmail.com", "elckhbvkzricsapa");
                client.Send(message);
                client.Disconnect(true);
            }
        }




       // public async Task SendRefundNotification(string email, string transactionId, decimal amount)
       // {
       //     var message = new MimeMessage();

       //     message.From.Add(new MailboxAddress("Bus Ticket System", "shahidulislampolok@gmail.com"));
       //     message.To.Add(new MailboxAddress("", email));

       //     message.Subject = "Refund Processed Successfully";

       //     var body = new BodyBuilder();

       //     body.TextBody = $@"
       //        Hello,

       //     Your refund has been successfully processed.

       //      Transaction ID: {transactionId}
       //       Refund Amount: {amount} BDT

       //  The amount will be credited to your original payment method within a few working days.

       //Thank you for using our service.
       //   ";

       //     message.Body = body.ToMessageBody();

       //     using (var client = new MailKit.Net.Smtp.SmtpClient())
       //     {
       //         client.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

       //         client.Authenticate(
       //             "shahidulislampolok@gmail.com",
       //             "elckhbvkzricsapa"
       //         );

       //         client.Send(message);
       //         client.Disconnect(true);
       //     }
       // }


    }
}

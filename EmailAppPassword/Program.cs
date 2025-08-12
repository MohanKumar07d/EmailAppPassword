using System;
using System.Net;
using System.Net.Mail;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter your email address: ");
            string fromEmail = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter your Gmail App Password: ");
            string fromPassword = ReadPassword(); // Masked password input

            Console.Write("\nEnter receiver's email address: ");
            string toEmail = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter subject: ");
            string subject = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter email body: ");
            string body = Console.ReadLine() ?? string.Empty;

            // Create mail
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = false;

            // SMTP setup for Gmail
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
            smtp.EnableSsl = true;

            smtp.Send(mail);

            Console.WriteLine("\n✅ Email sent successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n❌ Failed to send email. Error: " + ex.Message);
        }
    }

    // Method to read password without showing on screen
    static string ReadPassword()
    {
        StringBuilder password = new StringBuilder();
        ConsoleKeyInfo key;

        do
        {
            key = Console.ReadKey(intercept: true); // Don't display key

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.Remove(password.Length - 1, 1);
                Console.Write("\b \b"); // Erase last character
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write("*"); // Show '*' for each character typed
            }
        } while (key.Key != ConsoleKey.Enter);

        return password.ToString();
    }
}

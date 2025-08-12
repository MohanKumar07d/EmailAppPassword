using System;
using System.Net;
using System.Net.Mail;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter your email provider (gmail/outlook/yahoo/zoho): ");
            string provider = Console.ReadLine()?.Trim().ToLower() ?? "";

            Console.Write("Enter your email address: ");
            string fromEmail = Console.ReadLine() ?? "";

            Console.Write("Enter your app password: ");
            string fromPassword = ReadPassword();

            Console.Write("\nEnter receiver's email address: ");
            string toEmail = Console.ReadLine() ?? "";

            Console.Write("Enter subject: ");
            string subject = Console.ReadLine() ?? "";

            Console.Write("Enter email body: ");
            string body = Console.ReadLine() ?? "";

            // Create the mail
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = false;

            // Get SMTP client based on provider
            SmtpClient smtp = GetSmtpClient(provider, fromEmail, fromPassword);

            // Send email
            smtp.Send(mail);

            Console.WriteLine("\n✅ Email sent successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n❌ Failed to send email. Error: " + ex.Message);
        }
    }

    // 📌 Function to set SMTP details based on provider
    static SmtpClient GetSmtpClient(string provider, string email, string password)
    {
        string host;
        int port;
        bool enableSsl;

        switch (provider)
        {
            case "gmail":
                host = "smtp.gmail.com"; port = 587; enableSsl = true;
                break;
            case "outlook":
            case "hotmail":
            case "live":
                host = "smtp.office365.com"; port = 587; enableSsl = true;
                break;
            case "yahoo":
                host = "smtp.mail.yahoo.com"; port = 465; enableSsl = true;
                break;
            case "zoho":
                host = "smtp.zoho.com"; port = 587; enableSsl = true;
                break;
            default:
                throw new Exception("Unsupported provider. Please enter gmail/outlook/yahoo/zoho.");
        }

        SmtpClient smtp = new SmtpClient(host, port);
        smtp.Credentials = new NetworkCredential(email, password);
        smtp.EnableSsl = enableSsl;

        return smtp;
    }

    // 📌 Method to read password securely
    static string ReadPassword()
    {
        string password = "";
        ConsoleKeyInfo key;

        do
        {
            key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password = password[..^1];
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password += key.KeyChar;
                Console.Write("*");
            }
        } while (key.Key != ConsoleKey.Enter);

        return password;
    }
}

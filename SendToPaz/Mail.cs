using System.Net;
using System.Net.Mail;
using System.Net.Mime;


namespace SendToPaz
{
    public class Mail
    {
        private readonly ILogger<Mail> _logger;

        private readonly string _fromAddressStr;
        private readonly string _toAddressStr;
        private readonly string _fromPassword;
        private readonly string _subject;
        private readonly string _body;
        private readonly string _host;
        private readonly int _port;

        public Mail(ILogger<Mail> logger, String setupFile = "STP_Setup.ini") 
        {
            string iniFilePath = setupFile;

            //get setup information from .ini file
            IniFile iniFileHandler = new IniFile(iniFilePath);
            _fromAddressStr = iniFileHandler.Read("fromAddress", "MailSettings");
            _toAddressStr = iniFileHandler.Read("toAddress", "MailSettings");
            _fromPassword = iniFileHandler.Read("fromPassword", "MailSettings");
            _subject = iniFileHandler.Read("subject", "MailSettings");
            _body = iniFileHandler.Read("body", "MailSettings");
            _host = iniFileHandler.Read("host", "MailSettings");

            string portStr = iniFileHandler.Read("port", "MailSettings");

            //try-Pars : https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/types/how-to-convert-a-string-to-a-number
            if (Int32.TryParse(portStr, out int num)) { _port = num; }
            else { _port = 587; }

        }

        public void SendEmail(string attachmentFilePath)
        {
            var fromAddress = new MailAddress(_fromAddressStr);
            var toAddress = new MailAddress(_toAddressStr);

            var smtp = new SmtpClient
            {
                Host = _host,
                Port = _port,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Credentials = new NetworkCredential(fromAddress.Address, _fromPassword),
                Timeout = 20000 
            };


            using (var message = new MailMessage(fromAddress, toAddress))
            {
                message.Subject = _subject;
                message.Body = _body;

               
                if (System.IO.File.Exists(attachmentFilePath))
                {
                    
                    Attachment attachment = null; 
                    try
                    {
                        attachment = new Attachment(attachmentFilePath, MediaTypeNames.Text.Plain);
                        message.Attachments.Add(attachment);
                        //if (_logger.IsEnabled(LogLevel.Information)) { _logger.LogInformation("Sending mail with attachment"); }
                        smtp.Send(message);
                    }
                    catch (Exception ex)
                    {
                       
                        Console.WriteLine($"Error sending email: {ex.Message}");
                        throw;
                    }
                    finally
                    {
                        attachment?.Dispose();
                    }
                }
                else
                {
                    Console.WriteLine($"Attachment file not found: {attachmentFilePath}");
                    if (_logger.IsEnabled(LogLevel.Information)) { _logger.LogInformation("Sending mail without attachment"); }
                    smtp.Send(message); 
                }
            }
        }
    }
}
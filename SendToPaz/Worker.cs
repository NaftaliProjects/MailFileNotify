using System.IO;
using static System.Net.WebRequestMethods;
using System.Net.Mail;

namespace SendToPaz;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly Mail _mail;
    private readonly FileDetector _fileDetector;

    public Worker(ILogger<Worker> logger, Mail mail,FileDetector fileDetector)
    {
        _logger = logger;
        _mail   = mail;
        _fileDetector = fileDetector;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            List<FileInfo> fileEntries = _fileDetector.getFiles();

            //itirate through each file and if it is the correct file type -> send it over email
            foreach (FileInfo fiTemp in fileEntries)
            {
                _mail.SendEmail(fiTemp.FullName);
            }

            //after emailing files, archive them 
            if (fileEntries.Count > 0)
            {
                _fileDetector.archiveFiles(fileEntries);
            }

            await Task.Delay(5000, stoppingToken);

        }

    }
}
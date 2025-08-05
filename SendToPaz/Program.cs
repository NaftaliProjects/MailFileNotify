using SendToPaz;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.File(
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SendToPaz.log")
    )
    .CreateLogger();



var host = Host.CreateDefaultBuilder(args)
    .UseWindowsService(options => {
        options.ServiceName = "SendToPaz";
    })
    .UseSerilog()
    .ConfigureServices((hostContext, services) =>
    {
        System.IO.Directory.SetCurrentDirectory(System.AppDomain.CurrentDomain.BaseDirectory);
        services.AddSingleton<FileDetector>();
        services.AddSingleton<Mail>();
        services.AddHostedService<Worker>();
    })
    .Build();

host.Run();
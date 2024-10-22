using CognyWorker;
using CognyWorker.Infrastructure;
using static System.Net.Mime.MediaTypeNames;

IHost host = Host.CreateDefaultBuilder(args)
    .UseWindowsService()
    .ConfigureServices(async services =>
    {
        services.AddOptions();
        ServiceRegistration.AddServices(services);
        await SchedulerConfiguration.Configure(services);
    })
    .Build();

host.Run();

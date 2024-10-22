using CognyWorker.Models;
using CognyWorker.Repository.RM;
using CognyWorker.Services.JobFactory;
using CognyWorker.Services.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.Impl;
using System;
using System.Threading.Tasks;

namespace CognyWorker.Infrastructure
{
    public static class SchedulerConfiguration
    {
        public static async Task Configure(IServiceCollection services)
        {
            try
            {
                //cria factory vazio
                var factory = new StdSchedulerFactory();

                //cria agendador vazio, a factory contem o agendador
                var scheduler = await factory.GetScheduler();

                //cria service provider vazio
                var serviceProvider = services.BuildServiceProvider();

               // var  rmInterface = serviceProvider.GetService<RMInterface>();

                //declara a fabrica de jobs do quartz passando serviceProvider e scheduler vazios
                //ficando armazenado na injecao de dependencia da classe CognyJobFactory em memoria ainda vazio.

                scheduler.JobFactory = new CognyJobFactory(serviceProvider, scheduler);


                //chama o metodo estatico da classe CognyJobFactory que contem as classes de jobs a serem agendados
                //preenche o scheduler declarado acima como vazio nessa altura ja esta preenchido com os jobs
                await ConfigureWorkers(scheduler);


                //busca o agendamento principal CognyTriggerTime no appsettings.json
                //cria seta o job e a trigger
                await ConfigureCogny(scheduler);

                // Start Scheduler
                Console.WriteLine("Starting Cogny Scheduler");
                await scheduler.Start();

                await Task.Delay(TimeSpan.FromSeconds(1));
                
            } catch(Exception e)
            {
                Console.WriteLine("Error configuring Cogny scheduler. " + e.Message);
            }
        }
        static async Task<IScheduler> ConfigureWorkers(IScheduler scheduler)
        {
            foreach (var worker in CognyJobFactory.Workers)
            {
                scheduler = await worker.ConfigureScheduler(scheduler);
            }
            return scheduler;
        }

        static async Task<IScheduler> ConfigureCogny(IScheduler CognyScheduler)
        {
            // Configure Scheduler for Cogny
            var CognyTriggerTime = AppSettings.GetValue(AppSettings.CognyTriggerTime);
            Console.WriteLine($"Configuring Cogny Scheduler with Trigger time: {CognyTriggerTime}");

            var cognyJob = JobBuilder.Create<CognyJob>()
                .WithIdentity(CognyJob.JobName, CognyJob.JobGroup)
                .Build();

            var cognyTrigger = TriggerBuilder.Create()
                .WithIdentity(CognyJob.TriggerName, CognyJob.TriggerGroup)
                .WithCronSchedule(CognyTriggerTime)
                .Build();

            await CognyScheduler.ScheduleJob(cognyJob, cognyTrigger);

            return CognyScheduler;
        }
    }
}

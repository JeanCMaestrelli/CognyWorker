using CognyWorker.Models;
using Quartz;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using CognyWorker.Repository.RM;
using CognyWorker.Repository.Culture;

namespace CognyWorker.Services.Jobs
{
    class CultureJob : WorkerJob
    {
        public static string JobName = "CultureJob";
        public static string JobGroup = "CultureJobGroup";
        public static string TriggerName = "CultureJobTrigger";
        public static string TriggerGroup = "CultureJobGroup";

        public CultureJob() : base(JobName, JobGroup, TriggerName, TriggerGroup,AppSettings.CultureTriggerTime, typeof(CultureJob))
        {

        }

        public override IJob GetJob(IServiceProvider serviceProvider)
        {
            return serviceProvider.GetService<CultureJob>();
        }
        public override Task Execute(IJobExecutionContext context)
        {
            try
            {
                Console.WriteLine("Running QultureJob at " + DateTime.Now.ToString());
                var QultureApi = new CultureRepository();
                var users = RMRepository.GetUsersRm();
                if (users.IsOk)
                {
                    foreach (var user in users.Data) 
                    {
                        if(!Helper.ConsultarUsuarioImportado(user,"QULTURE"))
                        {
                            QultureApi.Postar(user);
                            Thread.Sleep(2000);
                        }
                    }
                }

                return Task.CompletedTask;
            }
            catch (Exception e)
            {
                Console.WriteLine("Received an error when executing CultureJob. " + e.Message);
                return Task.FromException(e);
            }
        }
    }
}

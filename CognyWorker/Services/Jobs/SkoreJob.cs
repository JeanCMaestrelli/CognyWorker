using CognyWorker.Models;
using Quartz;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using CognyWorker.Repository.RM;

namespace CognyWorker.Services.Jobs
{
    /// <summary>
    /// This class simulates generating invoice notification. This is a job which is managd by the zookeeper
    /// </summary>
    public class SkoreJob : WorkerJob
    {
        public static string JobName = "SkoreJob";
        public static string JobGroup = "SkoreJobGroup";
        public static string TriggerName = "SkoreJobTrigger";
        public static string TriggerGroup = "SkoreJobGroup";

        public SkoreJob() : base(JobName, JobGroup, TriggerName, TriggerGroup, AppSettings.SkoreTriggerTime, typeof(SkoreJob))
        {

        }

        public override IJob GetJob(IServiceProvider serviceProvider)
        {
            return serviceProvider.GetService<SkoreJob>();
        }
        public override Task Execute(IJobExecutionContext context)
        {
            try
            {
                Console.WriteLine("Running SkoreJob at " + DateTime.Now.ToString());
                var triggerTime = AppSettings.GetValue(AppSettings.SkoreTriggerTime);
                //Console.WriteLine($"Current Invoice Notification trigger time: {triggerTime}");
                return Task.CompletedTask;
            }
            catch (Exception e)
            {
                Console.WriteLine("Received an error when executing SkoreJob. " + e.Message);
                return Task.FromException(e);
            }
        }
    }
}

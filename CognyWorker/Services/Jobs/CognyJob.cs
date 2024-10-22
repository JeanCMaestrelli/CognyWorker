using CognyWorker.Models;
using Quartz;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CognyWorker.Services.Jobs
{
    public class CognyJob : IJob
    {
        public static readonly string JobName = "CognyJob";
        public static readonly string JobGroup = "CognyJobGroup";
        public static readonly string TriggerName = "CognyTrigger";
        public static readonly string TriggerGroup = "CognyTriggerGroup";

        readonly int RandomId;

        IScheduler? _workerScheduler = null;
        List<WorkerJob> _workers = new();

        public CognyJob():base()
        {
            RandomId = new Random().Next(1, 1000);
        }

        public void AddWorkers(IScheduler workerScheduler, List<WorkerJob> workers)
        {
            _workerScheduler = workerScheduler;
            _workers = workers;
        }
        ITrigger getNewTrigger(string name, string group, string schedule)
        {
            return TriggerBuilder.Create()
                .WithIdentity(name, group)
                .WithCronSchedule(schedule)
                .Build();
        }
        async Task RescheduleJob()
        {
            //Console.WriteLine("Rescheduling worker jobs");
            if (_workerScheduler != null)
            {
                foreach(var worker in _workers)
                {
                    //var job = await _workerScheduler.GetJobDetail(worker.GetJobKey);
                    //Console.WriteLine($"--Rescheduling worker {job.Key}");
                    var trigger = await _workerScheduler.GetTrigger(worker.GetTriggerKey);
                    if(trigger != null)
                    {
                        var cronTrigger = (ICronTrigger)trigger;
                        var newExpression = AppSettings.GetValue(worker.GetAppSettingsTriggerKey);

                        if (cronTrigger.CronExpressionString != newExpression)
                        {
                            Console.WriteLine($"--Rescheduling job for trigger {trigger.Key.Name}");
                            var newTrigger = getNewTrigger(trigger.Key.Name, trigger.Key.Group, newExpression);
                            await _workerScheduler.RescheduleJob(trigger.Key, newTrigger);
                        }
                    }
                }
                
            }
            else Console.WriteLine("Could not reschedule worker as the scheduler is null");
        }
        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                //Console.WriteLine($"Running Zookeeper Job {RandomId} at " + DateTime.Now.ToString());
                var triggerTime = AppSettings.GetValue(AppSettings.CognyTriggerTime);
                //Console.WriteLine($"Current Zookeeper trigger time: {triggerTime}");


                var task = Task.Run(async () => await RescheduleJob());
                task.Wait();

                if (_workerScheduler != null && !_workerScheduler.IsStarted)
                {
                   Console.WriteLine("Starting worker scheduler as it has not been started yet");
                    _workerScheduler.Start();
                }

                return Task.CompletedTask;
            } catch(Exception e)
            {
                Console.WriteLine("Received an error when executing CognyJob job. " + e.Message);
                return Task.FromException(e);
            }
        }
    }
}

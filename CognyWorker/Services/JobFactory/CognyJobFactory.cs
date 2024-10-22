using CognyWorker.Models;
using CognyWorker.Repository.RM;
using CognyWorker.Services.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.Spi;
using System;
using System.Collections.Generic;

namespace CognyWorker.Services.JobFactory
{
    public class CognyJobFactory : IJobFactory
    {


        //declara os jobs a serem agendados na memoria do factory
        //retorna uma lista de WorkerJob que é uma implementacao do IJOB do quartz
        //o new inclui o job na lista a ser retornada
        public static readonly List<WorkerJob> Workers = new List<WorkerJob>()
        {
            new CultureJob(),
            new SkoreJob()
        };




        readonly IServiceProvider _serviceProvider;
        readonly IScheduler _workerScheduler;

        public CognyJobFactory(IServiceProvider serviceProvider, IScheduler workerScheduler)//construtor
        {
            Console.WriteLine("Creating new Cogny Job Factory");
            _serviceProvider = serviceProvider;
            _workerScheduler = workerScheduler;
        }

        //NewJob e uma interface do quartz
        public IJob NewJob(TriggerFiredBundle bundle, IScheduler scheduler)
        {
            //Console.WriteLine($"Creating new job for {bundle.JobDetail.Key.Name}");
            IJob job = null;
            if(bundle.JobDetail.Key.Name == CognyJob.JobName)
            {
                var CognyJobFactoryJob = _serviceProvider.GetService<CognyJob>();
                CognyJobFactoryJob.AddWorkers(_workerScheduler, Workers);
                job = CognyJobFactoryJob;
            } else
            {
                foreach(var worker in Workers)
                {
                    if(bundle.JobDetail.Key.Name == worker.GetJobName)
                    {
                        job = worker.GetJob(_serviceProvider);
                    }
                }
            }
            return job;
        }

        public void ReturnJob(IJob job)
        {
            //Console.WriteLine("Returning job for zookeeper");
            var disposable = job as IDisposable;
            disposable?.Dispose();
        }
    }
}

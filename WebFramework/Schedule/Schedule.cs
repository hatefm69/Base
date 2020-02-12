using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.BS.Commission;
using System;
using System.Collections.Generic;
using System.Text;

namespace WebFramework.Schedule
{
    public static class Schedule
    {
        public static void AddHangFireService(this IServiceCollection services, IConfiguration configuration)
        {
            // Add Hangfire services.  
            services.AddHangfire(x => x.UseSqlServerStorage(configuration.GetConnectionString("HangFire")));
        }

        public static void UseHangFire(this IApplicationBuilder app, ICalcCommission CalcCommission)
        {
            // Add Path
            app.UseHangfireDashboard("/dashboard");
            // Run Dashboard
            //app.UseHangfireDashboard();
            // Add Server
            app.UseHangfireServer();

            //BackgroundJob.Enqueue(() => Console.WriteLine("Getting Started with HangFire!"));

            //BackgroundJob.Schedule(() => Console.WriteLine("This background job would execute after a delay."), TimeSpan.FromMilliseconds(1000 * 15));

            //            RecurringJob.AddOrUpdate(
            //() => Console.WriteLine("Recurring!"),
            //"*/60 * * * * *");

            // Add Job Calc






            RecurringJob.AddOrUpdate(
() => CalcCommission.CalcAll(),
"*/59 * * * * *");

        }


    }
}

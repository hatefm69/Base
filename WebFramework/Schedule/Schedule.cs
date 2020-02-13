using Hangfire;
using Hangfire.Annotations;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.BS.Commission;
using System;
using System.Collections.Generic;
using System.Text;

namespace WebFramework.Schedule
{
    public class MyAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize([NotNull] DashboardContext context)
        {
            var httpcontext = context.GetHttpContext();
            return httpcontext.User.Identity.IsAuthenticated;
        }
        //public bool Authorize(DashboardContext context)
        //{

        //    // In case you need an OWIN context, use the next line, `OwinContext` class
        //    // is the part of the `Microsoft.Owin` package.
        //    //var owinContext = new OwinContext(context.GetOwinEnvironment());
        //    //User.Identity.IsAuthenticated;
        //    //// Allow all authenticated users to see the Dashboard (potentially dangerous).
        //    //return owinContext.Authentication.User.Identity.IsAuthenticated;
        //    return true;
        //}
    }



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
            //app.UseHangfireDashboard("/dashboard");

            app.UseHangfireDashboard("/dashboard", new DashboardOptions
            {
                Authorization = new[] { new MyAuthorizationFilter() },
                   IsReadOnlyFunc = (DashboardContext context) => true
            });


            //app.UseHangfireDashboard("/dashboard", new DashboardOptions
            //{
            //    IsReadOnlyFunc = (DashboardContext context) => true
            //});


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

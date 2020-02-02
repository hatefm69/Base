using Hangfire;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace WebFramework.Schedule
{
    public static class Schedule
    {
        public static void AddHangFire(this IServiceCollection services, IConfiguration configuration)
        {
            // Add Hangfire services.  
            services.AddHangfire(x => x.UseSqlServerStorage(configuration.GetConnectionString("HangFire")));

            //// Add framework services.  
            //services.AddMvc();
        }
    }
}

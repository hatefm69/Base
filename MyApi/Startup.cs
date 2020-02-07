using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using AutoMapper;
using Common;
using Data;
using Data.Repositories;
using ElmahCore.Mvc;
using ElmahCore.Sql;
using Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyApi.Models;
using Services;
using Services.DataInitializer;
using Swashbuckle.AspNetCore.Swagger;
using WebFramework;
using WebFramework.Configuration;
using WebFramework.CustomMapping;
using WebFramework.Middlewares;
using WebFramework.Swagger;
using Hangfire;
using WebFramework.Schedule;
using Hangfire.Dashboard;
using Hangfire.Annotations;

namespace MyApi
{
    public class Startup
    {
        private readonly SiteSettings _siteSetting;
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

            AutoMapperConfiguration.InitializeAutoMapper();

            _siteSetting = configuration.GetSection(nameof(SiteSettings)).Get<SiteSettings>();
        }


        // This method gets called by the runtime. Use this method to add services to the container.
        public IServiceProvider ConfigureServices(IServiceCollection services)
        {
            services.Configure<SiteSettings>(Configuration.GetSection(nameof(SiteSettings)));

            services.AddDbContext(Configuration);

            services.AddCustomIdentity(_siteSetting.IdentitySettings);

            services.AddMinimalMvc();

            services.AddElmah(Configuration, _siteSetting);

            services.AddJwtAuthentication(_siteSetting.JwtSettings);

            services.AddCustomApiVersioning();

            services.AddSwagger();
            services.AddHangfire(x => x.UseSqlServerStorage(Configuration.GetConnectionString("HangFire")));
            //services.AddHangFire(Configuration);

            return services.BuildAutofacServiceProvider();
        }
        
        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            app.IntializeDatabase();

            app.UseCustomExceptionHandler();
            app.UseStaticFiles();
            app.UseHsts(env);

            app.UseHangfireDashboard("/dashboard");

            //app.UseHangfireDashboard("/dashboard", new DashboardOptions
            //{
            //    Authorization = new[] { new MyAuthorizationFilter() }
            //});

            app.UseHangfireServer();
            app.UseElmah();

            app.UseHttpsRedirection();

            app.UseSwaggerAndUI();

            app.UseAuthentication();



            app.UseMvc();
        }


    }
    //public class sss : IDashboardAuthorizationFilter
    //{
    //    public bool Authorize([NotNull] DashboardContext context)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
    //public class MyAuthorizationFilter : IDashboardAuthorizationFilter
    //{
    //    public bool Authorize(DashboardContext context)
    //    {
    //        // In case you need an OWIN context, use the next line, `OwinContext` class
    //        // is the part of the `Microsoft.Owin` package.
    //        var owinContext = new OwinContext(context.GetOwinEnvironment());

    //        // Allow all authenticated users to see the Dashboard (potentially dangerous).
    //        return owinContext.Authentication.User.Identity.IsAuthenticated;
    //    }
    //}
    public class MyAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            // Allow all authenticated users to see the Dashboard (potentially dangerous).
            return httpContext.User.Identity.IsAuthenticated;
        }
    }
}

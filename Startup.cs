using System;
using Company.Models;
using Company.Managers;
using Company.Managers.Api;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;
using System.Text.Json;
using System.Collections.Generic;
using System.IO;
using Company.DAL;

[assembly: FunctionsStartup(typeof(Company.Startup))]

namespace Company
{
    public class Startup : FunctionsStartup
    {
        public IConfiguration Configuration;

        public override void ConfigureAppConfiguration(IFunctionsConfigurationBuilder builder)
        {
            var config = builder.ConfigurationBuilder
                .SetBasePath(Environment.CurrentDirectory)
                .AddJsonFile(Path.Combine(builder.GetContext().ApplicationRootPath,"local.settings.json"), optional: true, reloadOnChange: true)
                .AddJsonFile(Path.Combine(builder.GetContext().ApplicationRootPath,"locustSettings.json"), optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            builder.ConfigurationBuilder.AddConfiguration(config);
            
        }
        public override void Configure(IFunctionsHostBuilder builder)
        {
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<IApiClient, ApiClient>();
            builder.Services.AddScoped<ILocustWaitListRepository>(provider => new LocustWaitListRepository(Environment.GetEnvironmentVariable("sqldb_connection")));
            builder.Services.AddScoped<LocustManager>();
            builder.Services.AddScoped<SlackManager>();
            builder.Services.AddLogging();
            Configuration = builder.GetContext().Configuration;            
            builder.Services.Configure<LocustSettings>(options =>
            {
                var serializerOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    PropertyNameCaseInsensitive = true
                };

                var settingsSection = Configuration.GetSection("LocustSettings").Get<LocustSettings>();
                var json = JsonSerializer.Serialize(settingsSection);
                var settings = JsonSerializer.Deserialize<LocustSettings>(json, serializerOptions);

                options.LocustBaseURI = settings.LocustBaseURI;
                options.LocustLoginUserName = settings.LocustLoginUserName;
                options.LocustLoginPassword = settings.LocustLoginPassword;
                options.LocustCookie = settings.LocustCookie;
                options.XNewRelicId = settings.XNewRelicId;
            });
        }
    }
}

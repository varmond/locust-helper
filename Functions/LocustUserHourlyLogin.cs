using System;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using Company.Managers;
using System.Threading.Tasks;

namespace Company
{
    public class LocustUserHourlyLogin
    {
        private readonly HttpClient _httpClient;
        private readonly LocustManager _locustManager;
        public LocustUserHourlyLogin(HttpClient httpClient, LocustManager locustManager)
        {
            _httpClient = httpClient;
            _locustManager = locustManager;
        }
        [FunctionName("LocustUserHourlyLogin")]
        public void Run([TimerTrigger("0 */55 * * * *", RunOnStartup = false)]TimerInfo myTimer, ILogger log)
        {
            log.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");
            var response =  _locustManager.SimulateUserLogin().Result;
            log.LogInformation($"Responsed with code, {response.StatusCode.ToString()}");
        }
    }
}

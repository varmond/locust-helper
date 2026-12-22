using System;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using Company.Managers;
using System.Threading.Tasks;

namespace Company
{
    public class CheckForNewDeclinedShiftsHourly
    {
        private readonly ILogger<LocustManager> _logger;
        private readonly HttpClient _httpClient;
        private readonly LocustManager _locustManager;
        private readonly SlackManager _slackManger;
        public CheckForNewDeclinedShiftsHourly(HttpClient httpClient ,LocustManager locustManager, SlackManager slackManager, ILogger<LocustManager> logger)
        {
            _httpClient = httpClient;
            _locustManager = locustManager;
            _logger = logger;
            _slackManger = slackManager;
        }
        [FunctionName("CheckForNewDeclinedShiftsHourly")]
        public void Run([TimerTrigger("0 0 * * * *", RunOnStartup = false)]TimerInfo myTimer, ILogger log)
        {
            log.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");
            var newDeclinedShifts = _locustManager.GetAllNewDeclinedShifts().Result;
            if (newDeclinedShifts[0].declinedShifts.Count > 0)
            {
                //send all to slack
                _slackManger.SendDeclinedShiftAlerts(newDeclinedShifts);
            }
        }
    }
}

using System;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using Company.Managers;
using System.Net.Http;

namespace Company
{
    public class CheckForNewWaitListShiftsHourly
    {
        private readonly HttpClient _httpClient;
        private readonly LocustManager _locustManager;
        private readonly SlackManager _slackManger;
        public CheckForNewWaitListShiftsHourly(HttpClient httpClient ,LocustManager locustManager, SlackManager slackManager)
        {
            _httpClient = httpClient;
            _locustManager = locustManager;
            _slackManger = slackManager;
        }
        [FunctionName("CheckForNewWaitListShiftsHourly")]
        public void Run([TimerTrigger("0 0 * * * *", RunOnStartup = false)]TimerInfo myTimer, ILogger log)
        {
            log.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");
            var newWaitListShifts = _locustManager.GetAllNewWaitListShifts().Result;

            if (newWaitListShifts[0].waitListShifts.Count > 0)
            {
                //send all to Slack
                _slackManger.SendWaitListShiftAlerts(newWaitListShifts);
            }
        }
    }
}

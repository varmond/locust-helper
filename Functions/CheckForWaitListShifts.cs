using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Company.Managers;
using System.Net.Http;

namespace Company
{
    public class CheckForWaitListShifts
    {
        private readonly ILogger<LocustManager> _logger;
        private readonly HttpClient _httpClient;
        private readonly LocustManager _locustManager;
        private readonly SlackManager _slackManger;
        public CheckForWaitListShifts(HttpClient httpClient ,LocustManager locustManager, SlackManager slackManager)
        {
            _httpClient = httpClient;
            _locustManager = locustManager;
            _slackManger = slackManager;
        }
        [FunctionName("CheckForWaitListShifts")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("C# HTTP trigger function processed a request.");
            var newWaitListShifts = await _locustManager.GetAllNewWaitListShifts();

            if (newWaitListShifts[0].waitListShifts.Count > 0)
            {
                _slackManger.SendWaitListShiftAlerts(newWaitListShifts);
            }

            return new OkObjectResult("Finished check for new shifts on wait list");
        }
    }
}

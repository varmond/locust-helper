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
using System.Collections.Generic;
using Company.Models;
namespace Company
{
    public class CheckForNewDeclinedShifts
    {
        private readonly ILogger<LocustManager> _logger;
        private readonly HttpClient _httpClient;
        private readonly LocustManager _locustManager;
        private readonly SlackManager _slackManger;
        public CheckForNewDeclinedShifts(HttpClient httpClient ,LocustManager locustManager, SlackManager slackManager)
        {
            _httpClient = httpClient;
            _locustManager = locustManager;
            _slackManger = slackManager;
        }
        [FunctionName("CheckForNewDeclinedShifts")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("C# HTTP trigger function processed a request.");
            //get all new declined shifts from Locust
            var newDeclinedShifts = await _locustManager.GetAllNewDeclinedShifts();
            if (newDeclinedShifts[0].declinedShifts.Count > 0)
            {
                //send all to slack
                _slackManger.SendDeclinedShiftAlerts(newDeclinedShifts);
            }
            return new OkObjectResult("Finished check for new declined slots");
        }
    }
}

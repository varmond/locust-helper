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
using System.Text.Json;
using System.Collections.Generic;
using Company.Models;
using System.Linq;
namespace Company
{
    public class RefreshShiftScheduleDB
    {
        private readonly HttpClient _httpClient;
        private readonly LocustManager _locustManager;
        public RefreshShiftScheduleDB(HttpClient httpClient, LocustManager locustManager)
        {
            _httpClient = httpClient;
            _locustManager = locustManager;
        }
        [FunctionName("RefreshShiftScheduleDB")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("C# HTTP trigger function processed a request.");
            //Check each location status every hour. For each decline, add to database. Check on shift and publisher. If it already exists, don't alert user. 
            //Refresh schedule table every 55 min
            //Get locations in SQL
            var shiftSchedules = await _locustManager.GetAllLocationShifts();
            File.WriteAllText("./Files/allLocationShiftsSchedule.json", JsonSerializer.Serialize<List<LocationShiftSchedule>>(shiftSchedules, 
            new JsonSerializerOptions(){WriteIndented = true}));
            return new OkObjectResult("Hi");
        }
    }
}

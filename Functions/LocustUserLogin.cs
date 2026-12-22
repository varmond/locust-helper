using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using Company.Managers;

namespace Company
{
    public class LocustUserLogin
    {
        private readonly HttpClient _httpClient;
        private readonly LocustManager _locustManager;
        public LocustUserLogin(HttpClient httpClient, LocustManager locustManager)
        {
            _httpClient = httpClient;
            _locustManager = locustManager;
        }
        [FunctionName("LocustUserLogin")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("C# HTTP trigger function processed a request.");
            var response =  await _locustManager.SimulateUserLogin();
            return new OkObjectResult($"Processed Request: Returned with Status: {response.StatusCode.ToString()}");
        }
    }
}

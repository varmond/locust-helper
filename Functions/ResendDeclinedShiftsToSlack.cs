using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Company.Managers;
using System.Net.Http;
using System.Collections.Generic;
using Company.Models;

namespace Company
{
    public class ResendDeclinedShiftsToSlack
    {
        private readonly HttpClient _httpClient;
        private readonly LocustManager _locustManager;
        private readonly SlackManager _slackManager;

        public ResendDeclinedShiftsToSlack(HttpClient httpClient, LocustManager locustManager, SlackManager slackManager)
        {
            _httpClient = httpClient;
            _locustManager = locustManager;
            _slackManager = slackManager;
        }

        [FunctionName("ResendDeclinedShiftsToSlack")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("C# HTTP trigger function processed a request.");

            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var resendDeclinedRequest = JsonSerializer.Deserialize<ResendDeclinedShiftsRequest>(requestBody);

                var validationErrorResult = ValidateRequest(resendDeclinedRequest);
                if (validationErrorResult != null)
                {
                    return validationErrorResult;
                }

                var declinedShiftsResult = _locustManager.GetDeclinedShiftsByIds(resendDeclinedRequest.Ids);
                var declinedShifts = new List<DeclinedShifts>
                {
                    new DeclinedShifts
                    {
                        teamId = resendDeclinedRequest.TeamId,
                        declinedShifts = new List<LocustShiftInfo>()
                    }
                };

                if (declinedShiftsResult.Count > 0)
                {
                    foreach (var shift in declinedShiftsResult)
                    {
                        declinedShifts[0].declinedShifts.Add(_locustManager.MapDeclinedShiftToShiftInfo(shift));
                    }
                    _slackManager.SendDeclinedShiftAlerts(declinedShifts);
                    return new OkObjectResult("Finished processing request");
                }
                else
                {
                    return new OkObjectResult("[]");
                }
            }
            catch (JsonException ex)
            {
                log.LogError("Failed to process declined shifts");
                var errorResponse = new
                {
                    message = "Invalid JSON request",
                    error = ex.Message
                };
                return new BadRequestObjectResult(errorResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    message = "Whoops",
                    error = ex.Message
                };
                return new BadRequestObjectResult(errorResponse);
            }
        }

        private IActionResult ValidateRequest(ResendDeclinedShiftsRequest request)
        {
            if (request?.Ids == null)
            {
                return new BadRequestObjectResult("Ids not found, request terminated.");
            }

            if (request?.TeamId == null)
            {
                return new BadRequestObjectResult("TeamId not found, request terminated.");
            }

            return null;
        }
    }
}

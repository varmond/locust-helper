using System.Text.Json;
using Company.Models.Slack.Messages;
using System;
using System.Net.Http;
using Company.Managers.Api;
using Company.DAL;
using Company.DAL.Models;
using System.Collections.Generic;
using Company.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Company.Managers
{
    public class SlackManager
    {
        private readonly string _slackAppId;
        private readonly ApiClient _apiClient;
        private SlackDAL _slackDAL;
        public List<SlackOAuthCredentials> _slackCreds;
        private UriBuilder _uriBuilder;
        private Dictionary<string, SlackReportMessage> _messageHeaders;
        public SlackManager(IHttpClientFactory httpClientFactory,string token)
        {
            var httpClient = httpClientFactory.CreateClient();
            _apiClient = new ApiClient(httpClient);
            _slackAppId = Environment.GetEnvironmentVariable("slackAppId");
            _slackDAL = new SlackDAL(Environment.GetEnvironmentVariable("sqldb_connection"));
            _slackCreds = _slackDAL.GetAllSlackCredentials(_slackAppId);
            _uriBuilder = new UriBuilder();
            _messageHeaders = new Dictionary<string, SlackReportMessage>()
            {
                {"messageHeaders", new SlackReportMessage()}
            };

        }

        public string CreateSlackMessage(Helpers.MessageType messageType, object messageContent = null, Dictionary<string, SlackReportMessage> messageAndReportTitle = null)
        {
            var message = new Message();
            switch (messageType)
            {
                case Helpers.MessageType.DeclinedShiftAlert: case Helpers.MessageType.WaitListShiftAlert:
                var newDeclinedShifts = messageContent as List<LocustShiftInfo>;
                var messageHeaders = messageAndReportTitle["messageHeaders"];
                message.text = messageHeaders.NotificationTitle;
                message.blocks = new List<Block>()
                {                    
                    new Block()
                    {
                        type = "section",
                        text = new Text()
                        {
                            type = "mrkdwn",
                            text = $"*{messageHeaders.ReportTitle}*"
                        }
                    },
                    new Block()
                    {
                        type = "divider"
                    }
                };
                var listOfDeclinedShifts = new List<Block>();
                var listOfAttachments = new List<Attachment>();
                foreach (var shift in newDeclinedShifts)
                {
                    listOfAttachments.Add(new Attachment()
                    {   
                        color = shift.Color,
                        mrkdwn_in = new List<string>{"value"},
                        fields = new List<Field>
                        {
                            new Field()
                            {
                                title = $"{shift.VolunteerName}",
                                value = $"<{shift.LocustLocationScheduleURL}|{shift.ShiftDate.ToString("ddd, MMM dd")} | {shift.ShiftName}>",
                                @short = true
                            },
                            new Field()
                            {
                                title = "Location",
                                value = $"{shift.LocationName} | Zone: {shift.Zone}",
                                @short = true
                            }
                        }
                    });
                }
                message.attachments = listOfAttachments;
                break;
                default:
                break;
            }

            var options = new JsonSerializerOptions();
            options.WriteIndented = true;
            options.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
            var messageToSlack = System.Text.Json.JsonSerializer.Serialize<Message>(message, options);
            return messageToSlack;

        }
        public async Task<ApiResponse> APISendMessageViaWebhook(string message, SlackOAuthCredentials slackCreds)
        {
            _uriBuilder = new UriBuilder(slackCreds.Webhook);
            var result = new HttpResponseMessage();
            return await _apiClient.Post(_uriBuilder.Uri, message, null, new Message());           
        }
        public async void SendDeclinedShiftAlerts(List<DeclinedShifts> declinedShifts)
        {
            var attachmentCount = 0;
            _messageHeaders["messageHeaders"].ReportTitle = "New Declined Shifts Found";
            _messageHeaders["messageHeaders"].NotificationTitle = "Declined Shifts Alert";
            foreach (var item in declinedShifts)
            {
                var message = CreateSlackMessage(Helpers.MessageType.DeclinedShiftAlert, item.declinedShifts, _messageHeaders);
                var messageResult = await SendMessageToSlackViaWebhook(item.teamId, message);
                Console.WriteLine($"Result from Slack: {messageResult.Content}");
                
            }
        }
        public async void SendWaitListShiftAlerts(List<WaitListShifts> waitListShifts)
        {
            _messageHeaders["messageHeaders"].ReportTitle = "New Shifts Found on Wait List";
            _messageHeaders["messageHeaders"].NotificationTitle = "Wait List Shifts Alert";
            foreach (var item in waitListShifts)
            {
                var message = CreateSlackMessage(Helpers.MessageType.WaitListShiftAlert, item.waitListShifts, _messageHeaders);
                try
                {    
                    var slackMessage = JsonSerializer.Deserialize<Message>(message);
                    var attachments = slackMessage.attachments;
                    for (int i = 0; i < attachments.Count; i+=20)
                    {
                        if (i >= 20)
                        {
                            slackMessage.blocks.Clear();
                            slackMessage.text = string.Empty;
                        }
                        slackMessage.attachments = attachments.Skip(i).Take(20).ToList<Attachment>();
                        await SendMessageToSlackViaWebhook(item.teamId, JsonSerializer.Serialize(slackMessage));
                    }
                }
                catch (System.Exception ex)
                {
                    
                }
            }
        }
        public async Task<ApiResponse> SendMessageToSlackViaWebhook(string teamId, string message)
        {
            var slackCredentials = _slackCreds.Where(a => a.TeamId == teamId).FirstOrDefault();
            return await APISendMessageViaWebhook(message, slackCredentials);
        }
    }
}
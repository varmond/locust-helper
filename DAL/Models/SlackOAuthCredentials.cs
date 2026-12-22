using System;

namespace Company.DAL.Models
{
    public class SlackOAuthCredentials
    {
        public int SlackOAuthId { get; set; }
        public string AccessToken { get; set; }
        public string TeamName { get; set; }
        public string TeamId { get; set; }
        public string BotUserId { get; set; }
        public string AppId { get; set; }
        public string Scope { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime AuditUserDatetime { get; set; }
        public string AuditUserName { get; set; }
        public string Webhook { get; set; }
        public string UserOAuthToken { get; set; }
        public string BotId { get; set; }
        public string ChannelId { get; set; }
    }
}
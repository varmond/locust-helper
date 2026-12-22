namespace Company.Models.Slack
{
    public class AuthedUser
    {
        public string id { get; set; }
        public string scope { get; set; }
        public string access_token { get; set; }
        public string token_type { get; set; }
    }

    public class Enterprise
    {
        public string name { get; set; }
        public string id { get; set; }
    }

    public class SlackOAuthResponse
    {
        public bool ok { get; set; }
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string scope { get; set; }
        public string bot_user_id { get; set; }
        public string app_id { get; set; }
        public Team team { get; set; }
        public Enterprise enterprise { get; set; }
        public AuthedUser authed_user { get; set; }
        public IncomingWebhook incoming_webhook { get; set; }
        public string error { get; set; }
    }

    public class Team
    {
        public string name { get; set; }
        public string id { get; set; }
    }

    public class IncomingWebhook
    {
        public string channel { get; set; }
        public string channel_id { get; set; }
        public string configuration_url { get; set; }
        public string url { get; set; }
    }
}
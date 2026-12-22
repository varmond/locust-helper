using System;

namespace Company.Models.Slack.Views
{
    public class ViewBaseMessage
    {
        public string user_id { get; set; }
        public View view { get; set; }
    }
}
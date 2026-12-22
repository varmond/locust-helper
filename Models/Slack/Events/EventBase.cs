using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Company.Models.Slack.Views;

namespace Company.Models.Slack
{
    public class EventBase
    {
        public string type { get; set; }
        public string event_ts { get; set; }
        public string channel { get; set; }
        public string tab { get; set; }
        public View view { get; set; }
    }
}
using System;
using System.Collections.Generic;
using Company.Models.Slack.Events;

namespace Company.Models.Slack
{
    public class BaseSlackEvent
    {
        public string token { get; set; }
        public string team_id { get; set; }
        public string api_app_id { get; set; }
        public EventBase @event { get; set; }
        public string type { get; set; }
        public string event_id { get; set; }
        public int event_time { get; set; }
        public List<Authorization> authorizations { get; set; }
        public bool is_ext_shared_channel { get; set; }
    }

}


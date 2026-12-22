using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Company.Models.Slack
{
    public class MemberJoinedEvent
    {
        public string token { get; set; }
        public string team_id { get; set; }
        public string api_app_id { get; set; }
        public EventMemberJoined @event { get; set; }
        public string type { get; set; }
        public List<string> authed_users { get; set; }
        public List<string> authed_teams { get; set; }
        public List<Authorization> authorizations { get; set; }
        public string event_context { get; set; }
        public string event_id { get; set; }
        public int event_time { get; set; }
    }


}


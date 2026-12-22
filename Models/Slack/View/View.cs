using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Company.Models.Slack.Messages;

namespace Company.Models.Slack.Views
{
    public class View
    {
        public string id { get; set; }
        public string team_id { get; set; }
        public string type { get; set; }
        public List<Block> blocks { get; set; }
        public string private_metadata { get; set; }
        public string callback_id { get; set; }
        public State state { get; set; }
        public string hash { get; set; }
        public Title title { get; set; }
        // public bool clear_on_close { get; set; }
        // public bool notify_on_close { get; set; }
        public object close { get; set; }
        public object submit { get; set; }
        public object previous_view_id { get; set; }
        public string root_view_id { get; set; }
        public string app_id { get; set; }
        public string external_id { get; set; }
        public string app_installed_team_id { get; set; }
        public string bot_id { get; set; }
    }
}


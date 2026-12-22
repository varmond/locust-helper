using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Company.Models.Slack
{
    public class Authorization
    {
        public object enterprise_id { get; set; }
        public string team_id { get; set; }
        public string user_id { get; set; }
        public bool is_bot { get; set; }
        public bool is_enterprise_install { get; set; }
    }
}
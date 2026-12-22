using System.Collections.Generic;

namespace Company.Models.Slack.Messages
{
     public class Element
    {
        public string type { get; set; }
        public string text { get; set; }
        public bool emoji { get; set; }
    }
}
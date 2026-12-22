using System.Collections.Generic;

namespace Company.Models.Slack.Messages
{
    public class Field
    {
        public string type { get; set; }
        public string text { get; set; }
        public string title { get; set; }
        public string value { get; set; }
        public bool @short { get; set; }
    }
}
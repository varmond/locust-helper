using System.Collections.Generic;

namespace Company.Models.Slack.Messages
{
    public class Attachment
    {
        public List<string> mrkdwn_in { get; set; } = new List<string>{"text"};
        public string color { get; set; }
        public string pretext { get; set; }
        public string author_name { get; set; }
        public string author_link { get; set; }
        public string author_icon { get; set; }
        public string title { get; set; }
        public string title_link { get; set; }
        public string text { get; set; }
        public List<Field> fields { get; set; }
        public string thumb_url { get; set; }
        public string footer { get; set; }
        public string footer_icon { get; set; }
        public int ts { get; set; }
    }
}
using System.Collections.Generic;

namespace Company.Models.Slack.Messages
{
    public class Message
    {
        public string channel { get; set; }
        public string text { get; set; }
        public string unfurl_links { get; set; }
        public string unfurl_media { get; set; }
        public List<Block> blocks { get; set; }
        public List<Attachment> attachments { get; set; }
    }
}
using System.Collections.Generic;

namespace Company.Models.Slack.Messages
{
    public class Block
    {
        public string type { get; set; }
        public Text text { get; set; }
        public Accessory accessory { get; set; }
        public List<Element> elements { get; set; }
        public string block_id { get; set; }
        public List<Field> fields { get; set; }
    }
}
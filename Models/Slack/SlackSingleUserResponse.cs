using System.Collections.Generic;

namespace Company.Models.Slack
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class SlackSingleUserResponse
    {
        public bool ok { get; set; }
        public User user { get; set; }
    
    }    


}
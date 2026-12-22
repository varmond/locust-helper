namespace Company.Models.Slack
{
    public class EventMemberJoined
    {
        public string type { get; set; }
        public User user { get; set; }
        public int cache_ts { get; set; }
        public string event_ts { get; set; }
    }
}
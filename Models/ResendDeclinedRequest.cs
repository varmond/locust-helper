using System.Collections.Generic;

namespace Company.Models
{
    public class ResendDeclinedShiftsRequest
    {
        public List<string> Ids { get; set; }
        public string TeamId { get; set; }
    }
}
using System.Collections.Generic;

namespace Company.Models
{
    public class LocustShiftLocationSummary
    {
        public bool locked { get; set; }
        public string location_name { get; set; }
        public string scheduleType { get; set; }
        public bool userAccess { get; set; }
        public string url { get; set; }
        public List<int> maxShiftSlots { get; set; }
        public List<Shift> shifts { get; set; }
        public string date { get; set; }
        public int noteCount { get; set; }
        public Daynote daynote { get; set; }
        public string _id { get; set; }
        public bool? isEmptySchedule { get; set; }
    }
    
}
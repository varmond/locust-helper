using System.Collections.Generic;

namespace Company.Models
{
    public class Daynote
    {
        public string note { get; set; }
        public int created_on { get; set; }
        public string created_by { get; set; }
        public string created_by_name { get; set; }
    }

    public class Keyman
    {
        public string _id { get; set; }
        public string name { get; set; }
        public string short_name { get; set; }
        public string cell_phone { get; set; }
        public string thumbnail { get; set; }
        public List<string> tags { get; set; }
        public bool timeaway_scheduled { get; set; }
        public int shift_count { get; set; }
        public string status { get; set; }
    }

    public class LocationShiftSchedule
    {
        public bool locked { get; set; }
        public string location_name { get; set; }
        public string scheduleType { get; set; }
        public bool userAccess { get; set; }
        public string url { get; set; }
        public List<int> maxShiftSlots { get; set; }
        public List<Shift> shifts { get; set; }
        public string date { get; set; }
        public List<object> notes { get; set; }
        public int noteCount { get; set; }
        public Daynote daynote { get; set; }
        public object schedulerNotes { get; set; }
        public string _id { get; set; }
    }

    public class Shift
    {
        public int shiftId { get; set; }
        public string name { get; set; }
        public Keyman keyman { get; set; }
        public bool canceled { get; set; }
        public List<Volunteer> volunteers { get; set; }
        public int emptySlotCount { get; set; }
    }

    public class Volunteer
    {
        public string _id { get; set; }
        public string name { get; set; }
        public string short_name { get; set; }
        public string cell_phone { get; set; }
        public string thumbnail { get; set; }
        public object tags { get; set; }
        public bool timeaway_scheduled { get; set; }
        public int shift_count { get; set; }
        public string status { get; set; }
        public string phone { get; set; }
    }
}

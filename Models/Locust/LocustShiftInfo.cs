using System;

namespace Company.Models
{
    public class LocustShiftInfo
    {
        public string ShiftName { get; set; }
        public string VolunteerName { get; set; }
        public string LocationId { get; set; }
        public string LocationName { get; set; }
        public string VolunteerThumbnail { get; set; }
        public string LocustLocationScheduleURL { get; set; }
        public string Zone { get; set; }
        public DateTime ShiftDate { get; set; }
        public string Color { get; set; }
    }
}
using System;

namespace Company.DAL.Models
{
    public class LocustWaitList
    {
        public int LocustWaitListId { get; set; }
        public string ShiftName { get; set; }
        public string VolunteerName { get; set; }
        public string LocationName { get; set; }
        public string URL { get; set; }
        public string ScheduleType { get; set; }
        public DateTime AuditUserDateTime { get; set; }
        public DateTime ShiftDate { get; set; }
    }
}
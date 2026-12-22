using System;

namespace Company.DAL.Models
{
    public class LocustDeclinedShifts
    {
        public int LocustDeclinedShiftsId { get; set; }
        public string ShiftName { get; set; }
        public string VolunteerName { get; set; }
        public string LocationId { get; set; }
        public string LocationName { get; set; }
        public string VolunteerThumbnail { get; set; }
        public DateTime AuditUserDateTime { get; set; }
        public DateTime ShiftDate { get; set; }
        public string Zone { get; set; }
    }
}
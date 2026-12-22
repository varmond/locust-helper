using System;
using System.Collections.Generic;
namespace Company.Models
{
    public class WaitListShifts
    {
        public List<LocustShiftInfo> waitListShifts { get; set; }
        public string teamId { get; set; }
    }
}
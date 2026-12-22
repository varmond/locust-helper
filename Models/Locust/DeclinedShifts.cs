using System;
using System.Collections.Generic;
namespace Company.Models
{
    public class DeclinedShifts
    {
        public List<LocustShiftInfo> declinedShifts { get; set; }
        public string teamId { get; set; }
    }
}
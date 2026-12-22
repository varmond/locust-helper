using System;
using System.Threading.Tasks;
using Company.Models;
using System.Text.Json;
using System.Collections.Generic;
using Company.DAL.Models;
using System.Linq;

namespace Company.Mappers
{
    public class LocustMapper
    {
        public LocustShiftInfo MapDeclinedShiftsToShiftInfo(LocustDeclinedShifts locustDeclinedShift)
        {
            return new LocustShiftInfo()
            {
                ShiftName = locustDeclinedShift.ShiftName,
                VolunteerName = locustDeclinedShift.VolunteerName,
                LocationId = locustDeclinedShift.LocationId,
                LocationName = locustDeclinedShift.LocationName,
                VolunteerThumbnail = locustDeclinedShift.VolunteerThumbnail,
                Zone = locustDeclinedShift.Zone,
                ShiftDate = locustDeclinedShift.ShiftDate,
                LocustLocationScheduleURL = $"https://locustspw.org/schedules/join/{locustDeclinedShift.LocationId}/#?date={Convert.ToDateTime(locustDeclinedShift.ShiftDate).ToString("yyyy-MM-dd")}"
            };
        }
    }
}
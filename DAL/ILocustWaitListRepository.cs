using System;
using System.Collections.Generic;
using Company.DAL.Models;
using Company.Models;

namespace Company.DAL
{
    public interface ILocustWaitListRepository
    {
        LocustWaitList GetWaitListShiftById(string locustWaitListId);
        List<LocustWaitList> GetAllWaitListShifts();
        LocustWaitList GetWaitListShiftByVolunteerAndShiftName(string volunteerName, string shiftName, string locationId, DateTime shiftDate);
        void AddWaitListShift(LocustShiftInfo shiftDetails);
        void DeleteWaitListShiftByVolunteerAndShiftName(string volunteerName, string shiftName);
    }
}

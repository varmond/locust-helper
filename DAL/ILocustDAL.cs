using System;
using System.Collections.Generic;
using Company.DAL.Models;
using Company.Models;

namespace Company.DAL
{
    public interface ILocustDAL
    {
        LocustDeclinedShifts GetDeclinedShiftById(string locustDeclinedShiftsId);
        List<LocustDeclinedShifts> GetAllDeclinedShifts();
        LocustDeclinedShifts GetDeclinedShiftByVolunteerAndShiftName(string volunteerName, string shiftName, string locationId, DateTime shiftDate);
        void AddDeclinedShift(LocustShiftInfo shiftDetails);
        void DeleteDeclinedShiftByVolunteerAndShiftName(string volunteerName, string shiftName);
        List<LocustLocations> GetAllLocations();
        LocustLocations GetLocationById(string locationId);
        List<LocustLocations> GetLocustLocationsByTeamId(string teamId);
    }
}

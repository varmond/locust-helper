using System;
using System.Net.Http;
using Company.Managers.Api;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Company.Models;
using System.Text.Json;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using Company.DAL;
using Company.DAL.Models;
using System.Linq;
using Company.Mappers;
using System.Text;

namespace Company.Managers
{
    public class WaitListManager
    {
        public List<LocustLocations> LocustLocations;
        private ILocustWaitListRepository _iLocustWaitListRepository;
        private string _baseURI;

        public WaitListManager(List<LocustLocations> locustLocations, ILocustWaitListRepository iLocustWaitListRepository, string baseURI)
        {
            LocustLocations = locustLocations;
            _iLocustWaitListRepository = iLocustWaitListRepository;
            _baseURI = baseURI;
        }
        public WaitListShifts ProcessShifts(List<LocustShiftLocationSummary> locationSummaries)
        {
            var newWaitListShifts = new WaitListShifts();
            newWaitListShifts.waitListShifts = CheckWaitListForNewItems(locationSummaries);

            if (newWaitListShifts.waitListShifts.Count > 0)
            {
                foreach (var newItem in newWaitListShifts.waitListShifts)
                {
                    AddNewWaitListShiftToDB(newItem);
                }
            }

            return newWaitListShifts;
        }
        public List<LocustShiftInfo> CheckWaitListForNewItems(List<LocustShiftLocationSummary> locationSummaries)
        {
            var newWaitListShifts = new List<LocustShiftInfo>();
            foreach (var item in locationSummaries)
            {
                if (item.isEmptySchedule != true || item.isEmptySchedule == null)
                {
                    foreach (var shift in item.shifts)
                    {
                        foreach (var volunteer in shift.volunteers)
                        {
                            if (volunteer.status != "declined")
                            {
                                var location = LocustLocations.Where(a => a.LocationName == item.location_name).FirstOrDefault();
                                var checkIfSlotIsNew = GetDeclinedShiftByVolunteerAndShiftName(volunteer.name, shift.name, location.LocationId, Convert.ToDateTime(item.date));
                                if(checkIfSlotIsNew == null)
                                {
                                    newWaitListShifts.Add(new LocustShiftInfo()
                                    {
                                        ShiftName = shift.name,
                                        VolunteerName = volunteer.name,
                                        LocationId = location.LocationId,
                                        LocationName = item.location_name,
                                        Zone = location.Zone,
                                        ShiftDate = Convert.ToDateTime(item.date),
                                        LocustLocationScheduleURL = $"{_baseURI}{item.url}",
                                        Color = "#146192"
                                    });
                                }
                            }
                        }
                    }
                }
            }
            return newWaitListShifts;
        }   
        public LocustWaitList GetDeclinedShiftByVolunteerAndShiftName(string volunteerName, string shiftName, string locationId, DateTime shiftDate)
        {
            return _iLocustWaitListRepository.GetWaitListShiftByVolunteerAndShiftName(volunteerName, shiftName, locationId, shiftDate);
        }

        public void AddNewWaitListShiftToDB(LocustShiftInfo shiftDetails)
        {
            _iLocustWaitListRepository.AddWaitListShift(shiftDetails);
        }
    }
}
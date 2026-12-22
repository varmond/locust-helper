using System;
using System.Collections.Generic;
using Company.DAL;
using Company.DAL.Models;
using Company.Managers;
using Company.Models;
using Xunit;

namespace LocustHelper.Tests
{
    public class WaitListManagerTests
    {
        private readonly FakeRepository _repository = new FakeRepository();

        private WaitListManager CreateManager() => new WaitListManager(
            new List<LocustLocations> { new LocustLocations { LocationId = "loc-1", LocationName = "Main Square", Zone = "Zone A" } },
            _repository,
            "https://schedule.example.com");

        private static List<LocustShiftLocationSummary> Summary(string status, bool? isEmpty = null) => new List<LocustShiftLocationSummary>
        {
            new LocustShiftLocationSummary
            {
                location_name = "Main Square",
                date = "2023-01-02",
                url = "/schedules/join/loc-1",
                isEmptySchedule = isEmpty,
                shifts = new List<Shift>
                {
                    new Shift { name = "Morning", volunteers = new List<Volunteer> { new Volunteer { name = "Alex Example", status = status } } }
                }
            }
        };

        [Fact]
        public void New_shift_is_returned_and_saved()
        {
            var result = CreateManager().ProcessShifts(Summary("pending"));

            var shift = Assert.Single(result.waitListShifts);
            Assert.Equal("Alex Example", shift.VolunteerName);
            Assert.Equal("loc-1", shift.LocationId);
            Assert.Equal("Zone A", shift.Zone);
            Assert.Equal(new DateTime(2023, 1, 2), shift.ShiftDate);
            Assert.Equal("https://schedule.example.com/schedules/join/loc-1", shift.LocustLocationScheduleURL);
            Assert.Same(shift, Assert.Single(_repository.Added));
        }

        [Fact]
        public void Same_shift_is_only_reported_once()
        {
            var manager = CreateManager();
            manager.ProcessShifts(Summary("pending"));

            Assert.Empty(manager.ProcessShifts(Summary("pending")).waitListShifts);
            Assert.Single(_repository.Added);
        }

        [Fact]
        public void Declined_volunteers_are_ignored()
        {
            Assert.Empty(CreateManager().ProcessShifts(Summary("declined")).waitListShifts);
        }

        [Fact]
        public void Empty_schedules_are_ignored()
        {
            Assert.Empty(CreateManager().ProcessShifts(Summary("pending", isEmpty: true)).waitListShifts);
        }

        private class FakeRepository : ILocustWaitListRepository
        {
            public List<LocustShiftInfo> Added { get; } = new List<LocustShiftInfo>();

            public void AddWaitListShift(LocustShiftInfo shiftDetails) => Added.Add(shiftDetails);

            public LocustWaitList GetWaitListShiftByVolunteerAndShiftName(string volunteerName, string shiftName, string locationId, DateTime shiftDate) =>
                Added.Exists(s => s.VolunteerName == volunteerName && s.ShiftName == shiftName && s.LocationId == locationId && s.ShiftDate == shiftDate)
                    ? new LocustWaitList()
                    : null;

            public LocustWaitList GetWaitListShiftById(string locustWaitListId) => throw new NotSupportedException();
            public List<LocustWaitList> GetAllWaitListShifts() => throw new NotSupportedException();
            public void DeleteWaitListShiftByVolunteerAndShiftName(string volunteerName, string shiftName) => throw new NotSupportedException();
        }
    }
}

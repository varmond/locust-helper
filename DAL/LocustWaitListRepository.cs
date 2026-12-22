using System.Collections.Generic;
using Company.DAL.Models;
using Company.Models;
using System.Linq;
using Dapper;
using System.Data.SqlClient;
using System;

namespace Company.DAL
{
    public class LocustWaitListRepository: ILocustWaitListRepository
    {
        private readonly string _connectionString;
        public LocustWaitListRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public LocustWaitList GetWaitListShiftById(string locustWaitListId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var shift = connection.QuerySingle<LocustWaitList>("SELECT w.*, l.LocationName, l.Zone FROM LocustWaitList w JOIN LocustLocations l ON l.locationId = w.locationId WHERE LocustWaitListId = @LocustWaitListId", new {LocustWaitListId = locustWaitListId});
                return shift;
            }
        }
        public List<LocustWaitList> GetAllWaitListShifts()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var shifts = connection.Query<LocustWaitList>("SELECT * FROM LocustWaitList").ToList();
                return shifts;
            }
        }
        public LocustWaitList GetWaitListShiftByVolunteerAndShiftName(string volunteerName, string shiftName, string locationId, DateTime shiftDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var sql = connection.QuerySingleOrDefault<LocustWaitList>("SELECT * FROM LocustWaitList WHERE VolunteerName = @VolunteerName AND ShiftName = @ShiftName AND LocationId = @LocationId AND ShiftDate = @ShiftDate", new {VolunteerName = volunteerName, ShiftName = shiftName, LocationId = locationId, ShiftDate = shiftDate});
                return sql;
            }
        }
        public void AddWaitListShift(LocustShiftInfo shiftDetails)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var sql = "INSERT INTO LocustWaitList (ShiftName, VolunteerName, LocationId, LocationName, AuditUserDateTime, ShiftDate, URL) VALUES (@ShiftName, @VolunteerName, @LocationId, @LocationName, GETDATE(), @ShiftDate, @LocustLocationScheduleURL)";
                    connection.Execute(sql, shiftDetails);
                }
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
        }
        public void DeleteWaitListShiftByVolunteerAndShiftName(string volunteerName, string shiftName)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var sql = "DELETE FROM LocustWaitList WHERE VolunteerName = @VolunteerName AND ShiftName = @ShiftName";
                connection.Execute(sql, new {VolunteerName = volunteerName, ShiftName = shiftName});
            }
        }
    }
}

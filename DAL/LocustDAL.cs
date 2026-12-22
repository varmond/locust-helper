using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using Company.DAL.Models;
using Company.Models;

namespace Company.DAL
{

    public class LocustDAL : ILocustDAL
    {
        private readonly string _connectionString;

        public LocustDAL(string connectionString)
        {
            _connectionString = connectionString;
        }
        public LocustDeclinedShifts GetDeclinedShiftById(string locustDeclinedShiftsId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var shift = connection.QuerySingle<LocustDeclinedShifts>("SELECT d.*, l.LocationName, l.Zone FROM LocustDeclinedShifts d JOIN LocustLocations l ON l.locationId = d.locationId WHERE LocustDeclinedShiftsId = @LocustDeclinedShiftsId", new {LocustDeclinedShiftsId = locustDeclinedShiftsId});
                return shift;
            }
        }
        public List<LocustDeclinedShifts> GetAllDeclinedShifts()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var shifts = connection.Query<LocustDeclinedShifts>("SELECT * FROM LocustDeclinedShifts").ToList();
                return shifts;
            }
        }

        public LocustDeclinedShifts GetDeclinedShiftByVolunteerAndShiftName(string volunteerName, string shiftName, string locationId, DateTime shiftDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var sql = connection.QuerySingleOrDefault<LocustDeclinedShifts>("SELECT * FROM LocustDeclinedShifts WHERE VolunteerName = @VolunteerName AND ShiftName = @ShiftName AND LocationId = @LocationId AND ShiftDate = @ShiftDate", new {VolunteerName = volunteerName, ShiftName = shiftName, LocationId = locationId, ShiftDate = shiftDate});
                return sql;
            }
        }

        public void AddDeclinedShift(LocustShiftInfo shiftDetails)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var sql = "INSERT INTO LocustDeclinedShifts (ShiftName, VolunteerName, LocationId, VolunteerThumbnail, AuditUserDateTime, ShiftDate) VALUES (@ShiftName, @VolunteerName, @LocationId, @VolunteerThumbnail, GETDATE(), @ShiftDate)";
                    connection.Execute(sql, shiftDetails);
                }
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteDeclinedShiftByVolunteerAndShiftName(string volunteerName, string shiftName)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var sql = "DELETE FROM LocustDeclinedShifts WHERE VolunteerName = @VolunteerName AND ShiftName = @ShiftName";
                connection.Execute(sql, new {VolunteerName = volunteerName, ShiftName = shiftName});
            }
        }
    
        public List<LocustLocations> GetAllLocations()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var sql = connection.Query<LocustLocations>("SELECT * FROM LocustLocations").ToList();
                return sql;
            }
        }

        public LocustLocations GetLocationById(string locationId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var sql = connection.QuerySingleOrDefault<LocustLocations>("SELECT * FROM LocustLocations WHERE LocationId = @LocationId", new {LocationId = locationId});
                return sql;
            }
        }
        public List<LocustLocations> GetLocustLocationsByTeamId(string teamId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var sql = connection.Query<LocustLocations>("SELECT * FROM LocustLocations WHERE TeamId = @TeamId", new {TeamId = teamId}).ToList();
                return sql;
            }
        }
    }

}
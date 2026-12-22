using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using Company.DAL.Models;
using Company.Models;

namespace Company.DAL
{

    public class SlackDAL : ISlackDAL
    {
        private readonly string _connectionString;

        public SlackDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<SlackOAuthCredentials> GetAllSlackCredentials(string appId)
        {
             using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var slackCreds = connection.Query<SlackOAuthCredentials>("SELECT * FROM SlackOAuthCredentials WHERE AppId = @AppId", new{AppId = appId}).ToList();
                return slackCreds;
            }
        }
        public SlackOAuthCredentials GetSingleSlackCredentials(string appId, string teamId)
        {
             using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var slackCreds = connection.QuerySingle<SlackOAuthCredentials>("SELECT * FROM SlackOAuthCredentials WHERE AppId = @AppId AND TeamId = @TeamId", new{AppId = appId, TeamId = teamId});
                return slackCreds;
            }
        }

        public LocustDeclinedShifts GetDeclinedShiftByVolunteerAndShiftName(string volunteerName, string shiftName)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var sql = connection.QuerySingleOrDefault<LocustDeclinedShifts>("SELECT * FROM LocustDeclinedShifts WHERE VolunteerName = @VolunteerName AND ShiftName = @ShiftName", new {VolunteerName = volunteerName, ShiftName = shiftName});
                return sql;
            }
        }

        public void AddSlackCredentials(SlackOAuthCredentials slackCredentials)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var sql = "INSERT INTO SlackOAuthCredentials (AccessToken, TeamName, TeamId, AppId, CreatedDate, AuditUserDateTime, AuditUserName, Webhook, UserOAuthToken, BotId, ChannelId) VALUES (@AccessToken, @TeamName, @TeamId, @AppId, GETDATE(), GETDATE(), @AuditUserName, @Webhook, @UserOAuthToken, @BotId, @ChannelId)";
                    connection.Execute(sql, slackCredentials);
                }
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteSingleSlackCredentials(string appId, string teamId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var sql = "DELETE TOP(1) FROM SlackOAuthCredentials WHERE AppId = @AppId AND TeamId = @TeamId";
                connection.Execute(sql, new {AppId = appId, TeamId = teamId});
            }
        }
    
    }

}
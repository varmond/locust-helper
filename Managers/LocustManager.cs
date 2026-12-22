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
    public class LocustManager
    {
        private readonly ILogger<LocustManager> _logger;
        private readonly IApiClient _iApiClient;
        private readonly LocustSettings _settings;
        private string _baseURI;
        private UriBuilder uriBuilder;
        private LocustDAL locustDAL;
        public List<LocustLocations> locustLocations;
        private SlackManager _slackManager;
        private List<SlackOAuthCredentials> _slackCreds;
        private LocustMapper _locustMapper;
        private WaitListManager _waitListManager;
        private ILocustWaitListRepository _iLocustWaitListRepository;

        public LocustManager(IHttpClientFactory httpClientFactory, IOptions<LocustSettings> locustSettings, ILogger<LocustManager> logger, SlackManager slackManager, ILocustWaitListRepository iLocustWaitListRepository)
        {
            var httpClient = httpClientFactory.CreateClient();
            _iApiClient = new ApiClient(httpClient);
            _settings = locustSettings.Value;
            _baseURI = _settings.LocustBaseURI;
            uriBuilder = new UriBuilder(_baseURI);
            locustDAL = new LocustDAL(Environment.GetEnvironmentVariable("sqldb_connection"));
            _logger = logger;
            locustLocations = locustDAL.GetAllLocations();
            _slackManager = slackManager;
            _slackCreds = _slackManager._slackCreds;
            _locustMapper = new LocustMapper();
            _iLocustWaitListRepository = iLocustWaitListRepository;
            _waitListManager = new WaitListManager(locustLocations, _iLocustWaitListRepository, _baseURI);
        }
        public async Task<ApiResponse> SimulateUserLogin()
        {
            var body = new List<KeyValuePair<string, string>>();
            body.Add(new ("username", _settings.LocustLoginUserName));
            body.Add(new ("password", _settings.LocustLoginPassword));
            var headers = new Dictionary<string, string>{};
            headers.Add("cookie", _settings.LocustCookie);
            headers.Add("x-newrelic-id", _settings.XNewRelicId);
            return await _iApiClient.Post(uriBuilder.Uri, body, headers, null, "application/x-www-form-urlencoded");
        }
        
        #region DeclinedShifts
        public async Task<ApiResponse> GetSingleLocationShift(string locationId)
        {
            uriBuilder.Path = "schedule/shifts/";
            uriBuilder.Query = $"date={DateTime.Today.ToString("MM/dd/yyyy")}&location_id={locationId}";
            var headers = new Dictionary<string, string>{};
            headers.Add("cookie", _settings.LocustCookie);
            headers.Add("x-newrelic-id", _settings.XNewRelicId);
            headers.Add("accept", "application/json, text/plain, */*");
            headers.Add("Host", "locustspw.org");
            return await _iApiClient.Get(uriBuilder.Uri, headers);
        }
        public async Task<List<LocationShiftSchedule>> GetAllLocationShifts()
        {
            var locations = _settings.LocustLocations;
            var allLocationShiftSchedules = new List<LocationShiftSchedule>();
            foreach (var location in locations)
            {
                var singleLocationShifts = await GetSingleLocationShift(location.id);
                allLocationShiftSchedules.Add(JsonSerializer.Deserialize<LocationShiftSchedule>(singleLocationShifts.Content));
            }
            return allLocationShiftSchedules;
        }
        public async Task<List<DeclinedShifts>> GetAllNewDeclinedShifts()
        {
            var allNewDeclinedShifts = new List<DeclinedShifts>();
            foreach (var item in _slackCreds)
            {
                var locationsPerTeam = GetLocustLocationsByTeamId(item.TeamId);
                var newDeclinedShifts =  await CheckAndProcessDeclinedShifts(locationsPerTeam);
                newDeclinedShifts.teamId = item.TeamId;
                allNewDeclinedShifts.Add(newDeclinedShifts);
            }
            return allNewDeclinedShifts;
        }
        public List<LocustShiftInfo> CheckDeclinedShiftsForNewDeclines(List<LocustShiftStatus> declinedShiftForAllLocations)
        {
            var newDeclinedShifts = new List<LocustShiftInfo>();
            if (declinedShiftForAllLocations.Count > 0)
            {
                foreach (var location in declinedShiftForAllLocations)
                {
                    foreach (var shiftSchedule in location.schedules)
                    {
                        foreach (var declinedShifts in shiftSchedule.status.Declined)
                        {
                            var shiftIndex = Convert.ToInt32(declinedShifts.Key);
                            foreach (var volunteer in declinedShifts.Value)
                            {
                                var checkIfSlotIsNew = CheckIfDeclinedSlotIsNew(volunteer.name, shiftSchedule.shifts[shiftIndex], location.locationId, Convert.ToDateTime(shiftSchedule.date));
                                if(checkIfSlotIsNew == null)
                                {
                                    newDeclinedShifts.Add(new LocustShiftInfo()
                                    {
                                        ShiftName = shiftSchedule.shifts[shiftIndex],
                                        VolunteerName = volunteer.name,
                                        VolunteerThumbnail = volunteer.thumbnail,
                                        LocationName = locustLocations.Where(a => a.LocationId == location.locationId).FirstOrDefault().LocationName,
                                        LocationId = location.locationId,
                                        LocustLocationScheduleURL = $"{_baseURI}/schedules/join/{location.locationId}/#?date={Convert.ToDateTime(shiftSchedule.date).ToString("yyyy-MM-dd")}",
                                        ShiftDate = Convert.ToDateTime(shiftSchedule.date),
                                        Zone = location.Zone,
                                        Color = "#C43636"

                                    });
                                }
                            }
                        }
                    }
                }
            }
            return newDeclinedShifts;
        }
        public async Task<List<LocustShiftStatus>> GetAllLocationShiftStatuses(List<LocustLocations> locations,int amountOfDaysToCheck = 7)
        {
            var allLocationShiftStatuses = new List<LocustShiftStatus>();
            var options = new JsonSerializerOptions
            {
                Converters = { new StatusConverter() }
            };
            foreach (var location in locations)
            {
                var singleLocationShiftStatus = await GetSingleLocationShiftStatus(location.LocationId, amountOfDaysToCheck);
                allLocationShiftStatuses.Add(new LocustShiftStatus()
                {
                    schedules = JsonSerializer.Deserialize<List<Schedule>>(singleLocationShiftStatus.Content, options),
                    locationId = location.LocationId,
                    Zone = location.Zone
                });
            }
            return allLocationShiftStatuses;
        }
        public async Task<ApiResponse> GetSingleLocationShiftStatus(string locationId, int amountOfDaysToCheck = 7)
        {
            uriBuilder.Path = "schedule/summary";
            uriBuilder.Query = $"start={DateTime.Today.ToString("yyyy-MM-dd")}&end={DateTime.Today.AddDays(amountOfDaysToCheck).ToString("yyyy-MM-dd")}&locationId={locationId}";
            var headers = new Dictionary<string, string>{};
            headers.Add("cookie", _settings.LocustCookie);
            headers.Add("x-newrelic-id", _settings.XNewRelicId);
            headers.Add("accept", "application/json, text/plain, */*");
            headers.Add("Host", "locustspw.org");   
            return await _iApiClient.Get(uriBuilder.Uri, headers);
        }
        public List<LocustDeclinedShifts> GetDeclinedShiftsByIds(List<string> locustDeclinedShiftsIds)
        {
            var locustDeclinedShifts = new List<LocustDeclinedShifts>();
            
            foreach (var id in locustDeclinedShiftsIds)
            {
                var shift = GetLocustDeclinedShiftById(id);
                if (shift != null)
                {
                    locustDeclinedShifts.Add(shift);
                }
            }
            return locustDeclinedShifts;
        }
        public LocustDeclinedShifts CheckIfDeclinedSlotIsNew(string volunteerName, string shiftName, string locationId, DateTime shiftDate)
        {
            return locustDAL.GetDeclinedShiftByVolunteerAndShiftName(volunteerName, shiftName, locationId, shiftDate);
        }
        public void AddNewDeclinedShiftToDB(LocustShiftInfo shiftDetails)
        {
            locustDAL.AddDeclinedShift(shiftDetails);
        }
        public LocustShiftInfo MapDeclinedShiftToShiftInfo(LocustDeclinedShifts locustDeclinedShifts)
        {
            return _locustMapper.MapDeclinedShiftsToShiftInfo(locustDeclinedShifts);
        }
        public async Task<DeclinedShifts> CheckAndProcessDeclinedShifts(List<LocustLocations> locations, int amountOfDaysToCheck = 7)
        {
            var newDeclinedShifts = new DeclinedShifts();
            var allLocationShiftStatuses = await GetAllLocationShiftStatuses(locations, amountOfDaysToCheck);
            var declinedShiftForAllLocations = allLocationShiftStatuses
                .Where(ls => ls.schedules.Any(s => s.status != null && s.status.Declined != null && s.status.Declined.Count > 0))
                .Select(ls => new LocustShiftStatus
                {
                    Zone = ls.Zone,
                    locationId = ls.locationId,
                    schedules = ls.schedules.Where(s => s.status != null && s.status.Declined != null && s.status.Declined.Count > 0).ToList()
                }).ToList();
            
            newDeclinedShifts.declinedShifts = CheckDeclinedShiftsForNewDeclines(declinedShiftForAllLocations);

            if (newDeclinedShifts.declinedShifts.Count > 0)
            {
                foreach (var newItem in newDeclinedShifts.declinedShifts)
                {
                    AddNewDeclinedShiftToDB(newItem);
                }
            }
            
            return newDeclinedShifts;
        }
        
        #endregion

        #region WaitListShifts
        public async Task<List<WaitListShifts>> GetAllNewWaitListShifts()
        {
            var allNewWaitListShifts = new List<WaitListShifts>();
            foreach (var item in _slackCreds)
            {
                var locationsPerTeam = GetLocustLocationsByTeamId(item.TeamId);
                var newWaitListShifts =  await CheckAndProcessShifts(locationsPerTeam);
                newWaitListShifts.teamId = item.TeamId;
                allNewWaitListShifts.Add(newWaitListShifts);
            }
            return allNewWaitListShifts;
        }
        public async Task<WaitListShifts> CheckAndProcessShifts(List<LocustLocations> locations, int amountOfDaysToCheck = 7)
        {
            var newWaitListShifts = new WaitListShifts();
            var locationSummaries = await GetAllLocationSummariesForDateRange(amountOfDaysToCheck);
            newWaitListShifts = _waitListManager.ProcessShifts(locationSummaries);

            return newWaitListShifts;
        }
        public async Task<List<LocustShiftLocationSummary>>GetAllLocationSummariesForDateRange(int amountOfDaysToCheck = 7)
        {
            var listOfSummaries = new List<LocustShiftLocationSummary>();
            for (int i = 0; i <= amountOfDaysToCheck; i++)
            {
                listOfSummaries.AddRange(await GetAllLocationWaitListSummaries(DateTime.Today.AddDays(i)));
            }
            return listOfSummaries;
        }
        public async Task<List<LocustShiftLocationSummary>> GetAllLocationWaitListSummaries(DateTime dateTime)
        {
            var summary = await GetAllLocationWaitListSummariesByDate(dateTime);
            return JsonSerializer.Deserialize<List<LocustShiftLocationSummary>>(summary.Content);
        }
        public async Task<ApiResponse> GetAllLocationWaitListSummariesByDate(DateTime dateTime)
        {
            var locations = LocationQueryStringBuilder();
            uriBuilder.Path = "schedule/shifts";
            uriBuilder.Query = $"{locations}date={dateTime.ToString("MM/dd/yyyy")}";
            var headers = new Dictionary<string, string>{};
            headers.Add("cookie", _settings.LocustCookie);
            headers.Add("x-newrelic-id", _settings.XNewRelicId);
            headers.Add("accept", "application/json, text/plain, */*");
            return await _iApiClient.Get(uriBuilder.Uri, headers);
        }
        public string LocationQueryStringBuilder()
        {
            var builder = new StringBuilder();
            foreach (var location in locustLocations)
            {
                builder.Append($"locations[]:={location.LocationId}&");
            }
            return builder.ToString();
        }
        #endregion
        
        #region LocustLocations
        public List<LocustLocations> GetAllLocustLocations()
        {
            return locustDAL.GetAllLocations();
        }
        public List<LocustLocations> GetLocustLocationsByTeamId(string teamId)
        {
            return locustDAL.GetLocustLocationsByTeamId(teamId);
        }
        public LocustDeclinedShifts GetLocustDeclinedShiftById(string locustDeclinedShiftsId)
        {
            return locustDAL.GetDeclinedShiftById(locustDeclinedShiftsId);
        }
        #endregion
        

    }
}
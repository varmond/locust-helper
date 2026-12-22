using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Company.Models
{
        public class LocustLocation
        {
            public string id { get; set; }
            public string locationName { get; set; }
        }

        public class LocustSettings
        {
            public string LocustBaseURI { get; set; }
            public string LocustLoginUserName { get; set; }
            public string LocustLoginPassword { get; set; }
            public string LocustCookie { get; set; }            
            public string XNewRelicId { get; set; }
            public List<LocustLocation> LocustLocations { get; set; }
        }
}
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Text.Json;
using System;

namespace Company.Models
{

    public class Status
    {
        [JsonPropertyName("declined")]
        public Dictionary<string, List<Volunteer>> Declined { get; set; }
    }

    public class Schedule
    {
        public string date { get; set; }
        public List<string> shifts { get; set; }
        [JsonConverter(typeof(StatusConverter))]
        public Status status { get; set; }
        public bool hasResults { get; set; }
    } 

    public class LocustShiftStatus
    {
        public string Zone { get; set; }
        public string locationId { get; set; }
        public List<Schedule> schedules { get; set; }
    }
    public class StatusConverter : JsonConverter<Status>
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(Status);
        }

        public override Status Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var status = new Status();

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        break;
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException();
                    }

                    var propertyName = reader.GetString();

                    if (propertyName == "declined")
                    {
                        reader.Read();

                        if (reader.TokenType == JsonTokenType.StartObject)
                        {
                            status.Declined = JsonSerializer.Deserialize<Dictionary<string, List<Volunteer>>>(ref reader, options);
                        }
                        else if (reader.TokenType == JsonTokenType.StartArray)
                        {
                            status.Declined = new Dictionary<string, List<Volunteer>>();
                            var entries = JsonSerializer.Deserialize<List<Dictionary<string, List<Volunteer>>>>(ref reader, options);
                            foreach (var entry in entries)
                            {
                                foreach (var shift in entry)
                                {
                                    status.Declined[shift.Key] = shift.Value;
                                }
                            }
                        }
                        else
                        {
                            throw new JsonException("Expected object or array as value for 'declined' property.");
                        }
                    }
                    else
                    {
                        // Unknown property, skip it
                        reader.Skip();
                    }
                }
            }
            else
            {
                throw new JsonException("Expected object as the root value.");
            }

            return status;
        }

        public override void Write(Utf8JsonWriter writer, Status value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}
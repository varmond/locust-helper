using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net.Http;
using Company.Models;
using System.Text;
using System.Text.Json;
using Company.Models.Slack.Messages;

namespace Company.Managers.Api
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse> Get(Uri url, Dictionary<string, string> headers = null)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);

            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.Add(header.Key, header.Value);
                }
            }

            var response = await _httpClient.SendAsync(request);

            return new ApiResponse(response.StatusCode, await response.Content.ReadAsStringAsync());
        }
        

        public async Task<ApiResponse> Post(Uri url, object body = null, Dictionary<string, string> headers = null, object serializerType = null, string contentType = "application/json")
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url);

            if (body != null)
            {
                if (contentType == "application/json")
                {
                    var options = new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                    };
                    
                    var json = JsonSerializer.Serialize(body, options);
                    if (serializerType != null && serializerType.GetType().Name == "Message")
                    {
                        var message = JsonSerializer.Deserialize<Message>(body.ToString());
                        json = JsonSerializer.Serialize<Message>(message, options);
                    }
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                }
                else if (contentType == "application/x-www-form-urlencoded")
                {
                    var formData = (List<KeyValuePair<string, string>>)body;

                    request.Content = new FormUrlEncodedContent(formData);
                }
                else
                {
                    throw new ArgumentException($"Invalid content type '{contentType}'");
                }
            }

            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.Add(header.Key, header.Value);
                }
            }

            var response = await _httpClient.SendAsync(request);

            return new ApiResponse(response.StatusCode, await response.Content.ReadAsStringAsync());
        }
    }
}
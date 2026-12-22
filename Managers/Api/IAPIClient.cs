using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Company.Models;

namespace Company.Managers.Api
{
    public interface IApiClient
    {
        Task<ApiResponse> Get(Uri uri, Dictionary<string, string> headers = null);
        Task<ApiResponse> Post(Uri uri, object body = null, Dictionary<string, string> headers = null, object serializerType = null, string contentType = "application/json");
    } 
}
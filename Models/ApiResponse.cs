using System.Net;

namespace Company.Models
{
    public class ApiResponse
    {
        public HttpResponseHeader Headers{ get; }
        public HttpStatusCode StatusCode { get; }
        public string Content { get; }

        public ApiResponse(HttpStatusCode statusCode, string content)
        {
            StatusCode = statusCode;
            Content = content;
        }
    }
    
}

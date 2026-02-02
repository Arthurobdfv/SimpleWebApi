using System.Net;

namespace SimpleWebApi.Filters
{
    public class ExceptionResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public string MessageToReturn { get; set; }
        public Exception ExceptionToLog { get; set; }
    }
}

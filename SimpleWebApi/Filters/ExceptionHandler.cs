using SimpleWebApi.Common.Enums;
using SimpleWebApi.Common.Exceptions;
using System.Net;

namespace SimpleWebApi.Filters
{
    public class ExceptionHandler
    {
        private static readonly string _invalidRequestMessage = TranslationKeys.BadRequest.ToString();
        private static readonly string _defaultErrorMessage = TranslationKeys.InternalServerError.ToString();

        public static ExceptionResponse Handle(Exception exception) {
            var status = GetStatus(exception);

            if(exception is Common.Exceptions.ApplicationException preconditionException)
            {
                return new ExceptionResponse
                {
                    StatusCode = status,
                    MessageToReturn = preconditionException.Message,
                    ExceptionToLog = exception
                };
            }
            var message = status == HttpStatusCode.BadRequest ? _invalidRequestMessage : _defaultErrorMessage;

            return new ExceptionResponse
            {
                StatusCode = status,
                MessageToReturn = message,
                ExceptionToLog = exception
            };
        }

        private static HttpStatusCode GetStatus(Exception exception)
        {
            if(exception is PreconditionException || exception?.InnerException is PreconditionException)
            {
                return HttpStatusCode.PreconditionFailed;
            }

            switch (exception)
            {
                case BadRequestException:
                    return HttpStatusCode.BadRequest;
                case NotFoundException:
                case KeyNotFoundException:
                    return HttpStatusCode.NotFound;
                case UnauthorizedAccessException:
                    return HttpStatusCode.Unauthorized;
                default:
                    return HttpStatusCode.InternalServerError;
            }
        }
    }
}

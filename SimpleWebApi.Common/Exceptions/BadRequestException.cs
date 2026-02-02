using SimpleWebApi.Common.Enums;

namespace SimpleWebApi.Common.Exceptions
{
    public class BadRequestException : ApplicationException
    {
        public BadRequestException(string message) : base(message)
        {
        }

        public BadRequestException(TranslationKeys key) : base(key)
        {
        }

        public BadRequestException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public BadRequestException(TranslationKeys key, Exception innerException) : base(key, innerException)
        {
        }

        public BadRequestException(TranslationKeys key, Exception innerException, object extraInfo) : base(key, innerException, extraInfo)
        {
        }
    }
}

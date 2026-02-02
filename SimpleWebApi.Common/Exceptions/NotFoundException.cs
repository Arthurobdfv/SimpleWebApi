using SimpleWebApi.Common.Enums;

namespace SimpleWebApi.Common.Exceptions
{
    public class NotFoundException : ApplicationException
    {
        public NotFoundException(string message) : base(message)
        {
        }

        public NotFoundException(TranslationKeys key) : base(key)
        {
        }

        public NotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public NotFoundException(TranslationKeys key, Exception innerException) : base(key, innerException)
        {
        }

        public NotFoundException(TranslationKeys key, Exception innerException, object extraInfo) : base(key, innerException, extraInfo)
        {
        }
    }
}

using SimpleWebApi.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleWebApi.Common.Exceptions
{
    public class PreconditionException : ApplicationException
    {
        public PreconditionException(string message) : base(message)
        {
        }

        public PreconditionException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public PreconditionException(TranslationKeys key) : base(key)
        {
        }

        public PreconditionException(TranslationKeys key, Exception innerException) : base(key, innerException)
        {
        }

        public PreconditionException(TranslationKeys key, Exception innerException, object extraInfo) : base(key, innerException, extraInfo)
        {
        }
    }
}

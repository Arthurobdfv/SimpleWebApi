using SimpleWebApi.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleWebApi.Common.Exceptions
{
    public abstract class ApplicationException : Exception
    {
        protected ApplicationException(string message) : base(message)
        {
        }

        protected ApplicationException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected ApplicationException(TranslationKeys key) : this(key.ToString())
        {
        }

        protected ApplicationException(TranslationKeys key, Exception innerException) : this(key.ToString(), innerException)
        {
        }

        protected ApplicationException(TranslationKeys key, Exception innerException, object extraInfo) : this(key, innerException)
        {
            Data.Add("ExtraInfo", extraInfo);   
        }
    }
}

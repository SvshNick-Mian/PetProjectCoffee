using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Exceptions
{
    //Кастомное исключение, чтобы отличать от стандартного
    public abstract class AppException : Exception
    {
        protected AppException(string message) : base(message) { }
    }
}

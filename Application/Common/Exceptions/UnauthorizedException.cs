using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Exceptions
{
    //401 (login error)
    public sealed class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message) : base(message) { }
    }
}

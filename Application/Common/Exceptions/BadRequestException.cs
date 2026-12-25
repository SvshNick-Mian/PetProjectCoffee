using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Exceptions
{
    //400 (business failure)
    public sealed class BadRequestException : AppException
    {
        public BadRequestException(string message) : base(message) { }
    }
}

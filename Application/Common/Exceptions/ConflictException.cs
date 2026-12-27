using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Exceptions
{
    //409 (Email is taken)
    public sealed class ConflictException : AppException
    {
        public ConflictException(string message) : base(message) { }
    }
}

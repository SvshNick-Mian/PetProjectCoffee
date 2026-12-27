using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Exceptions
{
    //404 (not found)
    public sealed class NotFoundException : AppException
    {
        public NotFoundException(string message) : base(message) { }
    }
}

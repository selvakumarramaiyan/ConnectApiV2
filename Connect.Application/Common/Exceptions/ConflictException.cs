using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Exceptions
{
    public sealed class ConflictException : Exception
    {
        public ConflictException(string message)
            : base(message)
        {
        }
    }
}

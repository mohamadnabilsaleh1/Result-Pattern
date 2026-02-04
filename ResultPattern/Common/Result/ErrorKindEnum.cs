using System;
using System.Collections.Generic;
using System.Text;

namespace ResultPattern.Common.Result
{
    public enum ErrorKindEnum
    {
        Failure,
        Unexpected,
        Validation,
        Conflict,
        NotFound,
        Unauthorized,
        Forbidden,
    }
}

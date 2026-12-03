using System;
using System.Collections.Generic;
using System.Text;

namespace Modules.Common.Domain.Results;

public enum ErrorType
{
    Failure,
    Unexpected,
    Validation,
    Conflict,
    NotFound,
    Unauthorized,
    Forbidden,
}

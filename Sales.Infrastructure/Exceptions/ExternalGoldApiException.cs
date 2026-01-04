using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Infrastructure.Exceptions
{
    public class ExternalGoldApiException(string message) : Exception(message)
    {
    }
}

using System;

namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices
{
    public class ApiGatewayDownException : Exception
    {
        public ApiGatewayDownException(string message) : base(message)
        {
        }
    }
}

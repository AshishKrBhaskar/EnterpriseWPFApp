using System;

namespace EnterpriseWPFApp.Shared.Exceptions
{
    public class BusinessException : Exception
    {
        public string ErrorCode { get; set; }

        public BusinessException(string message, string errorCode = "GENERAL_ERROR", Exception? innerException = null)
            : base(message, innerException)
        {
            ErrorCode = errorCode;
        }
    }
}
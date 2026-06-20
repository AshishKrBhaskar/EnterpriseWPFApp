using System;
using System.Collections.Generic;
using System.Linq;

namespace EnterpriseWPFApp.Shared.Validation
{
    public class ValidationResult
    {
        public bool IsValid { get; private set; }
        public List<ValidationError> Errors { get; private set; } = new();

        public static ValidationResult Success() => new() { IsValid = true };

        public static ValidationResult Failure(params ValidationError[] errors) =>
            new() { IsValid = false, Errors = errors.ToList() };

        public static ValidationResult Failure(string propertyName, string message) =>
            Failure(new ValidationError { PropertyName = propertyName, Message = message });
    }

    public class ValidationError
    {
        public string PropertyName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
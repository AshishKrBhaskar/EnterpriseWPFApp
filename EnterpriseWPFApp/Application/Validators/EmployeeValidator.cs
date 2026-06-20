using EnterpriseWPFApp.Application.DTOs;
using EnterpriseWPFApp.Shared.Validation;
using System;
using System.Collections.Generic;

namespace EnterpriseWPFApp.Application.Validators
{
    public class EmployeeValidator
    {
        public static ValidationResult Validate(EmployeeDTO employee)
        {
            var errors = new List<ValidationError>();

            if (string.IsNullOrWhiteSpace(employee.FirstName))
                errors.Add(new ValidationError { PropertyName = nameof(employee.FirstName), Message = "First name is required" });

            if (string.IsNullOrWhiteSpace(employee.LastName))
                errors.Add(new ValidationError { PropertyName = nameof(employee.LastName), Message = "Last name is required" });

            if (string.IsNullOrWhiteSpace(employee.Email) || !IsValidEmail(employee.Email))
                errors.Add(new ValidationError { PropertyName = nameof(employee.Email), Message = "Valid email is required" });

            if (string.IsNullOrWhiteSpace(employee.EmployeeCode))
                errors.Add(new ValidationError { PropertyName = nameof(employee.EmployeeCode), Message = "Employee code is required" });

            if (employee.DepartmentId <= 0)
                errors.Add(new ValidationError { PropertyName = nameof(employee.DepartmentId), Message = "Valid department is required" });

            if (employee.RoleId <= 0)
                errors.Add(new ValidationError { PropertyName = nameof(employee.RoleId), Message = "Valid role is required" });

            if (employee.Salary < 0)
                errors.Add(new ValidationError { PropertyName = nameof(employee.Salary), Message = "Salary cannot be negative" });

            if (employee.DateOfBirth >= DateTime.Now)
                errors.Add(new ValidationError { PropertyName = nameof(employee.DateOfBirth), Message = "Date of birth must be in the past" });

            return errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Failure(errors.ToArray());
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
using EnterpriseWPFApp.Application.DTOs;
using EnterpriseWPFApp.Shared.Validation;
using System.Collections.Generic;

namespace EnterpriseWPFApp.Application.Services
{
    /// <summary>
    /// Employee business logic interface.
    /// Defines all employee-related operations at business logic level.
    /// Sits between UI (ViewModel) and data access (Repository).
    /// 
    /// DESIGN PATTERNS:
    /// - Service Pattern - Encapsulates business logic
    /// - Facade Pattern - Simplifies complex repository operations
    /// - Business Logic Layer Pattern - Separates business rules from data access
    /// 
    /// SOLID PRINCIPLES:
    /// - Interface Segregation - Focused employee operations interface
    /// - Dependency Inversion - Clients depend on IEmployeeService abstraction
    /// - Single Responsibility - Only employee business logic
    /// 
    /// BENEFITS:
    /// - Testability - Mock service for unit testing UI
    /// - Reusability - Service can be used from UI, API, batch jobs, etc.
    /// - Centralization - All employee logic in one place
    /// - Flexibility - Easy to add business rules (validation, notifications, etc.)
    /// </summary>
    public interface IEmployeeService
    {
        // ============================================
        // READ OPERATIONS
        // ============================================
        /// <summary>
        /// Retrieves single employee by Id.
        /// May return null if employee doesn't exist.
        /// OPERATION: Business logic read (validates permissions, logs, etc.)
        /// </summary>
        EmployeeDTO? GetEmployeeById(int id);

        /// <summary>
        /// Retrieves all employees.
        /// Filtered to active employees only.
        /// OPERATION: List all employees for display
        /// </summary>
        IList<EmployeeDTO> GetAllEmployees();

        /// <summary>
        /// Retrieves all employees in a specific department.
        /// Useful for department-level views.
        /// OPERATION: Filter employees by department
        /// </summary>
        IList<EmployeeDTO> GetEmployeesByDepartment(int departmentId);

        // ============================================
        // CREATE OPERATION
        // ============================================
        /// <summary>
        /// Creates new employee with validation and business rules.
        /// Validates input, checks for duplicates, applies business logic.
        /// OPERATION: CREATE with validation and transactions
        /// PATTERN: Command Pattern - Encapsulated create operation
        /// </summary>
        EmployeeDTO CreateEmployee(EmployeeDTO employeeDto);

        // ============================================
        // UPDATE OPERATION
        // ============================================
        /// <summary>
        /// Updates existing employee with validation.
        /// Validates input, ensures employee exists, applies business rules.
        /// OPERATION: UPDATE with validation and transactions
        /// </summary>
        EmployeeDTO UpdateEmployee(EmployeeDTO employeeDto);

        // ============================================
        // DELETE OPERATION
        // ============================================
        /// <summary>
        /// Deletes (soft delete) employee by Id.
        /// Performs validation and auditing.
        /// OPERATION: DELETE (logical) with validation
        /// </summary>
        void DeleteEmployee(int id);

        // ============================================
        // VALIDATION
        // ============================================
        /// <summary>
        /// Validates employee data.
        /// Returns validation result with errors.
        /// PATTERN: Validation Pattern - Separate validation logic
        /// </summary>
        ValidationResult ValidateEmployee(EmployeeDTO employeeDto);
    }
}
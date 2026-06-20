using EnterpriseWPFApp.Domain.Entities;
using EnterpriseWPFApp.Shared.Logging;
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace EnterpriseWPFApp.Infrastructure.Repositories
{
    /// <summary>
    /// Interface for Employee-specific repository operations.
    /// Extends generic IRepository<Employee> with domain-specific queries.
    /// 
    /// DESIGN PATTERNS:
    /// - Repository Pattern - Encapsulates Employee data access
    /// - Specification Pattern - Specialized queries for Employee aggregate
    /// 
    /// SOLID PRINCIPLES:
    /// - Interface Segregation - Focused Employee-specific methods
    /// - Liskov Substitution - Can be used anywhere IRepository<Employee> is expected
    /// - Dependency Inversion - Consumers depend on interface, not concrete class
    /// </summary>
    public interface IEmployeeRepository : IRepository<Employee>
    {
        // ============================================
        // DOMAIN-SPECIFIC QUERY METHODS
        // ============================================
        /// <summary>
        /// Retrieves employee by unique employee code.
        /// Example: "EMP001", "EMP002"
        /// PATTERN: Natural Key Lookup - Query by business identifier
        /// </summary>
        Employee? GetByEmployeeCode(string employeeCode);

        /// <summary>
        /// Retrieves all employees in a specific department.
        /// Useful for department-level reporting and operations.
        /// OPERATION: SELECT * FROM Employees WHERE DepartmentId = ? AND IsActive = 1
        /// </summary>
        IList<Employee> GetByDepartment(int departmentId);

        /// <summary>
        /// Retrieves all employees with a specific role/title.
        /// Useful for role-based operations (e.g., get all managers).
        /// OPERATION: SELECT * FROM Employees WHERE RoleId = ? AND IsActive = 1
        /// </summary>
        IList<Employee> GetByRole(int roleId);
    }

    /// <summary>
    /// Concrete implementation of Employee repository.
    /// Provides Employee-specific data access operations.
    /// 
    /// DESIGN PATTERNS:
    /// - Repository Pattern - Implements data access abstraction
    /// - Template Method Pattern - Inherits generic operations from Repository<T>
    /// - Inheritance Pattern - Extends Repository<Employee>
    /// 
    /// SOLID PRINCIPLES:
    /// - Single Responsibility - Only handles Employee data access
    /// - Dependency Inversion - Depends on ISession and ILogger interfaces
    /// - Liskov Substitution - Proper substitute for IEmployeeRepository
    /// </summary>
    public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
    {
        // ============================================
        // CONSTRUCTOR - DEPENDENCY INJECTION
        // ============================================
        /// <summary>
        /// Constructor calls base constructor with dependencies.
        /// PATTERN: Constructor Injection - Dependencies provided at creation
        /// PRINCIPLE: Dependency Inversion - Depends on abstractions
        /// </summary>
        public EmployeeRepository(ISession session, ILogger logger) 
            : base(session, logger) { } // Call base constructor with injected dependencies

        // ============================================
        // EMPLOYEE-SPECIFIC QUERY METHODS
        // ============================================
        /// <summary>
        /// Retrieves employee by unique employee code.
        /// QUERY: SELECT * FROM Employees WHERE EmployeeCode = ? AND IsActive = 1
        /// PERFORMANCE: Should have database index on EmployeeCode for speed
        /// Returns: Single employee or null if not found
        /// </summary>
        public Employee? GetByEmployeeCode(string employeeCode)
        {
            // Log the query for debugging
            _logger.LogDebug($"Fetching employee with code: {employeeCode}");

            // LINQ query: Use FirstOrDefault to get single result or null
            // _session.Query<Employee>() = Create queryable Employee context
            // .FirstOrDefault(...) = Execute and return first match or null
            // Soft delete filter: IsActive == true
            return _session.Query<Employee>()
                .FirstOrDefault(x => x.EmployeeCode == employeeCode && x.IsActive);
        }

        /// <summary>
        /// Retrieves all employees in a department.
        /// QUERY: SELECT * FROM Employees WHERE DepartmentId = ? AND IsActive = 1
        /// PATTERN: Specification Pattern - Encapsulate department filter
        /// </summary>
        public IList<Employee> GetByDepartment(int departmentId)
        {
            _logger.LogDebug($"Fetching employees in department: {departmentId}");

            // Query employees matching department and active status
            // .ToList() = Execute query and return all matching records
            return _session.Query<Employee>()
                .Where(x => x.DepartmentId == departmentId && x.IsActive)
                .ToList();
        }

        /// <summary>
        /// Retrieves all employees with a specific role.
        /// QUERY: SELECT * FROM Employees WHERE RoleId = ? AND IsActive = 1
        /// PATTERN: Specification Pattern - Encapsulate role filter
        /// USECASE: Get all managers, all developers, etc.
        /// </summary>
        public IList<Employee> GetByRole(int roleId)
        {
            _logger.LogDebug($"Fetching employees with role: {roleId}");

            // Query employees matching role and active status
            return _session.Query<Employee>()
                .Where(x => x.RoleId == roleId && x.IsActive)
                .ToList();
        }
    }
}
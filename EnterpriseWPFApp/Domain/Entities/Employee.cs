using System;

namespace EnterpriseWPFApp.Domain.Entities
{
    /// <summary>
    /// Employee domain entity representing a company employee.
    /// Contains all business properties related to an employee.
    /// 
    /// DESIGN PATTERNS:
    /// - Entity Pattern: Represents a domain concept (Employee)
    /// - Aggregate Root Pattern: Employee is root of Employee aggregate
    /// - Value Object Pattern: FullName computed property
    /// 
    /// SOLID PRINCIPLES:
    /// - Single Responsibility: Employee only contains employee-specific properties
    /// - Open/Closed: Can add new properties without changing existing logic
    /// - Liskov Substitution: Employee is-a BaseEntity
    /// - Dependency Inversion: References Department and Role via navigation properties (lazy loading)
    /// </summary>
    public class Employee : BaseEntity // INHERITANCE: Extends BaseEntity to get Id, CreatedDate, etc.
    {
        // ============================================
        // CORE EMPLOYEE PROPERTIES
        // ============================================
        /// <summary>Employee's first name. Required business data.</summary>
        public virtual string FirstName { get; set; } = string.Empty;

        /// <summary>Employee's last name. Required business data.</summary>
        public virtual string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Employee's unique email address.
        /// Unique constraint in database prevents duplicates.
        /// PATTERN: Value Object - Email is immutable, uniquely identifies employee
        /// </summary>
        public virtual string Email { get; set; } = string.Empty;

        /// <summary>Employee's contact phone number. Optional information.</summary>
        public virtual string PhoneNumber { get; set; } = string.Empty;

        /// <summary>Employee's date of birth. Used for age calculations.</summary>
        public virtual DateTime DateOfBirth { get; set; }

        /// <summary>Employee's physical address for company records.</summary>
        public virtual string Address { get; set; } = string.Empty;

        /// <summary>
        /// Unique employee code/number (e.g., "EMP001").
        /// Unique constraint prevents duplicates.
        /// PATTERN: Natural Key - Business identifier alongside database Id
        /// </summary>
        public virtual string EmployeeCode { get; set; } = string.Empty;

        /// <summary>Date when employee was hired. Important for employment history.</summary>
        public virtual DateTime HireDate { get; set; }

        /// <summary>Employee's salary. Financial data requiring careful management.</summary>
        public virtual decimal Salary { get; set; }

        // ============================================
        // FOREIGN KEYS
        // ============================================
        /// <summary>
        /// Foreign key reference to Department.
        /// Denormalized in Employee table for performance.
        /// PATTERN: Foreign Key Pattern - Links to related entity
        /// </summary>
        public virtual int DepartmentId { get; set; }

        /// <summary>
        /// Foreign key reference to Role.
        /// Denormalized in Employee table for performance.
        /// PATTERN: Foreign Key Pattern - Links to related entity
        /// </summary>
        public virtual int RoleId { get; set; }

        // ============================================
        // NAVIGATION PROPERTIES (For Object Graph)
        // ============================================
        /// <summary>
        /// Navigation property to related Department entity.
        /// Nullable because relationship might be lazy-loaded.
        /// NHibernate populates this via mapping configuration.
        /// PATTERN: Lazy Loading - Relationship loaded on demand
        /// PATTERN: Association Pattern - Object graph navigation
        /// </summary>
        public virtual Department? Department { get; set; }

        /// <summary>
        /// Navigation property to related Role entity.
        /// Nullable because relationship might be lazy-loaded.
        /// PATTERN: Lazy Loading - Relationship loaded on demand
        /// PATTERN: Association Pattern - Object graph navigation
        /// </summary>
        public virtual Role? Role { get; set; }

        // ============================================
        // COMPUTED PROPERTIES (Read-Only)
        // ============================================
        /// <summary>
        /// Computed property combining first and last name.
        /// Expression-bodied property (modern C# syntax).
        /// PATTERN: Value Object - Derived value from state
        /// BENEFIT: Encapsulation - Clients don't need to concatenate strings
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";
    }
}
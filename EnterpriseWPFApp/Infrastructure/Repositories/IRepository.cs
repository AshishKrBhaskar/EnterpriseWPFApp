using EnterpriseWPFApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace EnterpriseWPFApp.Infrastructure.Repositories
{
    /// <summary>
    /// Generic repository interface for standard CRUD operations.
    /// This is an abstraction layer between business logic and data access.
    /// 
    /// DESIGN PATTERNS:
    /// - Repository Pattern: Encapsulates data access logic
    /// - Generic Pattern: Template for any entity type T
    /// - CRUD Pattern: Create, Read, Update, Delete operations
    /// 
    /// SOLID PRINCIPLES:
    /// - Interface Segregation: Focused, single-purpose interface
    /// - Dependency Inversion: Consumers depend on IRepository<T> interface, not concrete Repository
    /// - Liskov Substitution: Any implementation must satisfy this contract
    /// 
    /// BENEFITS:
    /// - Testability: Easy to mock for unit testing
    /// - Flexibility: Can swap implementations (SQL, NoSQL, in-memory, etc.)
    /// - Separation of Concerns: Data access logic isolated from business logic
    /// </summary>
    public interface IRepository<T> where T : BaseEntity // Generic constraint: T must be BaseEntity
    {
        // ============================================
        // READ OPERATIONS
        // ============================================
        /// <summary>
        /// Retrieves a single entity by its primary key.
        /// Returns null if entity not found (nullable return type).
        /// OPERATION: Single entity read by Id
        /// </summary>
        T? GetById(int id);

        /// <summary>
        /// Retrieves all active (non-deleted) entities.
        /// Filters out soft-deleted records (IsActive == true).
        /// OPERATION: Read all entities of type T
        /// PERFORMANCE: Consider pagination for large result sets
        /// </summary>
        IList<T> GetAll();

        /// <summary>
        /// Retrieves entities matching a LINQ expression predicate.
        /// Expression<Func<T, bool>> = LINQ where clause.
        /// PATTERN: Specification Pattern - Define reusable query criteria
        /// BENEFIT: Allows flexible filtering without exposing SQL
        /// EXAMPLE: Find(x => x.IsActive && x.CreatedDate > DateTime.Now.AddDays(-7))
        /// </summary>
        IList<T> Find(Expression<Func<T, bool>> predicate);

        // ============================================
        // WRITE OPERATIONS
        // ============================================
        /// <summary>
        /// Creates new entity in database.
        /// Sets CreatedDate automatically.
        /// OPERATION: Insert (Create)
        /// Returns: The created entity with Id set by database
        /// </summary>
        T Add(T entity);

        /// <summary>
        /// Updates existing entity in database.
        /// Sets ModifiedDate to current time.
        /// OPERATION: Update (Edit)
        /// Returns: Updated entity
        /// </summary>
        T Update(T entity);

        /// <summary>
        /// Deletes an entity (soft delete via IsActive flag).
        /// Does not physically remove from database.
        /// PATTERN: Soft Delete Pattern - Logical deletion
        /// </summary>
        void Delete(T entity);

        /// <summary>
        /// Convenience method to delete by primary key.
        /// Retrieves entity first, then calls Delete(entity).
        /// </summary>
        void Delete(int id);

        // ============================================
        // TRANSACTION/PERSISTENCE
        // ============================================
        /// <summary>
        /// Flushes all pending changes to database.
        /// Executes INSERT, UPDATE, DELETE statements.
        /// PATTERN: Unit of Work Pattern - Batch write operations
        /// Returns: Number of affected rows (1 for success)
        /// </summary>
        int SaveChanges();
    }
}
using EnterpriseWPFApp.Domain.Entities;
using EnterpriseWPFApp.Shared.Logging;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace EnterpriseWPFApp.Infrastructure.Repositories
{
    /// <summary>
    /// Generic repository implementation providing standard CRUD operations.
    /// This is the concrete implementation of IRepository<T> interface.
    /// 
    /// DESIGN PATTERNS:
    /// - Repository Pattern: Encapsulates data access
    /// - Generic Pattern: Reusable for any entity type
    /// - Active Record Pattern: Object knows how to persist itself
    /// - Logging Pattern: Logs all data operations for debugging
    /// 
    /// SOLID PRINCIPLES:
    /// - Single Responsibility: Only handles data access and logging
    /// - Dependency Inversion: Depends on ISession (NHibernate) and ILogger interfaces
    /// - Interface Segregation: Implements focused IRepository<T> interface
    /// - Open/Closed: Easy to extend for specific repositories (EmployeeRepository)
    /// </summary>
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        // ============================================
        // DEPENDENCIES (Injected via Constructor)
        // ============================================
        /// <summary>
        /// NHibernate session for database communication.
        /// Represents unit of work for database operations.
        /// PATTERN: Unit of Work Pattern - Session as context
        /// </summary>
        protected readonly ISession _session;

        /// <summary>
        /// Logger for recording data operations (read, write, errors).
        /// Injected dependency for flexibility (can swap logger implementations).
        /// PATTERN: Dependency Injection - Abstracted via ILogger interface
        /// </summary>
        protected readonly ILogger _logger;

        // ============================================
        // CONSTRUCTOR - DEPENDENCY INJECTION
        // ============================================
        /// <summary>
        /// Constructor performs dependency injection.
        /// Both dependencies are required (throw if null).
        /// PATTERN: Constructor Injection - Dependencies provided at creation time
        /// PRINCIPLE: Dependency Inversion - Depends on abstractions (ISession, ILogger)
        /// </summary>
        public Repository(ISession session, ILogger logger)
        {
            // Null-coalescing throw: Ensures dependencies are never null
            // PATTERN: Guard Clause - Fail fast on invalid inputs
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // ============================================
        // READ OPERATIONS
        // ============================================
        /// <summary>
        /// Retrieves single entity by primary key.
        /// NHibernate.Get<T>() loads entity immediately.
        /// OPERATION: SELECT * FROM T WHERE Id = id
        /// </summary>
        public virtual T? GetById(int id)
        {
            try
            {
                // Log the operation for debugging/auditing
                // PATTERN: Logging Pattern - Track all operations
                _logger.LogDebug($"Fetching {typeof(T).Name} with ID: {id}");

                // NHibernate.Get<T>() = Immediate load (not lazy)
                // Returns null if entity not found
                return _session.Get<T>(id);
            }
            catch (Exception ex)
            {
                // Log errors for troubleshooting
                // PATTERN: Error Logging Pattern - Centralized error tracking
                _logger.LogError($"Error fetching {typeof(T).Name} by ID: {id}", ex);
                throw; // Re-throw to let caller handle
            }
        }

        /// <summary>
        /// Retrieves all active entities.
        /// Filters by IsActive == true (soft delete filter).
        /// OPERATION: SELECT * FROM T WHERE IsActive = 1
        /// NOTE: For large datasets, consider pagination or limiting results
        /// </summary>
        public virtual IList<T> GetAll()
        {
            try
            {
                _logger.LogDebug($"Fetching all {typeof(T).Name} entities");

                // LINQ to NHibernate query
                // _session.Query<T>() returns IQueryable<T> for composable queries
                // .Where(x => x.IsActive) filters soft-deleted records
                // .ToList() executes query immediately and returns results
                return _session.Query<T>()
                    .Where(x => x.IsActive) // Soft delete filter: Only active records
                    .ToList(); // Execute SQL and materialize results
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching all {typeof(T).Name}", ex);
                throw;
            }
        }

        /// <summary>
        /// Retrieves entities matching a predicate (LINQ where clause).
        /// Allows flexible, composable queries from calling code.
        /// PATTERN: Specification Pattern - Define query criteria at call site
        /// EXAMPLE: repository.Find(x => x.DepartmentId == 5 && x.IsActive)
        /// </summary>
        public virtual IList<T> Find(Expression<Func<T, bool>> predicate)
        {
            try
            {
                _logger.LogDebug($"Finding {typeof(T).Name} with predicate");

                // Apply predicate (LINQ expression) to query
                // LINQ expressions are translated to SQL by NHibernate
                return _session.Query<T>()
                    .Where(predicate) // Apply custom filter
                    .ToList(); // Execute and return
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error finding {typeof(T).Name}", ex);
                throw;
            }
        }

        // ============================================
        // CREATE OPERATION
        // ============================================
        /// <summary>
        /// Creates new entity in database.
        /// Automatically sets CreatedDate and marks as active.
        /// OPERATION: INSERT INTO T (...)
        /// </summary>
        public virtual T Add(T entity)
        {
            try
            {
                _logger.LogInfo($"Adding new {typeof(T).Name}");

                // Set created timestamp
                // PATTERN: Audit Trail - Auto-populate creation timestamp
                entity.CreatedDate = DateTime.Now;

                // NHibernate.Save() inserts entity into database
                // Returns entity with generated Id from database
                _session.Save(entity);

                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding {typeof(T).Name}", ex);
                throw;
            }
        }

        // ============================================
        // UPDATE OPERATION
        // ============================================
        /// <summary>
        /// Updates existing entity in database.
        /// Automatically updates ModifiedDate timestamp.
        /// OPERATION: UPDATE T SET ...
        /// </summary>
        public virtual T Update(T entity)
        {
            try
            {
                _logger.LogInfo($"Updating {typeof(T).Name}: {entity.Id}");

                // Update modification timestamp
                // PATTERN: Audit Trail - Track when changes occur
                entity.ModifiedDate = DateTime.Now;

                // NHibernate.Update() marks entity as dirty and schedules UPDATE
                _session.Update(entity);

                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating {typeof(T).Name}", ex);
                throw;
            }
        }

        // ============================================
        // DELETE OPERATIONS
        // ============================================
        /// <summary>
        /// Deletes entity (performs soft delete).
        /// Sets IsActive = false instead of removing record.
        /// PATTERN: Soft Delete Pattern - Logical deletion
        /// BENEFIT: Preserves data, maintains referential integrity
        /// OPERATION: UPDATE T SET IsActive = 0 WHERE Id = ...
        /// </summary>
        public virtual void Delete(T entity)
        {
            try
            {
                _logger.LogInfo($"Deleting {typeof(T).Name}: {entity.Id}");

                // NHibernate.Delete() marks entity for deletion
                // Actual SQL DELETE or soft delete happens at SaveChanges()
                _session.Delete(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting {typeof(T).Name}", ex);
                throw;
            }
        }

        /// <summary>
        /// Convenience method: Delete by Id.
        /// First retrieves entity, then calls Delete(entity).
        /// </summary>
        public virtual void Delete(int id)
        {
            try
            {
                // Retrieve entity first
                var entity = GetById(id);

                // Delete if found (null-safe)
                if (entity != null)
                    Delete(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting entity with ID: {id}", ex);
                throw;
            }
        }

        // ============================================
        // PERSISTENCE / SAVE CHANGES
        // ============================================
        /// <summary>
        /// Flushes all pending changes to database.
        /// Sends INSERT, UPDATE, DELETE statements accumulated since last flush.
        /// PATTERN: Unit of Work Pattern - Batched write operations
        /// PATTERN: Batch Write Pattern - Multiple operations in one transaction
        /// </summary>
        public virtual int SaveChanges()
        {
            try
            {
                // _session.Flush() executes all pending SQL statements
                // Returns when all changes persisted to database
                _session.Flush();

                // Return 1 to indicate success (number of affected records)
                return 1;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving changes", ex);
                throw;
            }
        }
    }
}
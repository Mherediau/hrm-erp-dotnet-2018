using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace HRM.Data.Repositories
{
    /// <summary>
    /// Generic repository interface for common data access operations.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Gets an entity by its ID.
        /// </summary>
        T GetById(int id);

        /// <summary>
        /// Gets all entities.
        /// </summary>
        IEnumerable<T> GetAll();

        /// <summary>
        /// Finds entities based on a predicate.
        /// </summary>
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Gets a single entity based on a predicate.
        /// </summary>
        T SingleOrDefault(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Adds a new entity.
        /// </summary>
        void Add(T entity);

        /// <summary>
        /// Adds a range of entities.
        /// </summary>
        void AddRange(IEnumerable<T> entities);

        /// <summary>
        /// Updates an existing entity.
        /// </summary>
        void Update(T entity);

        /// <summary>
        /// Removes an entity.
        /// </summary>
        void Remove(T entity);

        /// <summary>
        /// Removes a range of entities.
        /// </summary>
        void RemoveRange(IEnumerable<T> entities);

        /// <summary>
        /// Gets the queryable for complex queries.
        /// </summary>
        IQueryable<T> AsQueryable();
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Infra.Communication
{
    public class CRUDResponse<TEntity> : BaseResponse where TEntity : class
    {
        public TEntity Entity { get; protected set; }
        private CRUDResponse(bool success, string message, TEntity entity) : base(success, message)
        {
            Entity = entity;
        }
        /// <summary>
        /// Creates a success response.
        /// </summary>
        /// <param name="entity">Saved Entity.</param>
        /// <returns>Response.</returns>
        public CRUDResponse(TEntity entity) : this(true, string.Empty, entity)
        { }

        /// <summary>
        /// Creates am error response.
        /// </summary>
        /// <param name="message">Error message.</param>
        /// <returns>Response.</returns>
        public CRUDResponse(string message) : this(false, message, null)
        { }
    }
}

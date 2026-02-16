using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Vazhegoon.Infra.Helper
{
    public static class ExpressionHelper
    {
        public static Expression<Func<TEntity, TKey>> OrderBy<TEntity,TKey>(string propertyName)
        {
            var parameter = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(parameter, propertyName);
            return Expression.Lambda<Func<TEntity, TKey>>(property,parameter);
        }
    }
}

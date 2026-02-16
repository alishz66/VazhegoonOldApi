using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using Remotion.Linq.Parsing.Structure;
using Vazhegoon.Infra.Models.Fetching;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Vazhegoon.Infra.Extensions
{
    class ExprVisitor:ExpressionVisitor
    {
        bool hasOrderBy;
        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            if (node.Method.Name.EndsWith("OrderBy"))
                hasOrderBy = true;
            return base.VisitMethodCall(node);
        }
        protected override Expression VisitConditional(ConditionalExpression node)
        {
            return base.VisitConditional(node);
        }
        protected override ElementInit VisitElementInit(ElementInit node)
        {
            return base.VisitElementInit(node);
        }
        protected override Expression VisitExtension(Expression node)
        {
            return base.VisitExtension(node);
        }
        protected override Expression VisitLambda<T>(Expression<T> node)
        {
            return base.VisitLambda(node);
        }
        protected override Expression VisitMember(MemberExpression node)
        {
            return base.VisitMember(node);
        }
        protected override Expression VisitParameter(ParameterExpression node)
        {
            return base.VisitParameter(node);
        }
        public bool HasOrderBy()
        {
            return hasOrderBy;
        }
    }
    public static class IQueryableExtensions
    {
        private static readonly TypeInfo QueryCompilerTypeInfo;
        private static readonly FieldInfo QueryCompilerField;
        private static readonly FieldInfo DataBaseField;
        private static readonly FieldInfo QueryModelGeneratorField;
        private static readonly PropertyInfo DatabaseDependenciesField;
        static IQueryableExtensions()
        {
            QueryCompilerTypeInfo = typeof(QueryCompiler).GetTypeInfo();

            QueryCompilerField = typeof(EntityQueryProvider).GetTypeInfo().DeclaredFields.First(x => x.Name == "_queryCompiler");
            QueryModelGeneratorField = typeof(QueryCompiler).GetTypeInfo().DeclaredFields.First(x => x.Name == "_queryModelGenerator");
            DataBaseField = QueryCompilerTypeInfo.DeclaredFields.Single(x => x.Name == "_database");
            DatabaseDependenciesField = typeof(Microsoft.EntityFrameworkCore.Storage.Database).GetTypeInfo().DeclaredProperties.Single(x => x.Name == "Dependencies");
        }
        //public static string ToSql<TEntity>(this IQueryable<TEntity> query) where TEntity : class
        //{
        //    if (!(query is EntityQueryable<TEntity>) && !(query is InternalDbSet<TEntity>))
        //    {
        //        throw new ArgumentException("Invalid query");
        //    }
        //    //var value = QueryCompilerField.GetValue(query.Provider);
        //    //var queryCompiler = (IQueryCompiler)value;
        //    //var nodeTypeProvider = (INodeTypeProvider)NodeTypeProviderField.GetValue(queryCompiler);
        //    //var parser = (IQueryParser)CreateQueryParserMethod.Invoke(queryCompiler, new object[] { nodeTypeProvider });
        //    //var queryModel = parser.GetParsedQuery(query.Expression);
        //    //var database = DataBaseField.GetValue(queryCompiler);
        //    //var queryCompilationContextFactory = (IQueryCompilationContextFactory)QueryCompilationContextFactoryField.GetValue(database);
        //    //var queryCompilationContext = queryCompilationContextFactory.Create(false);
        //    //var modelVisitor = (RelationalQueryModelVisitor)queryCompilationContext.CreateQueryModelVisitor();
        //    //modelVisitor.CreateQueryExecutor<TEntity>(queryModel);
        //    //var sql = modelVisitor.Queries.First().ToString();

        //    //return sql;
        //    var queryCompiler = (QueryCompiler)QueryCompilerField.GetValue(query.Provider);
        //    var queryModelGenerator = (QueryModelGenerator)QueryModelGeneratorField.GetValue(queryCompiler);
        //    var queryModel = queryModelGenerator.ParseQuery(query.Expression);
        //    var database = DataBaseField.GetValue(queryCompiler);
        //    var databaseDependencies = (DatabaseDependencies)DatabaseDependenciesField.GetValue(database);
        //    var queryCompilationContext = databaseDependencies.QueryCompilationContextFactory.Create(false);
        //    var modelVisitor = (RelationalQueryModelVisitor)queryCompilationContext.CreateQueryModelVisitor();
        //    modelVisitor.CreateQueryExecutor<TEntity>(queryModel);
        //    var sql = modelVisitor.Queries.First().ToString();

        //    return sql;
        //}
        public static async Task<FetchingResult> BindFetchingInfo<TEntity,TModel>(this IQueryable<TEntity> query,FetchingModel fetchingModel,Func<IEnumerable<TEntity>, IEnumerable<TModel>> mapper)
        {
            var count = query.Count();
            if (!query.hasOrderBy())
                query=query.OrderBy<TEntity,int>("Id");
            query=query.Skip(fetchingModel.PageNum * fetchingModel.PageSize).Take(fetchingModel.PageSize);
            return new FetchingResult {Items=mapper(query).ToList(),TotalRows=count };
        }
        public static IQueryable<TEntity> OrderBy<TEntity, TKey>(this IQueryable<TEntity> query,string propertyName)
        {
            var parameter = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(parameter, propertyName);
            var exp= Expression.Lambda<Func<TEntity, TKey>>(property, parameter);
            return query.OrderBy(exp);
        }
        public static bool hasOrderBy<TEntity>(this IQueryable<TEntity> query)
        {
            var expvisitor = new ExprVisitor();
            expvisitor.Visit(query.Expression);
            return expvisitor.HasOrderBy();
        }
    }
}

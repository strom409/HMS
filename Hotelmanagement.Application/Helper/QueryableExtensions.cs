using System.Linq.Expressions;

namespace Hotelmanagement.Application.Helper
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> OrderByDynamic<T>(this IQueryable<T> query, string orderBy, bool ascending)
        {
            if (string.IsNullOrWhiteSpace(orderBy)) return query;

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.PropertyOrField(parameter, orderBy);
            var lambda = Expression.Lambda(property, parameter);

            string methodName = ascending ? "OrderBy" : "OrderByDescending";
            var methodCall = Expression.Call(typeof(Queryable), methodName,
                new Type[] { query.ElementType, property.Type },
                query.Expression, Expression.Quote(lambda));

            return query.Provider.CreateQuery<T>(methodCall);
        }
    }

}

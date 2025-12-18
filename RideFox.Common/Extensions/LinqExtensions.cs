using RideFox.Common.Enums;
using System.Linq.Expressions;

namespace RideFox.Common.Extensions;

public static class LinqExtensions
{
    public static IQueryable<T> OrderBy<T, TOrder>(this IQueryable<T> source, Expression<Func<T, TOrder>> expression, OrderDirection direction)
    {
        return direction switch
        {
            OrderDirection.Acscending => source.OrderBy(expression),
            OrderDirection.Descending => source.OrderByDescending(expression),
            _ => source
        };
    }
}

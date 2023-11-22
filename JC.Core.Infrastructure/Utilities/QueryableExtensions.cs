using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Infrastructure.Utilities
{
    public static class QueryableExtensions
    {
        /// <summary>
        /// 对传入的IQueryable接口拼接排序
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">传入的IQueryable接口</param>
        /// <param name="propertyName">要根据排序的字段名</param>
        /// <param name="isDescending">是否降序排序</param>
        /// <returns></returns>
        public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query, string propertyName, bool isDescending)
        {
            // 这里使用反射来动态获取属性信息
            var propertyInfo = typeof(T).GetProperty(propertyName);

            // 属性不存在则抛出异常
            if (propertyInfo == null)
            {
                throw new ArgumentException("Invalid property name", nameof(propertyName));
            }

            // 创建一个表示类型 T 的参数的表达式。这是为表达式树构建过程中的 Lambda 表达式而设置的参数
            var parameter = Expression.Parameter(typeof(T), "x");

            // 使用属性信息和参数创建属性访问的表达式
            var property = Expression.Property(parameter, propertyInfo);

            //使用上述参数和属性创建 Lambda 表达式，表示对属性的访问。
            var lambda = Expression.Lambda(property, parameter);

            //根据排序方向确定要调用的 LINQ 方法的名称
            var methodName = isDescending ? "OrderByDescending" : "OrderBy";

            //使用表达式树创建调用 LINQ 方法的表达式。这里使用了 OrderBy 或 OrderByDescending
            var methodCallExpression = Expression.Call(
                typeof(Queryable),
                methodName,
                new[] { typeof(T), propertyInfo.PropertyType },
                query.Expression,
                Expression.Quote(lambda)
            );

            //通过查询的提供程序,创建新的排序后的查询，并返回结果
            return query.Provider.CreateQuery<T>(methodCallExpression);
        }
    }
}

using System.Linq.Expressions;
using System.Reflection;

namespace MapperFramework;

public interface IPropertyMapping
{
    string GetPropertyName();
    List<string> GetDependencyNames();
    Task<object?> ExecuteAsync(object context, IServiceProvider services);
}

public class PropertyMapping<TEntity, TInput, TCustomContext, TProperty> : IPropertyMapping
{
    public Expression<Func<TEntity, TProperty>> PropertyExpression { get; }
    public Func<MappingContext<TEntity, TInput, TCustomContext>, IServiceProvider, Task<object?>> MapFunc { get; }
    public List<Expression<Func<TEntity, object>>> Dependencies { get; }

    private readonly PropertyInfo _propertyInfo;
    private readonly List<string> _dependencyNames;

    public PropertyMapping(
        Expression<Func<TEntity, TProperty>> propertyExpression,
        Func<MappingContext<TEntity, TInput, TCustomContext>, IServiceProvider, Task<object?>> mapFunc,
        IEnumerable<Expression<Func<TEntity, object>>>? dependencies = null)
    {
        PropertyExpression = propertyExpression;
        MapFunc = mapFunc;
        Dependencies = dependencies?.ToList() ?? new List<Expression<Func<TEntity, object>>>();

        _propertyInfo = GetPropertyInfo(propertyExpression);
        _dependencyNames = Dependencies.Select(GetPropertyName).ToList();
    }

    public string GetPropertyName() => _propertyInfo.Name;

    public List<string> GetDependencyNames() => _dependencyNames;

    public async Task<object?> ExecuteAsync(object context, IServiceProvider services)
    {
        return await MapFunc((MappingContext<TEntity, TInput, TCustomContext>)context, services);
    }

    public void SetPropertyValue(TEntity target, object? value)
    {
        _propertyInfo.SetValue(target, value);
    }

    private static PropertyInfo GetPropertyInfo(Expression<Func<TEntity, TProperty>> expression)
    {
        if (expression.Body is MemberExpression memberExpression)
        {
            return (PropertyInfo)memberExpression.Member;
        }

        if (expression.Body is UnaryExpression unaryExpression &&
            unaryExpression.Operand is MemberExpression operand)
        {
            return (PropertyInfo)operand.Member;
        }

        throw new InvalidOperationException($"Expression {expression} is not a valid property expression");
    }

    private static string GetPropertyName(Expression<Func<TEntity, object>> expression)
    {
        if (expression.Body is MemberExpression memberExpression)
        {
            return memberExpression.Member.Name;
        }

        if (expression.Body is UnaryExpression unaryExpression &&
            unaryExpression.Operand is MemberExpression operand)
        {
            return operand.Member.Name;
        }

        throw new InvalidOperationException($"Expression {expression} is not a valid property expression");
    }
}
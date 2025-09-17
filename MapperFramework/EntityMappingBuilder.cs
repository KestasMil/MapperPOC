using System.Linq.Expressions;

namespace MapperFramework;

public class EntityMappingBuilder<TEntity, TInput, TCustomContext>
    where TEntity : new()
    where TCustomContext : new()
{
    private readonly List<IPropertyMapping> _mappings = new();

    public EntityMappingBuilder<TEntity, TInput, TCustomContext> MapProperty<TProperty>(
        Expression<Func<TEntity, TProperty>> propertyExpr,
        Func<MappingContext<TEntity, TInput, TCustomContext>, TProperty> mapFunc,
        params Expression<Func<TEntity, object>>[] dependencies)
    {
        Func<MappingContext<TEntity, TInput, TCustomContext>, IServiceProvider, Task<object?>> asyncFunc =
            (ctx, sp) => Task.FromResult<object?>(mapFunc(ctx));

        var mapping = new PropertyMapping<TEntity, TInput, TCustomContext, TProperty>(
            propertyExpr, asyncFunc, dependencies);

        _mappings.Add(mapping);
        return this;
    }

    public EntityMappingBuilder<TEntity, TInput, TCustomContext> MapPropertyAsync<TProperty>(
        Expression<Func<TEntity, TProperty>> propertyExpr,
        Func<MappingContext<TEntity, TInput, TCustomContext>, Task<TProperty>> mapFunc,
        params Expression<Func<TEntity, object>>[] dependencies)
    {
        Func<MappingContext<TEntity, TInput, TCustomContext>, IServiceProvider, Task<object?>> asyncFunc =
            async (ctx, sp) => await mapFunc(ctx);

        var mapping = new PropertyMapping<TEntity, TInput, TCustomContext, TProperty>(
            propertyExpr, asyncFunc, dependencies);

        _mappings.Add(mapping);
        return this;
    }

    public EntityMappingBuilder<TEntity, TInput, TCustomContext> MapProperty<TProperty, TService>(
        Expression<Func<TEntity, TProperty>> propertyExpr,
        Func<MappingContext<TEntity, TInput, TCustomContext>, TService, TProperty> mapFunc,
        params Expression<Func<TEntity, object>>[] dependencies)
        where TService : notnull
    {
        Func<MappingContext<TEntity, TInput, TCustomContext>, IServiceProvider, Task<object?>> asyncFunc =
            (ctx, sp) =>
            {
                var service = (TService)sp.GetService(typeof(TService))!;
                return Task.FromResult<object?>(mapFunc(ctx, service));
            };

        var mapping = new PropertyMapping<TEntity, TInput, TCustomContext, TProperty>(
            propertyExpr, asyncFunc, dependencies);

        _mappings.Add(mapping);
        return this;
    }

    public EntityMappingBuilder<TEntity, TInput, TCustomContext> MapPropertyAsync<TProperty, TService>(
        Expression<Func<TEntity, TProperty>> propertyExpr,
        Func<MappingContext<TEntity, TInput, TCustomContext>, TService, Task<TProperty>> mapFunc,
        params Expression<Func<TEntity, object>>[] dependencies)
        where TService : notnull
    {
        Func<MappingContext<TEntity, TInput, TCustomContext>, IServiceProvider, Task<object?>> asyncFunc =
            async (ctx, sp) =>
            {
                var service = (TService)sp.GetService(typeof(TService))!;
                return await mapFunc(ctx, service);
            };

        var mapping = new PropertyMapping<TEntity, TInput, TCustomContext, TProperty>(
            propertyExpr, asyncFunc, dependencies);

        _mappings.Add(mapping);
        return this;
    }

    public EntityMappingBuilder<TEntity, TInput, TCustomContext> MapProperty<TProperty, TService1, TService2>(
        Expression<Func<TEntity, TProperty>> propertyExpr,
        Func<MappingContext<TEntity, TInput, TCustomContext>, TService1, TService2, TProperty> mapFunc,
        params Expression<Func<TEntity, object>>[] dependencies)
        where TService1 : notnull
        where TService2 : notnull
    {
        Func<MappingContext<TEntity, TInput, TCustomContext>, IServiceProvider, Task<object?>> asyncFunc =
            (ctx, sp) =>
            {
                var service1 = (TService1)sp.GetService(typeof(TService1))!;
                var service2 = (TService2)sp.GetService(typeof(TService2))!;
                return Task.FromResult<object?>(mapFunc(ctx, service1, service2));
            };

        var mapping = new PropertyMapping<TEntity, TInput, TCustomContext, TProperty>(
            propertyExpr, asyncFunc, dependencies);

        _mappings.Add(mapping);
        return this;
    }

    public EntityMapping<TEntity, TInput, TCustomContext> Build() =>
        new EntityMapping<TEntity, TInput, TCustomContext>(_mappings);
}
using System.Collections.Concurrent;

namespace MapperFramework;

public class EntityMapping<TEntity, TInput, TCustomContext>
    where TEntity : new()
    where TCustomContext : new()
{
    private readonly List<IPropertyMapping> _mappings;

    public EntityMapping(List<IPropertyMapping> mappings)
    {
        _mappings = mappings;
    }

    public async Task<TEntity> MapAsync(TInput input, IServiceProvider services)
    {
        var target = new TEntity();
        var customContext = new TCustomContext();

        var tasks = _mappings.ToDictionary(
            m => m.GetPropertyName(),
            m => new TaskCompletionSource<object?>()
        );

        var mappingTasks = _mappings.Select(mapping => ProcessMappingAsync(
            mapping, target, input, customContext, services, tasks));

        await Task.WhenAll(mappingTasks);

        return target;
    }

    private async Task ProcessMappingAsync(
        IPropertyMapping mapping,
        TEntity target,
        TInput input,
        TCustomContext customContext,
        IServiceProvider services,
        Dictionary<string, TaskCompletionSource<object?>> tasks)
    {
        var propertyName = mapping.GetPropertyName();

        try
        {
            foreach (var dependency in mapping.GetDependencyNames())
            {
                if (tasks.TryGetValue(dependency, out var dependencyTask))
                {
                    await dependencyTask.Task;
                }
            }

            var context = new MappingContext<TEntity, TInput, TCustomContext>(
                target, input, customContext, services);

            var value = await mapping.ExecuteAsync(context, services);

            if (mapping is PropertyMapping<TEntity, TInput, TCustomContext, object> typedMapping)
            {
                typedMapping.SetPropertyValue(target, value);
            }
            else
            {
                var setMethod = mapping.GetType()
                    .GetMethod(nameof(PropertyMapping<TEntity, TInput, TCustomContext, object>.SetPropertyValue));
                setMethod?.Invoke(mapping, new object[] { target, value! });
            }

            tasks[propertyName].SetResult(value);
        }
        catch (Exception ex)
        {
            tasks[propertyName].SetException(ex);
            throw;
        }
    }
}
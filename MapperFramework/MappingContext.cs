namespace MapperFramework;

public class MappingContext<TEntity, TInput, TCustomContext>
{
    public TEntity Target { get; }
    public TInput Input { get; }
    public TCustomContext CustomContext { get; }
    public IServiceProvider Services { get; }

    public MappingContext(
        TEntity target,
        TInput input,
        TCustomContext customContext,
        IServiceProvider services)
    {
        Target = target;
        Input = input;
        CustomContext = customContext;
        Services = services;
    }

    public TService GetService<TService>() where TService : notnull =>
        (TService)Services.GetService(typeof(TService))!;
}
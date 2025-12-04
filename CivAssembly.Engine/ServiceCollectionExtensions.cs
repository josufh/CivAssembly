using Microsoft.Extensions.DependencyInjection;

namespace CivAssembly.Engine;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCanvasEngine(this IServiceCollection services)
        => services.AddScoped<CanvasEngine>();
}
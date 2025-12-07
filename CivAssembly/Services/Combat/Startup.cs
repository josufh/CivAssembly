namespace CivAssembly.Services.Combat;

public static class Startup
{
    public static IServiceCollection AddCombatSimulator(this IServiceCollection services)
    {
        return services.AddSingleton<ICombatSimulator, CombatSimulator>();
    }
}
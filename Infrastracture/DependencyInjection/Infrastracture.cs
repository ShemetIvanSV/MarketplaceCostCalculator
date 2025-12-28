using Microsoft.Extensions.DependencyInjection;

namespace Infrastracture.DependencyInjection;

public static class Infrastracture
{
    public static IServiceCollection AddInfrastracture(this IServiceCollection serviceCollection)
    {
        //serviceCollection.AddScoped(typeof(IRepository<>), typeof(RepositoryBase<>));
        return serviceCollection;
    }
}
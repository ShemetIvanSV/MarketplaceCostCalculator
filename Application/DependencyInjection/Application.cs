using Microsoft.Extensions.DependencyInjection;

namespace Application.DependencyInjection;

public static class Application
{
    public static IServiceCollection AddApplication(this IServiceCollection serviceCollection)
    {
        //serviceCollection.AddScoped(typeof(IRepository<>), typeof(RepositoryBase<>));
        return serviceCollection;
    }
}
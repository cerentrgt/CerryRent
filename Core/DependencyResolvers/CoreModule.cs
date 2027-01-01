using Core.CrossCuttingConcerns.Caching;
using Core.CrossCuttingConcerns.Caching.Microsoft;
using Core.Utilities.FileOperations;
using Core.Utilities.IoC;
using Core.Utilities.Security;
using Microsoft.Extensions.DependencyInjection;

namespace Core.DependencyResolvers
{
    public class CoreModule : ICoreModule
    {
        public void Load(IServiceCollection serviceCollection)
        {
            serviceCollection.AddMemoryCache();
            serviceCollection.AddHttpContextAccessor();
            serviceCollection.AddSingleton<ICacheManager, MemoryCacheManager>();
            serviceCollection.AddSingleton<ICurrentUser, HttpContextCurrentUser>();
            serviceCollection.AddSingleton<IImageStorage, LocalImageStorage>();
        }
    }
}

using System;

namespace Core.Utilities.IoC
{
    // Aspect'ler attribute olduğu için constructor injection alamaz; servisleri buradan çözer.
    public static class ServiceTool
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        public static void SetProvider(IServiceProvider serviceProvider)
        {
            ServiceProvider = serviceProvider;
        }
    }
}

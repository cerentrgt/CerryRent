using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Caching;
using Core.Utilities.Interceptors;
using Core.Utilities.IoC;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Aspects.Autofac.Caching
{
    public class CacheRemoveAspect : MethodInterception
    {
        private readonly string _pattern;

        public CacheRemoveAspect(string pattern)
        {
            _pattern = pattern;
        }

        protected override void OnSuccess(IInvocation invocation)
        {
            ServiceTool.ServiceProvider.GetRequiredService<ICacheManager>().RemoveByPattern(_pattern);
        }
    }
}

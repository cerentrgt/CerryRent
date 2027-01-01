using System.Linq;
using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Caching;
using Core.Utilities.Interceptors;
using Core.Utilities.IoC;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Aspects.Autofac.Caching
{
    public class CacheAspect : MethodInterception
    {
        private readonly int _duration;

        public CacheAspect(int duration = 60)
        {
            _duration = duration;
        }

        public override void Intercept(IInvocation invocation)
        {
            var cacheManager = ServiceTool.ServiceProvider.GetRequiredService<ICacheManager>();
            var methodName = $"{invocation.Method.ReflectedType.FullName}.{invocation.Method.Name}";
            var key = $"{methodName}({string.Join(",", invocation.Arguments.Select(x => x?.ToString() ?? "<Null>"))})";

            var cached = cacheManager.Get(key);
            if (cached != null)
            {
                invocation.ReturnValue = cached;
                return;
            }

            invocation.Proceed();
            cacheManager.Add(key, invocation.ReturnValue, _duration);
        }
    }
}

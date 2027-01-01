using Castle.DynamicProxy;
using Core.Utilities.Interceptors;
using Core.Utilities.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Aspects.Autofac.Cancellation
{
    // İstemci bağlantıyı kestiyse metodu hiç başlatmaz.
    public class CancellationTokenAspect : MethodInterception
    {
        protected override void OnBefore(IInvocation invocation)
        {
            var httpContext = ServiceTool.ServiceProvider.GetRequiredService<IHttpContextAccessor>().HttpContext;
            httpContext?.RequestAborted.ThrowIfCancellationRequested();
        }
    }
}

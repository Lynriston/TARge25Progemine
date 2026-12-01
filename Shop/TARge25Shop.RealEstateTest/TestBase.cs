using Microsoft.Extensions.DependencyInjection;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Data;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using TARge25Shop.RealEstateTest.Macros;
using Microsoft.Extensions.Hosting;
using TARge25Shop.RealEstateTest.Mock;

namespace TARge25Shop.RealEstateTest
{
    public abstract class TestBase
    {
        protected IServiceProvider serviceProvider { get; set; }

        protected TestBase()
        {
            var services = new ServiceCollection();
            SetupServices(services);
            serviceProvider = services.BuildServiceProvider();
        }

        public virtual void SetupServices(IServiceCollection services)
        {
            services.AddScoped<IRealestateServices, RealestateServices>();
            services.AddScoped<IFileServices, FileServices>();
            services.AddScoped<IHostEnvironment, MockIHostEnviornment>();

            services.AddDbContext<TARge25ShopContext>(x =>
            {
                x.UseInMemoryDatabase("TEST");
                x.ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });

            RegisteredMacros(services);
        }

        private void RegisteredMacros(IServiceCollection services)
        {
            var macroBaseType = typeof(IMacros);

            var macros = macroBaseType.Assembly.GetTypes()
                .Where(t => macroBaseType.IsAssignableFrom(t)
                && !t.IsInterface && !t.IsAbstract);
            
            foreach (var macro in macros)
            {
                services.AddSingleton(macro);
            }
        }

        protected T Svc<T>()
        {
            return serviceProvider.GetService<T>();
        }

        public void Dispose()
        {

        }
    }
}

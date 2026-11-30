using Microsoft.Extensions.DependencyInjection;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Data;

namespace TARge25Shop.RealEstateTest
{
    public abstract class TestBase
    {
        protected IServiceProvider ServiceProvider { get; set; }

        protected TestBase()
        {
            var services = new ServiceCollection();
            SetupServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        public virtual void SetupServices(IServiceCollection services)
        {
            services.AddScoped<IRealestateServices, RealestateServices>();

            //services.AddDbContext<TARge25ShopContext>(x =>
            //{
            //    x.UseInMemoryDatabase("TEST");
            //    x.ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            //})
        }
    }
}

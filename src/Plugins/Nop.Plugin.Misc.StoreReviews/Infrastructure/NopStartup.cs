using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.StoreReviews.Services;

namespace Nop.Plugin.Misc.StoreReviews.Infrastructure;

public class NopStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration) => services.AddScoped<ReviewService>();

    public void Configure(IApplicationBuilder application) { }

    public int Order => 3000;
}

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Widgets.SnackFinder.Services;

namespace Nop.Plugin.Widgets.SnackFinder.Infrastructure;

public class NopStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration) => services.AddScoped<SnackFinderService>();

    public void Configure(IApplicationBuilder application) { }

    public int Order => 3000;
}

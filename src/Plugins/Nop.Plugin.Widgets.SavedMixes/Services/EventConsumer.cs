using Nop.Core.Domain.Gdpr;
using Nop.Services.Events;
using Nop.Web.Framework.Events;
using Nop.Web.Framework.Models;
using Nop.Web.Models.Customer;

namespace Nop.Plugin.Widgets.SavedMixes.Services;

/// <summary>Puts "My mixes" in the account menu, and removes the mixes of a customer whose account is deleted</summary>
public class EventConsumer : IConsumer<ModelPreparedEvent<BaseNopModel>>, IConsumer<CustomerPermanentlyDeleted>
{
    protected readonly MixService _mixService;

    public EventConsumer(MixService mixService) => _mixService = mixService;

    public async Task HandleEventAsync(ModelPreparedEvent<BaseNopModel> eventMessage)
    {
        if (eventMessage.Model is not CustomerNavigationModel menu)
            return;

        var orders = menu.CustomerNavigationItems.ToList().FindIndex(item => item.Tab == (int)CustomerNavigationEnum.Orders);
        menu.CustomerNavigationItems.Insert(orders < 0 ? menu.CustomerNavigationItems.Count : orders + 1, new()
        {
            RouteName = SavedMixesDefaults.Route + "List",
            Title = await _mixService.TextAsync("Title"),
            Tab = SavedMixesDefaults.NavigationTab,
            ItemClass = "customer-mixes"
        });
    }

    public Task HandleEventAsync(CustomerPermanentlyDeleted eventMessage) => _mixService.DeleteAllAsync(eventMessage.CustomerId);
}

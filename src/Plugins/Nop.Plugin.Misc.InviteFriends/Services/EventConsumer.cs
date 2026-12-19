using Microsoft.AspNetCore.Http;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Gdpr;
using Nop.Core.Domain.Orders;
using Nop.Core.Events;
using Nop.Services.Events;
using Nop.Web.Framework.Events;
using Nop.Web.Framework.Models;
using Nop.Web.Models.Customer;

namespace Nop.Plugin.Misc.InviteFriends.Services;

public class EventConsumer : IConsumer<ModelPreparedEvent<BaseNopModel>>, IConsumer<CustomerRegisteredEvent>,
    IConsumer<EntityUpdatedEvent<Order>>, IConsumer<EntityDeletedEvent<Order>>, IConsumer<CustomerPermanentlyDeleted>
{
    protected readonly IHttpContextAccessor _httpContextAccessor;
    protected readonly InviteService _inviteService;

    public EventConsumer(IHttpContextAccessor httpContextAccessor, InviteService inviteService)
    {
        _httpContextAccessor = httpContextAccessor;
        _inviteService = inviteService;
    }

    /// <summary>Puts the page in the account menu, after the reward points</summary>
    public async Task HandleEventAsync(ModelPreparedEvent<BaseNopModel> eventMessage)
    {
        if (eventMessage.Model is not CustomerNavigationModel menu || !_inviteService.IsOn)
            return;

        var points = menu.CustomerNavigationItems.ToList().FindIndex(item => item.Tab == (int)CustomerNavigationEnum.RewardPoints);
        menu.CustomerNavigationItems.Insert(points < 0 ? menu.CustomerNavigationItems.Count : points + 1, new()
        {
            RouteName = InviteFriendsDefaults.PageRoute,
            Title = await _inviteService.TextAsync("Title"),
            Tab = InviteFriendsDefaults.NavigationTab,
            ItemClass = "customer-invites"
        });
    }

    public async Task HandleEventAsync(CustomerRegisteredEvent eventMessage)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null || !context.Request.Cookies.TryGetValue(InviteFriendsDefaults.InviteCookie, out var code))
            return;

        context.Response.Cookies.Delete(InviteFriendsDefaults.InviteCookie);
        await _inviteService.RegisterAsync(eventMessage.Customer, code, context.Request.Cookies[InviteFriendsDefaults.OwnCookie]);
    }

    public Task HandleEventAsync(EntityUpdatedEvent<Order> eventMessage) => _inviteService.CheckOrderAsync(eventMessage.Entity);

    public Task HandleEventAsync(EntityDeletedEvent<Order> eventMessage) => _inviteService.CheckOrderAsync(eventMessage.Entity);

    public Task HandleEventAsync(CustomerPermanentlyDeleted eventMessage) => _inviteService.ForgetAsync(eventMessage.CustomerId);
}

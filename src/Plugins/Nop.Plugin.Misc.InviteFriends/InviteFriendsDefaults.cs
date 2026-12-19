namespace Nop.Plugin.Misc.InviteFriends;

public static class InviteFriendsDefaults
{
    public const string SystemName = "Misc.InviteFriends";
    public const string ViewPath = "~/Plugins/Misc.InviteFriends/Views/";
    public const string Resources = "Plugins.Misc.InviteFriends";
    public const string PageRoute = "Plugin.Misc.InviteFriends.Page";
    public const string LinkRoute = "Plugin.Misc.InviteFriends.Link";
    public const string ConfigureRoute = "Plugin.Misc.InviteFriends.Configure";
    public const int NavigationTab = 65;

    /// <summary>The invitation that brought this browser here, kept until the friend registers</summary>
    public const string InviteCookie = ".Yumtrip.Invite";
    public const int InviteCookieDays = 30;

    /// <summary>The customer whose own link was shown in this browser: an account made here through that link is the same person</summary>
    public const string OwnCookie = ".Yumtrip.OwnInvite";

    public const int CodeLength = 8;
    public const string CodeLetters = "abcdefghjkmnpqrstuvwxyz23456789";
    public const int ListSize = 20;
    public const int AdminListSize = 50;
    public const int DefaultPoints = 100;
    public const int MaxPoints = 100000;

    public static readonly Dictionary<string, (string En, string Ar)> Texts = new()
    {
        ["Title"] = ("Invite friends, earn points", "ادعُ أصحابك واكسب نقاط"),
        ["Headline"] = ("Get {0} points for every friend who orders", "اكسب {0} نقطة عن كل صاحب بيطلب"),
        ["Worth"] = ("That is worth {0} off your next orders.", "يعني خصم {0} على طلباتك الجاية."),
        ["YourLink"] = ("Your personal link", "رابطك الشخصي"),
        ["Copy"] = ("Copy link", "انسخ الرابط"),
        ["Copied"] = ("Copied", "انتسخ"),
        ["WhatsApp"] = ("Share on WhatsApp", "شارك على واتساب"),
        ["WhatsAppHint"] = ("WhatsApp opens with the message ready. You choose who gets it.", "بيفتح واتساب والرسالة جاهزة، وإنت بتختار لمين تبعتها."),
        ["Message"] = ("I found snacks from all over the world at Yumtrip! Open an account with my link and pick your favourites: {0}", "لقيت سناكات من كل العالم عند Yumtrip! افتح حساب من رابطي واختار اللي بتحبه: {0}"),
        ["How"] = ("How it works", "كيف بتشتغل"),
        ["Step1"] = ("Your friend opens your link and creates a new account.", "صاحبك بيفتح رابطك وبيعمل حساب جديد."),
        ["Step2"] = ("Their first order is paid and completed, which is after delivery.", "أول طلب إله بيندفع وبيكتمل، يعني بعد ما يوصله."),
        ["Step3"] = ("{0} points are added to your reward points balance.", "بتنضاف {0} نقطة لرصيد نقاطك."),
        ["Rules"] = ("You earn once for each friend. Your own accounts and people who already have an account do not count. If that order is cancelled or fully refunded, the points are taken back.", "بتكسب مرة وحدة عن كل صاحب. حساباتك إنت والناس اللي عندهم حساب من قبل ما بينحسبوا. وإذا انلغى هداك الطلب أو رجع كامل المبلغ، بترجع النقاط."),
        ["Validity"] = ("The points are valid for {0} days, like the points from your own orders.", "النقاط صالحة {0} يوم، زي نقاط مشترياتك."),
        ["Joined"] = ("Friends who joined", "أصحاب سجّلوا"),
        ["Rewarded"] = ("Rewards earned", "مكافآت كسبتها"),
        ["Earned"] = ("Points from invites", "نقاط من الدعوات"),
        ["YourInvites"] = ("Your invites", "دعواتك"),
        ["Privacy"] = ("To protect your friends' privacy, we do not show their names or emails.", "حفاظًا على خصوصية أصحابك، ما بنعرض أسماءهم ولا إيميلاتهم."),
        ["None"] = ("Nobody has joined through your link yet. Share it and they will show up here.", "لسه ما حدا سجّل من رابطك. شاركه وبيظهروا هون."),
        ["Friend"] = ("Friend {0}", "صاحب {0}"),
        ["JoinedOn"] = ("Joined {0}", "سجّل {0}"),
        ["Waiting"] = ("Waiting for their first order", "بانتظار أول طلب"),
        ["Got"] = ("+{0} points", "{0} نقطة إلك"),
        ["TakenBack"] = ("Order cancelled or refunded", "الطلب انلغى أو انسترد"),
        ["Latest"] = ("Showing the latest {0}.", "بنعرض آخر {0}."),
        ["Balance"] = ("See my points balance", "شوف رصيد نقاطي"),
        ["Welcome"] = ("A friend invited you to Yumtrip. Create your account and pick your snacks!", "صاحبك دعاك على Yumtrip. اعمل حسابك واختار سناكاتك!"),
        ["OwnLink"] = ("This is your own link. Share it with your friends.", "هاد رابطك إنت. شاركه مع أصحابك."),
        ["ExistingAccount"] = ("Invites are for new accounts only, and you already have one. You can invite your own friends!", "الدعوات للحسابات الجديدة بس، وإنت عندك حساب. بس بتقدر تدعي أصحابك إنت كمان!"),
        ["History.Earned"] = ("Invite reward: a friend's first order (#{0})", "مكافأة دعوة: أول طلب لصاحبك (رقم {0})"),
        ["History.Reversed"] = ("Invite reward taken back: order #{0} was cancelled or refunded", "رجوع مكافأة دعوة: الطلب رقم {0} انلغى أو انسترد"),
        ["Admin.Settings"] = ("Settings", "الإعدادات"),
        ["Admin.Enabled"] = ("Invitations are on", "تشغيل الدعوات"),
        ["Admin.Enabled.Hint"] = ("When off, the page and links stop working and no new rewards are given. Rewards already given are still taken back if their order is cancelled or refunded.", "لما توقفها، بتختفي الصفحة والروابط وما بتنعطى مكافآت جديدة. المكافآت القديمة بترجع عادي إذا انلغى طلبها أو انسترد."),
        ["Admin.Points"] = ("Points for each friend", "عدد النقاط عن كل صاحب"),
        ["Admin.Points.Hint"] = ("Applies to rewards given from now on. Points already given do not change.", "بينطبق على المكافآت الجاية. النقاط اللي انعطت ما بتتغيّر."),
        ["Admin.Points.Bad"] = ("Enter a whole number of points from 1 to {0}.", "اكتب عدد نقاط صحيح من 1 إلى {0}."),
        ["Admin.PointsOff"] = ("Reward points are turned off in the store settings, so invitations stay hidden until you turn them on.", "نقاط المكافآت موقوفة بإعدادات المتجر، فالدعوات مخفية لحد ما تشغّليها."),
        ["Admin.Worth"] = ("{0} points = {1}", "{0} نقطة = {1}"),
        ["Admin.Recent"] = ("Latest invitations", "آخر الدعوات"),
        ["Admin.Inviter"] = ("Invited by", "صاحب الدعوة"),
        ["Admin.Friend"] = ("New customer", "الزبون الجديد"),
        ["Admin.Date"] = ("Registered", "تاريخ التسجيل"),
        ["Admin.Status"] = ("Status", "الحالة"),
        ["Admin.Order"] = ("Order", "الطلب"),
        ["Admin.Status.Waiting"] = ("Waiting for a paid and completed order", "بانتظار طلب مدفوع ومكتمل"),
        ["Admin.Status.Rewarded"] = ("Rewarded, {0} points", "انعطت المكافأة، {0} نقطة"),
        ["Admin.Status.Reversed"] = ("Taken back, {0} points", "رجعت المكافأة، {0} نقطة"),
        ["Admin.None"] = ("No invitations yet.", "لسه ما في دعوات.")
    };
}

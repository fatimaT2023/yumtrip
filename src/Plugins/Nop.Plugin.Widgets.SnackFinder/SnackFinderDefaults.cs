namespace Nop.Plugin.Widgets.SnackFinder;

public static class SnackFinderDefaults
{
    public const string SystemName = "Widgets.SnackFinder";
    public const string ViewPath = "~/Plugins/Widgets.SnackFinder/Views/";
    public const string PageRoute = "Plugin.Widgets.SnackFinder.Page";
    public const string ConfigureRoute = "Plugin.Widgets.SnackFinder.Configure";
    public const string Resources = "Plugins.Widgets.SnackFinder";
    public const int PageSize = 4;

    public static readonly string[] Tastes = ["spicy", "sweet", "salty", "fruity"];

    /// <summary>Starting tastes for the Yumtrip products, by SKU. Every other YT- product starts as sweet.</summary>
    public static readonly Dictionary<string, string> TasteBySku = new(StringComparer.OrdinalIgnoreCase)
    {
        ["YT-AMERICA-01"] = "spicy", ["YT-AMERICA-08"] = "spicy", ["YT-ARAB-10"] = "spicy",
        ["YT-ASIA-04"] = "spicy", ["YT-ASIA-05"] = "spicy", ["YT-ASIA-15"] = "spicy",
        ["YT-AMERICA-03"] = "salty", ["YT-AMERICA-04"] = "salty", ["YT-AMERICA-09"] = "salty", ["YT-AMERICA-10"] = "salty",
        ["YT-ARAB-04"] = "salty", ["YT-ARAB-08"] = "salty", ["YT-ARAB-14"] = "salty",
        ["YT-ASIA-03"] = "salty", ["YT-ASIA-09"] = "salty", ["YT-ASIA-13"] = "salty",
        ["YT-EUROPE-05"] = "salty", ["YT-EUROPE-11"] = "salty",
        ["YT-AMERICA-05"] = "fruity", ["YT-AMERICA-15"] = "fruity", ["YT-ARAB-13"] = "fruity",
        ["YT-ASIA-08"] = "fruity", ["YT-ASIA-14"] = "fruity", ["YT-EUROPE-03"] = "fruity", ["YT-EUROPE-14"] = "fruity"
    };

    public static readonly Dictionary<string, (string En, string Ar)> Texts = new()
    {
        ["Title"] = ("Not sure what to pick?", "محتار شو تختار؟"),
        ["Lead"] = ("Answer three quick questions and we will suggest snacks for you.", "جاوب على 3 أسئلة سريعة، وبنقترح عليك سناكات على ذوقك."),
        ["Taste"] = ("What are you craving?", "شو جاي على بالك؟"),
        ["Taste.spicy"] = ("Spicy", "حار"),
        ["Taste.sweet"] = ("Sweet", "حلو"),
        ["Taste.salty"] = ("Salty and crunchy", "مالح ومقرمش"),
        ["Taste.fruity"] = ("Sour and fruity", "حامض وفواكه"),
        ["Region"] = ("Where should it come from?", "من وين بدك ياه؟"),
        ["Region.Any"] = ("Anywhere", "من أي مكان"),
        ["Budget"] = ("How much for each snack?", "قديش ميزانيتك للسناك الواحد؟"),
        ["Budget.UpTo"] = ("Up to {0}", "لحد {0}"),
        ["Budget.Any"] = ("Any price", "أي سعر"),
        ["Submit"] = ("Find my snacks", "اقترحلي سناكات"),
        ["More"] = ("Show me others", "اقترحلي غيرهم"),
        ["Found"] = ("Picked for you", "اخترنالك"),
        ["Closest"] = ("Nothing matches all three answers, so here are the closest snacks.", "ما في سناك بيطابق الثلاث إجابات، فهاي أقرب اقتراحات."),
        ["Empty"] = ("We could not find a match. Try another taste.", "ما لقينا إشي مناسب. جرّب طعم ثاني."),
        ["Failed"] = ("Something went wrong. Please try again.", "صار خطأ. جرّب كمان مرة."),
        ["Admin.Tastes"] = ("Taste of each product", "طعم كل منتج"),
        ["Admin.Tastes.Note"] = ("Choose a taste for each product. Products left as Not used are never suggested.", "اختار طعم لكل منتج. المنتج اللي بيضل \"غير مستخدم\" ما بيطلع بالاقتراحات."),
        ["Admin.Budgets"] = ("Budget answers", "خيارات الميزانية"),
        ["Admin.Budgets.Note"] = ("In the primary store currency. Customers see each limit in their own currency, rounded to the nearest half.", "بعملة المتجر الأساسية. الزبون بيشوفها بعملته، مقرّبة لأقرب نص."),
        ["Admin.Low"] = ("First limit", "الحد الأول"),
        ["Admin.Middle"] = ("Second limit", "الحد الثاني"),
        ["Admin.NotUsed"] = ("Not used", "غير مستخدم"),
        ["Admin.BadBudgets"] = ("The first limit must be above zero and below the second limit.", "الحد الأول لازم يكون أكبر من صفر وأقل من الحد الثاني."),
        ["Admin.View"] = ("Open the page in the store", "افتح الصفحة بالمتجر")
    };
}

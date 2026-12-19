namespace Nop.Plugin.Misc.StoreReviews;

public static class StoreReviewsDefaults
{
    public const string SystemName = "Misc.StoreReviews";
    public const string ViewPath = "~/Plugins/Misc.StoreReviews/Views/";
    public const string Resources = "Plugins.Misc.StoreReviews";
    public const string PageRoute = "Plugin.Misc.StoreReviews.Page";
    public const string SendRoute = "Plugin.Misc.StoreReviews.Send";
    public const string HelpfulRoute = "Plugin.Misc.StoreReviews.Helpful";
    public const string ConfigureRoute = "Plugin.Misc.StoreReviews.Configure";
    public const string ModerateRoute = "Plugin.Misc.StoreReviews.Moderate";

    public const int MinLength = 10;
    public const int MaxLength = 1000;
    public const int NameLength = 40;
    public const int PageSize = 8;
    public const int AdminPageSize = 20;
    public const string SortHelpful = "helpful";

    public static readonly Dictionary<string, (string En, string Ar)> Texts = new()
    {
        ["Title"] = ("Reviews", "آراءكم"),
        ["Lead"] = ("What customers say about Yumtrip, in their own words.", "شو بحكوا زباين Yumtrip عن تجربتهم، بكلماتهم هم."),
        ["OutOf"] = ("{0} out of 5 stars", "{0} من 5 نجوم"),
        ["Filter"] = ("Filter by stars", "فلترة بالنجوم"),
        ["All"] = ("All reviews", "كل الآراء"),
        ["Sort"] = ("Sort reviews", "ترتيب الآراء"),
        ["Newest"] = ("Newest", "الأحدث"),
        ["MostHelpful"] = ("Most helpful", "الأكثر فائدة"),
        ["Verified"] = ("Bought from Yumtrip", "اشترى من Yumtrip"),
        ["Nameless"] = ("Yumtrip customer", "زبون Yumtrip"),
        ["Helpful"] = ("Helpful", "مفيد"),
        ["Helpful.Login"] = ("Log in to mark this review as helpful", "سجّل دخولك لتحط مفيد على هالرأي"),
        ["Yours"] = ("Your review", "رأيك"),
        ["Failed"] = ("That did not work. Refresh the page and try again.", "ما زبطت. حدّث الصفحة وجرّب مرة ثانية."),
        ["Failed.Login"] = ("You are no longer logged in. Log in, then try again.", "انتهت جلستك. سجّل دخولك وجرّب مرة ثانية."),
        ["Failed.Own"] = ("You cannot mark your own review as helpful.", "ما بتقدر تحط مفيد على رأيك إنت."),
        ["Failed.Gone"] = ("This review is no longer published.", "هالرأي ما عاد منشور."),
        ["None.Title"] = ("No reviews yet", "لسه ما في آراء"),
        ["None"] = ("Be the first to tell us how your order went.", "كون أول واحد يحكيلنا كيف كانت تجربته."),
        ["NoneFiltered.Title"] = ("No reviews with this rating", "ما في آراء بهالتقييم"),
        ["NoneFiltered"] = ("Try another number of stars, or see them all.", "جرّب عدد نجوم ثاني، أو شوف كل الآراء."),
        ["Pages"] = ("Pages of reviews", "صفحات الآراء"),
        ["Previous"] = ("Previous", "السابق"),
        ["Next"] = ("Next", "التالي"),
        ["PageOf"] = ("Page {0} of {1}", "صفحة {0} من {1}"),
        ["Write"] = ("Write a review", "اكتب رأيك"),
        ["Write.Login"] = ("Log in to write your review. It shows with your first name only.", "سجّل دخولك لتكتب رأيك. بيظهر باسمك الأول بس."),
        ["Login"] = ("Log in", "تسجيل الدخول"),
        ["Register"] = ("Create an account", "اعمل حساب"),
        ["Rating"] = ("Your rating", "تقييمك"),
        ["Body"] = ("Your review", "رأيك"),
        ["Body.Hint"] = ("From {0} to {1} characters.", "من {0} إلى {1} حرف."),
        ["Note"] = ("We read every review before it is published, and show your first name only.", "منقرأ كل رأي قبل ما ننشره، ومنعرض اسمك الأول بس."),
        ["Send"] = ("Send review", "ابعت رأيك"),
        ["Edit"] = ("Change my review", "عدّل رأيي"),
        ["Edit.Note"] = ("The changed review is hidden until we approve it again.", "الرأي المعدّل بيختفي لحد ما نوافق عليه من جديد."),
        ["Sent"] = ("Thank you! Your review will show here once we approve it.", "شكرًا إلك! رأيك بيظهر هون بعد ما نوافق عليه."),
        ["State.Pending"] = ("Waiting for approval. Only you can see it for now.", "بانتظار الموافقة. حاليًا إنت بس بتشوفه."),
        ["State.Published"] = ("Published. Thank you!", "منشور. شكرًا إلك!"),
        ["State.Rejected"] = ("This review was not published. You can change it and send it again.", "هالرأي ما انتشر. بتقدر تعدّله وتبعته مرة ثانية."),
        ["Error.Rating"] = ("Choose from 1 to 5 stars.", "اختار من نجمة لخمس نجوم."),
        ["Error.Short"] = ("Write at least {0} characters.", "اكتب {0} حروف على الأقل."),
        ["Error.Long"] = ("Your review is too long. The limit is {0} characters.", "رأيك طويل شوي. الحد {0} حرف."),
        ["Admin.Menu"] = ("Store reviews", "آراء المتجر"),
        ["Admin.Intro"] = ("Nothing shows in the store until you approve it. A customer who changes a review sends it here again.", "ما بيظهر إشي بالمتجر قبل موافقتك. وإذا عدّل الزبون رأيه بيرجع لهون."),
        ["Admin.Pending"] = ("Waiting", "بانتظار الموافقة"),
        ["Admin.Published"] = ("Published", "المنشورة"),
        ["Admin.Rejected"] = ("Rejected", "المرفوضة"),
        ["Admin.Customer"] = ("Customer", "الزبون"),
        ["Admin.Review"] = ("Review", "الرأي"),
        ["Admin.Date"] = ("Sent", "تاريخ الإرسال"),
        ["Admin.Approve"] = ("Approve", "موافقة ونشر"),
        ["Admin.Reject"] = ("Reject", "رفض"),
        ["Admin.Hide"] = ("Take down", "إخفاء"),
        ["Admin.None"] = ("No reviews here.", "ما في آراء هون."),
        ["Admin.Done"] = ("The review was updated.", "تم تحديث الرأي."),
        ["Admin.Changed"] = ("The customer changed this review in the meantime. Read it again before you decide.", "الزبون عدّل هالرأي قبل شوي. اقرأه مرة ثانية قبل ما تقرر.")
    };
}

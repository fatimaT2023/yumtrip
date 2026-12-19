namespace Nop.Plugin.Widgets.SavedMixes;

public static class SavedMixesDefaults
{
    public const string SystemName = "Widgets.SavedMixes";
    public const string ViewPath = "~/Plugins/Widgets.SavedMixes/Views/";
    public const string Resources = "Plugins.Widgets.SavedMixes";
    public const string Route = "Plugin.Widgets.SavedMixes.";
    public const int NavigationTab = 25;
    public const int NameLength = 60;
    public const int MaxItems = 40;
    public const int MaxQuantity = 99;
    public const int MaxMixes = 50;
    public const int PickerSize = 12;

    public static readonly Dictionary<string, (string En, string Ar)> Texts = new()
    {
        ["Title"] = ("My mixes", "تشكيلاتي"),
        ["SaveMine"] = ("Save my mix", "احفظ تشكيلتي"),
        ["Lead"] = ("Your favourite snacks, saved and ready to order again.", "سناكاتك المفضّلة محفوظة، وجاهزة تطلبها كمان مرة."),
        ["CartHint"] = ("Like these picks? Save them and order them again in one click.", "عجبتك هالاختيارات؟ احفظها، وارجع اطلبها بكبسة."),
        ["None"] = ("No saved mixes yet. Make your first one and order it again any time.", "لسه ما عندك تشكيلات محفوظة. اعمل أول وحدة، وارجع اطلبها وقت ما بدك."),
        ["New"] = ("Make a new mix", "اعمل تشكيلة جديدة"),
        ["Open"] = ("Open and edit", "افتح وعدّل"),
        ["AddToCart"] = ("Add to cart", "أضف للسلة"),
        ["Delete"] = ("Delete", "احذف"),
        ["DeleteAsk"] = ("Delete this mix?", "بدك تحذف هالتشكيلة؟"),
        ["DeleteYes"] = ("Yes, delete", "آه، احذفها"),
        ["DeleteNo"] = ("Keep it", "لا، خلّيها"),
        ["Back"] = ("Back to my mixes", "ارجع لتشكيلاتي"),
        ["NewTitle"] = ("Your mix", "تشكيلتك"),
        ["Name"] = ("Name your mix", "سمّي تشكيلتك"),
        ["NameHint"] = ("For example: Friday night", "مثلًا: سهرة الجمعة"),
        ["NameNeeded"] = ("Give your mix a name first.", "اكتب اسم للتشكيلة أول."),
        ["ItemsNeeded"] = ("Add at least one snack to your mix.", "أضف سناك واحد على الأقل لتشكيلتك."),
        ["TooMany"] = ("You have reached the limit of {0} saved mixes. Delete one to save another.", "وصلت الحد الأعلى، {0} تشكيلة محفوظة. احذف وحدة عشان تحفظ غيرها."),
        ["SaveChanges"] = ("Save changes", "احفظ التعديلات"),
        ["Saved"] = ("“{0}” is saved.", "انحفظت «{0}»."),
        ["Deleted"] = ("The mix was deleted.", "انحذفت التشكيلة."),
        ["BackFromLogin"] = ("You are signed in and your choices are still here. Press save to keep them.", "سجّلت دخولك واختياراتك زي ما هي. اضغط حفظ عشان تنحفظ بحسابك."),
        ["GuestTitle"] = ("Sign in to save your mix", "سجّل دخولك عشان نحفظ تشكيلتك"),
        ["GuestText"] = ("Your choices stay as they are, and you come back here right after.", "اختياراتك بتضل زي ما هي، وبترجع لهون مباشرة بعد الدخول."),
        ["Login"] = ("Sign in", "تسجيل الدخول"),
        ["Register"] = ("Create an account", "حساب جديد"),
        ["Close"] = ("Close", "إغلاق"),
        ["Empty"] = ("Your mix is empty. Pick snacks from the list.", "تشكيلتك فاضية. اختار سناكات من القائمة."),
        ["Total"] = ("Total today", "المجموع بأسعار اليوم"),
        ["Quantity"] = ("Quantity of {0}", "كمية {0}"),
        ["More"] = ("One more", "زيد واحد"),
        ["Less"] = ("One less", "نقّص واحد"),
        ["Remove"] = ("Remove {0}", "شيل {0}"),
        ["Was"] = ("The price changed. It was {0} when you saved it.", "تغيّر السعر. كان {0} لما حفظتها."),
        ["Gone"] = ("No longer available in the store.", "ما عاد متوفر بالمتجر."),
        ["Out"] = ("Out of stock right now.", "خلص من المخزون حاليًا."),
        ["Left"] = ("Only {0} left.", "ضايل {0} بس."),
        ["SomeUnavailable"] = ("Some snacks in this mix are not available right now. They stay in your mix, and are left out of the total and the cart.", "في سناكات بهالتشكيلة مش متوفرة حاليًا. بتضل محفوظة بتشكيلتك، بس ما بتنحسب بالمجموع ولا بتنضاف للسلة."),
        ["CardUnavailable"] = ("Not available now: {0}", "مش متوفر حاليًا: {0}"),
        ["CardLimited"] = ("Less in stock than your mix needs: {0}", "المتوفر أقل من كمية تشكيلتك: {0}"),
        ["Count"] = ("Items: {0}", "عدد القطع: {0}"),
        ["Pick"] = ("Add snacks", "أضف سناكات"),
        ["Search"] = ("Search for a snack", "دوّر على سناك"),
        ["All"] = ("All", "الكل"),
        ["Add"] = ("Add", "أضف"),
        ["InMix"] = ("In your mix", "بتشكيلتك"),
        ["ShowMore"] = ("Show more", "شوف كمان"),
        ["NoResults"] = ("No snacks found. Try another word.", "ما لقينا سناكات. جرّب كلمة ثانية."),
        ["Nothing"] = ("Nothing in this mix can be added to the cart right now.", "ما في إشي بهالتشكيلة بنقدر نضيفه للسلة حاليًا."),
        ["NotAdded"] = ("Please note:", "انتبه:"),
        ["AddedLess"] = ("{0}: added {1}, that is all we have.", "{0}: أضفنا {1}، هاد كل المتوفر."),
        ["Failed"] = ("Something went wrong. Please try again.", "صار خطأ. جرّب كمان مرة.")
    };
}

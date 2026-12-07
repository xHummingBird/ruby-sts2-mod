using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace Ruby.RubyCode.Extensions;

public static class RubyStaticHoverTips
{
    public static readonly IHoverTip CrescentMastery =
        new HoverTip(
            new LocString(
                "static_hover_tips",
                "RUBY_CRESCENT_MASTERY.title"),
            new LocString(
                "static_hover_tips",
                "RUBY_CRESCENT_MASTERY.description"));

    public static readonly IHoverTip Critical =
        new HoverTip(
            new LocString(
                "static_hover_tips",
                "RUBY_CRITICAL.title"),
            new LocString(
                "static_hover_tips",
                "RUBY_CRITICAL.description"));
}
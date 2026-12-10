using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Ruby.RubyCode.Cards.Rare;
using Ruby.RubyCode.Extensions;

namespace Ruby.RubyCode.Powers;

public class DustCrystalDexterityPower :
    TemporaryDexterityPower,
    ICustomModel
{
    public override AbstractModel OriginModel =>
        ModelDb.Card<DustCrystal>();

    protected override bool IsPositive => true;

    public string? CustomPackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigBetaIconPath => null;
}
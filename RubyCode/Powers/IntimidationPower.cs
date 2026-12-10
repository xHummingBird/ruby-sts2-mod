using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Ruby.RubyCode.Cards.Common;
using Ruby.RubyCode.Extensions;

namespace Ruby.RubyCode.Powers;

public class IntimidationPower :
    TemporaryStrengthPower,
    ICustomModel
{
    public override AbstractModel OriginModel =>
        ModelDb.Card<Intimidation>();

    protected override bool IsPositive => false;

    public string? CustomPackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigBetaIconPath => null;
}
using System;
using BaseLib.Utils;
using Ichigo.IchigoCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace RubyCode.Cards.Basic;

public class DefendRuby() : RubyCard(
    1,
    CardType.Skill,
    CardRarity.Basic,
    TargetType.Self
){
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Defend };
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move)];

    protected override async Task OnPlay(CardPlayContext context, CardPlay play)
    {
            await CommonActions.CardBlock(this, play);
    };

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m)
    }
}
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Powers;
using MegaCrit.Sts2.Core.Models.Powers;


namespace Ruby.RubyCode.Cards.Common;

public class QuickReload() : RubyCard(
    0,
    CardType.Skill,
    CardRarity.Common,
    TargetType.Self
)
{
    protected override bool ShouldGlowGoldInternal =>
        CombatManager.Instance.History.CardPlaysStarted
            .Count(e =>
                e.HappenedThisTurn(CombatState) &&
                e.CardPlay.Player == Owner) == 0;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => 
    [
        CardKeyword.Exhaust
    ];

    private bool IsFirstCardThisTurn => CombatManager.Instance.History.CardPlaysStarted
        .Count((CardPlayStartedEntry e) => e.HappenedThisTurn(CombatState) && e.CardPlay.Player == Owner) == 1;

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
        int energyGain = DynamicVars.Energy.IntValue;
        if (IsFirstCardThisTurn)
        {
            energyGain += 1;
        }

        await PlayerCmd.GainEnergy(energyGain, Owner);
	}
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}

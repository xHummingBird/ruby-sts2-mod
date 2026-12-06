using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Ruby.RubyCode.Mechanics;

public interface IHunterCard
{
    bool EnhancedOnFirstHunterAttack { get; set; }

    Task OnEnhancedPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) => Task.CompletedTask;
}

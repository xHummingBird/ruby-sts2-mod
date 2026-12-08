using MegaCrit.Sts2.Core.Entities.Powers;

namespace Ruby.RubyCode.Powers;

public class CrescendoPower : RubyPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
    
}
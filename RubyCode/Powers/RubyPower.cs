using BaseLib.Abstracts;
using BaseLib.Extensions;
using Ruby.RubyCode.Extensions;
using Godot;

namespace Ruby.RubyCode.Powers;

public abstract class RubyPower : CustomPowerModel
{
    //Loads from Ruby/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}

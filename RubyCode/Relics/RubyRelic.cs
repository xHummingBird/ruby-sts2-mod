using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Ruby.RubyCode.Character;
using Ruby.RubyCode.Extensions;
using Godot;

namespace Ruby.RubyCode.Relics;

[Pool(typeof(RubyRelicPool))]
public abstract class RubyRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".BigRelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}

using BaseLib.Abstracts;
using BaseLib.Utils;
using Ruby.RubyCode.Character;

namespace Ruby.RubyCode.Potions;

[Pool(typeof(RubyPotionPool))]
public abstract class RubyPotion : CustomPotionModel;

using BaseLib.Abstracts;
using Ruby.RubyCode.Extensions;
using Godot;

namespace Ruby.RubyCode.Character;

public class RubyPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Ruby.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}
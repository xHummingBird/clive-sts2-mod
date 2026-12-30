using BaseLib.Abstracts;
using Clive.CliveCode.Extensions;
using Godot;

namespace Clive.CliveCode.Character;

public class ClivePotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Clive.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}
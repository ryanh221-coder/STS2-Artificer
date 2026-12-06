using BaseLib.Abstracts;
using Artificer.ArtificerCode.Extensions;
using Godot;

namespace Artificer.ArtificerCode.Character;

public class ArtificerPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Artificer.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}
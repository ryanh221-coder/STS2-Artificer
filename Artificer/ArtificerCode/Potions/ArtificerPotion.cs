using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Artificer.ArtificerCode.Character;
using Artificer.ArtificerCode.Extensions;

namespace Artificer.ArtificerCode.Potions;

[Pool(typeof(ArtificerPotionPool))]
public abstract class ArtificerPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}
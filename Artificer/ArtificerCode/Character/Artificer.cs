using BaseLib.Abstracts;
using Artificer.ArtificerCode.Cards;
using Artificer.ArtificerCode.Relics;
using BaseLib.Utils.NodeFactories;
using Artificer.ArtificerCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Artificer.ArtificerCode.Character;

public class Artificer : PlaceholderCharacterModel
{
    public const string CharacterId = "Artificer";
    
    public static readonly Color Color = new("ce914b");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 72;
    
    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<WorkshopStrike>(),
        ModelDb.Card<WorkshopStrike>(),
        ModelDb.Card<WorkshopStrike>(),
        ModelDb.Card<WorkshopStrike>(),
        ModelDb.Card<WorkshopDefend>(),
        ModelDb.Card<WorkshopDefend>(),
        ModelDb.Card<WorkshopDefend>(),
        ModelDb.Card<WorkshopDefend>(),
        ModelDb.Card<Salvage>(),
        ModelDb.Card<DeployTurret>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<PortableWorkshop>()
    ];
    
    public override CardPoolModel CardPool => ModelDb.CardPool<ArtificerCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<ArtificerRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<ArtificerPotionPool>();
    
    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets. 
        These are just some of the simplest assets, given some placeholders to differentiate your character with. 
        You don't have to, but you're suggested to rename these images. */
    // A texture-backed combat visual is supported by BaseLib; keep the original
    // animated placeholder if the separately distributed texture is absent.
    public override NCreatureVisuals? CreateCustomVisuals()
    {
        var path = "character/artificer_combat.png".ImagePath();
        if (!ResourceLoader.Exists(path)) return base.CreateCustomVisuals();
        var texture = GD.Load<Texture2D>(path);
        if (texture == null) return base.CreateCustomVisuals();
        return NodeFactory<NCreatureVisuals>.CreateFromResource(texture);
    }

    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}
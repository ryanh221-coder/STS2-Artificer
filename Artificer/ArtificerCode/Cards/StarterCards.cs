using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils;

namespace Artificer.ArtificerCode.Cards;

public sealed class WorkshopStrike : ArtificerCard
{
    public WorkshopStrike() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) {}
    public override IEnumerable<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(context);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}

public sealed class WorkshopDefend : ArtificerCard
{
    public WorkshopDefend() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self) {}
    public override IEnumerable<CardTag> CanonicalTags => [CardTag.Defend];
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    }
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);
}

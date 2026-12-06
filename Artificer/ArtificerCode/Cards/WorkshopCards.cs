using Artificer.ArtificerCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils;

namespace Artificer.ArtificerCode.Cards;

public sealed class Salvage : ArtificerCard
{
    public Salvage() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(5, ValueProp.Move), new IntVar("Components", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(context);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars["Components"].UpgradeValueBy(1);
    }
}

public sealed class DeployTurret : ArtificerCard
{
    public DeployTurret() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.CanBuild(Owner, DynamicVars["PartsCost"].BaseValue);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var creature = Owner.Creature;
        var parts = creature.GetPower<ComponentsPower>();
        var cost = DynamicVars["PartsCost"].BaseValue;
        if (parts == null || parts.Amount < cost || !MachineRules.CanBuild(Owner, cost))
            return;
        await PowerCmd.ModifyAmount(context, parts, -cost, creature, this);
        await PowerCmd.Apply<TurretPower>(context, creature, 1, creature, this);
        MachineRules.RefreshCapacity(Owner);
    }
    protected override void OnUpgrade() => DynamicVars["PartsCost"].UpgradeValueBy(-1);
}

// First reward card, so the character has a non-basic reward available.
public sealed class SpareParts : ArtificerCard
{
    public SpareParts() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() => DynamicVars["Components"].UpgradeValueBy(2);
}

using Artificer.ArtificerCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils;

namespace Artificer.ArtificerCode.Cards;

public sealed class DeployShield : ArtificerCard
{
    public DeployShield() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.CanBuild(Owner, DynamicVars["PartsCost"].BaseValue);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.Spend(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await PowerCmd.Apply<ShieldGeneratorPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class DeployFabricator : ArtificerCard
{
    public DeployFabricator() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.CanBuild(Owner, DynamicVars["PartsCost"].BaseValue);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.Spend(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await PowerCmd.Apply<FabricatorPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class DeployCapacitor : ArtificerCard
{
    public DeployCapacitor() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.CanBuild(Owner, DynamicVars["PartsCost"].BaseValue);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 5)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.Spend(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await PowerCmd.Apply<CapacitorPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class EmergencyPower : ArtificerCard
{
    public EmergencyPower() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.Count(Owner) > 0;
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await MachineRules.ActivateChosen(context, Owner);
    }
    protected override void OnUpgrade() { EnergyCost.UpgradeBy(-1); }
}

public sealed class ChainReaction : ArtificerCard
{
    public ChainReaction() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.Count(Owner) > 0;
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await MachineRules.Activate(context, Owner, true);
    }
    protected override void OnUpgrade() { EnergyCost.UpgradeBy(-1); }
}

public sealed class Recycle : ArtificerCard
{
    public Recycle() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.Count(Owner) > 0;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 4)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.RecycleChosen(context, Owner, this)) return;
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(1); }
}

public sealed class IndustrialExpansion : ArtificerCard
{
    public IndustrialExpansion() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self) {}
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ExpandedCapacityPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
    }
    protected override void OnUpgrade() { EnergyCost.UpgradeBy(-1); }
}

public sealed class FullyOperational : ArtificerCard
{
    public FullyOperational() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.Count(Owner) > 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await MachineRules.Activate(context, Owner, true);
        await MachineRules.Activate(context, Owner, true);
    }
    protected override void OnUpgrade() { EnergyCost.UpgradeBy(-1); }
}

public sealed class CalibratedOutput : ArtificerCard
{
    public CalibratedOutput() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + 3 * MachineRules.Count(Owner)).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(3); }
}

public sealed class DefensiveArray : ArtificerCard
{
    public DefensiveArray() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(4, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.BaseValue + 2 * MachineRules.Count(Owner), ValueProp.Move, play);
    }
    protected override void OnUpgrade() { DynamicVars.Block.UpgradeValueBy(3); }
}

public sealed class ScrapEconomy : ArtificerCard
{
    public ScrapEconomy() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue + MachineRules.Count(Owner), Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(1); }
}

public sealed class PowerSurge : ArtificerCard
{
    public PowerSurge() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override bool IsPlayable => Owner.Creature.GetPowerAmount<CapacitorPower>() > 0;
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (Owner.Creature.GetPowerAmount<CapacitorPower>() > 0) await PlayerCmd.GainEnergy(2, Owner);
    }
    protected override void OnUpgrade() { EnergyCost.UpgradeBy(-1); }
}

public sealed class AssemblyReview : ArtificerCard
{
    public AssemblyReview() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue + MachineRules.Count(Owner), Owner);
    }
    protected override void OnUpgrade() { DynamicVars.Cards.UpgradeValueBy(1); }
}


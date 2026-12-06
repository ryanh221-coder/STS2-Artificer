using Artificer.ArtificerCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils;

namespace Artificer.ArtificerCode.Cards;

public sealed class DeployRecycler : ArtificerCard
{
    public DeployRecycler() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.CanBuild(Owner, DynamicVars["PartsCost"].BaseValue);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 4)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.Spend(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await PowerCmd.Apply<RecyclerPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class DeployTeslaCoil : ArtificerCard
{
    public DeployTeslaCoil() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.CanBuild(Owner, DynamicVars["PartsCost"].BaseValue);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 5)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.Spend(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await PowerCmd.Apply<TeslaCoilPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class DeployResearchStation : ArtificerCard
{
    public DeployResearchStation() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.CanBuild(Owner, DynamicVars["PartsCost"].BaseValue);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 5)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.Spend(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await PowerCmd.Apply<ResearchStationPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class DeployAmplifier : ArtificerCard
{
    public DeployAmplifier() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.CanBuild(Owner, DynamicVars["PartsCost"].BaseValue);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 5)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.Spend(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await PowerCmd.Apply<AmplifierPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class BatteryReserve : ArtificerCard
{
    public BatteryReserve() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        if (Owner.Creature.GetPowerAmount<CapacitorPower>() > 0) await PlayerCmd.GainEnergy(1, Owner);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(2); }
}

public sealed class ArcDischarge : ArtificerCard
{
    public ArcDischarge() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + 4 * Owner.Creature.GetPowerAmount<TeslaCoilPower>()).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(3); }
}

public sealed class ResearchGrant : ArtificerCard
{
    public ResearchGrant() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1), new IntVar("Components", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue + Owner.Creature.GetPowerAmount<ResearchStationPower>(), Owner);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(2); }
}

public sealed class MaterialRecovery : ArtificerCard
{
    public MaterialRecovery() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6, ValueProp.Move), new IntVar("Components", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue + 2 * Owner.Creature.GetPowerAmount<RecyclerPower>(), Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars.Block.UpgradeValueBy(4); }
}

public sealed class CrossCircuit : ArtificerCard
{
    public CrossCircuit() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.Count(Owner) > 0 && Owner.Creature.GetPowerAmount<ComponentsPower>() >= DynamicVars["PartsCost"].BaseValue;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var c = Owner.Creature;
        var parts = c.GetPower<ComponentsPower>();
        var cost = DynamicVars["PartsCost"].BaseValue;
        if (parts == null || parts.Amount < cost || MachineRules.Count(Owner) == 0) return;
        await PowerCmd.ModifyAmount(context, parts, -cost, c, this);
        await MachineRules.Activate(context, Owner, true);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class FactoryReset : ArtificerCard
{
    public FactoryReset() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.Count(Owner) > 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 5)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.RecycleChosen(context, Owner, this)) return;
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await MachineRules.Activate(context, Owner, true);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(2); }
}


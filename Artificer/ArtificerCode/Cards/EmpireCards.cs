using Artificer.ArtificerCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils;

namespace Artificer.ArtificerCode.Cards;

public sealed class ScrapShot : ArtificerCard
{
    public ScrapShot() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move), new IntVar("PartsCost", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        var paid = await MachineRules.SpendParts(context, Owner, DynamicVars["PartsCost"].BaseValue, this);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + (paid ? 6 : 0)).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(3); }
}

public sealed class BenchTest : ArtificerCard
{
    public BenchTest() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2), new IntVar("Components", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        if (MachineRules.Count(Owner) == 0) await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(2); }
}

public sealed class PocketSalvage : ArtificerCard
{
    public PocketSalvage() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(2); }
}

public sealed class RivetedGuard : ArtificerCard
{
    public RivetedGuard() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6, ValueProp.Move), new IntVar("PartsCost", 1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var paid = await MachineRules.SpendParts(context, Owner, DynamicVars["PartsCost"].BaseValue, this);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.BaseValue + (paid ? 4 : 0), ValueProp.Move, play);
    }
    protected override void OnUpgrade() { DynamicVars.Block.UpgradeValueBy(3); }
}

public sealed class OpenSocket : ArtificerCard
{
    public OpenSocket() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var slots = MachineRules.FreeSlots(Owner);
        if (slots > 0) await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue * slots, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(1); }
}

public sealed class HookAndHammer : ArtificerCard
{
    public HookAndHammer() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move), new IntVar("Components", 1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (Owner.Creature.CombatState?.HittableEnemies.Any() == true) await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(3); }
}

public sealed class FaultFinder : ArtificerCard
{
    public FaultFinder() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2), new IntVar("Components", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        if (MachineRules.FreeSlots(Owner) == 0) await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars.Cards.UpgradeValueBy(1); }
}

public sealed class MetalStock : ArtificerCard
{
    public MetalStock() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 2), new BlockVar(3, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.BaseValue + 2 * MachineRules.FreeSlots(Owner), ValueProp.Move, play);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(2); }
}

public sealed class PackingList : ArtificerCard
{
    public PackingList() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(7, ValueProp.Move), new CardsVar(1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.BaseValue, ValueProp.Move, play);
        if (MachineRules.Count(Owner) == 0) await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade() { DynamicVars.Block.UpgradeValueBy(3); }
}

public sealed class HeavyWrench : ArtificerCard
{
    public HeavyWrench() : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(16, ValueProp.Move), new IntVar("Components", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (Owner.Creature.CombatState?.HittableEnemies.Any() == true) await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(5); }
}

public sealed class FiringDrill : ArtificerCard
{
    public FiringDrill() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await MachineRules.ActivateMatching(context, Owner, m => m is TurretPower or TeslaCoilPower);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(2); }
}

public sealed class ReinforceSystems : ArtificerCard
{
    public ReinforceSystems() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.BaseValue, ValueProp.Move, play);
        await MachineRules.ActivateMatching(context, Owner, m => m is ShieldGeneratorPower);
    }
    protected override void OnUpgrade() { DynamicVars.Block.UpgradeValueBy(3); }
}

public sealed class ProductionRun : ArtificerCard
{
    public ProductionRun() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await MachineRules.ActivateMatching(context, Owner, m => m is FabricatorPower or RecyclerPower);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(2); }
}

public sealed class PowerRouting : ArtificerCard
{
    public PowerRouting() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override bool IsPlayable => Owner.Creature.GetPowerAmount<ComponentsPower>() >= DynamicVars["PartsCost"].BaseValue && MachineRules.Active(Owner).Any(m => m is CapacitorPower or ResearchStationPower);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.SpendParts(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await MachineRules.ActivateMatching(context, Owner, m => m is CapacitorPower or ResearchStationPower);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class SignalTuning : ArtificerCard
{
    public SignalTuning() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        await MachineRules.ActivateMatching(context, Owner, m => m is AmplifierPower);
    }
    protected override void OnUpgrade() { DynamicVars.Cards.UpgradeValueBy(1); }
}

public sealed class StripWeaponry : ArtificerCard
{
    public StripWeaponry() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, ValueProp.Move), new IntVar("Components", 5)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        var stripped = await MachineRules.RecycleChosen(context, Owner, this, m => m is TurretPower or TeslaCoilPower);
        if (stripped) await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + (stripped ? 7 : 0)).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(4); }
}

public sealed class SalvageSystems : ArtificerCard
{
    public SalvageSystems() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override bool IsPlayable => MachineRules.Active(Owner).Any(m => m is not TurretPower && m is not TeslaCoilPower);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 5), new CardsVar(1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.RecycleChosen(context, Owner, this, m => m is not TurretPower && m is not TeslaCoilPower)) return;
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(2); }
}

public sealed class PressurizedShot : ArtificerCard
{
    public PressurizedShot() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(14, ValueProp.Move), new IntVar("PartsCost", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        var paid = await MachineRules.SpendParts(context, Owner, DynamicVars["PartsCost"].BaseValue, this);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + (paid ? 14 : 0)).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(5); }
}

public sealed class HeatSink : ArtificerCard
{
    public HeatSink() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(7, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var paid = Math.Min(3m, Owner.Creature.GetPowerAmount<ComponentsPower>());
        if (paid > 0) await MachineRules.SpendParts(context, Owner, paid, this);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.BaseValue + 3 * paid, ValueProp.Move, play);
    }
    protected override void OnUpgrade() { DynamicVars.Block.UpgradeValueBy(3); }
}

public sealed class ConversionKit : ArtificerCard
{
    public ConversionKit() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override bool IsPlayable => MachineRules.Active(Owner).Any(m => m is not TurretPower);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.RecycleChosen(context, Owner, this, m => m is not TurretPower)) return;
        await PowerCmd.Apply<TurretPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(2); }
}

public sealed class ReserveCell : ArtificerCard
{
    public ReserveCell() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override bool IsPlayable => Owner.Creature.GetPowerAmount<ComponentsPower>() >= DynamicVars["PartsCost"].BaseValue;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.SpendParts(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await PlayerCmd.GainEnergy(2, Owner);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class BlueprintCache : ArtificerCard
{
    public BlueprintCache() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override bool IsPlayable => Owner.Creature.GetPowerAmount<ComponentsPower>() >= DynamicVars["PartsCost"].BaseValue;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 2), new CardsVar(3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.SpendParts(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-1); }
}

public sealed class FullRack : ArtificerCard
{
    public FullRack() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + (MachineRules.FreeSlots(Owner) == 0 ? 9 : 0)).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(4); }
}

public sealed class HeavyIndustry : ArtificerCard
{
    public HeavyIndustry() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override bool IsPlayable => MachineRules.Count(Owner) > 0 && Owner.Creature.GetPowerAmount<ComponentsPower>() >= DynamicVars["PartsCost"].BaseValue;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("PartsCost", 6)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!await MachineRules.SpendParts(context, Owner, DynamicVars["PartsCost"].BaseValue, this)) return;
        await MachineRules.Activate(context, Owner, true);
        await MachineRules.Activate(context, Owner, true);
    }
    protected override void OnUpgrade() { DynamicVars["PartsCost"].UpgradeValueBy(-2); }
}

public sealed class MobileFoundry : ArtificerCard
{
    public MobileFoundry() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override bool IsPlayable => MachineRules.FreeSlots(Owner) > 0;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (MachineRules.FreeSlots(Owner) <= 0) return;
        await PowerCmd.Apply<RecyclerPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { EnergyCost.UpgradeBy(-1); }
}

public sealed class FinalSalvo : ArtificerCard
{
    public FinalSalvo() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(16, ValueProp.Move), new IntVar("Components", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        var stripped = await MachineRules.RecycleChosen(context, Owner, this, m => m is TurretPower or TeslaCoilPower);
        if (stripped) await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + (stripped ? 16 : 0)).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(6); }
}

public sealed class SurplusDividend : ArtificerCard
{
    public SurplusDividend() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        var paid = Math.Min(6m, Owner.Creature.GetPowerAmount<ComponentsPower>());
        if (paid > 0) await MachineRules.SpendParts(context, Owner, paid, this);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + 4 * paid).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(5); }
}

public sealed class RedundantSystems : ArtificerCard
{
    public RedundantSystems() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8, ValueProp.Move), new IntVar("Components", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ExpandedCapacityPower>(context, Owner.Creature, 1, Owner.Creature, this);
        MachineRules.RefreshCapacity(Owner);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.BaseValue, ValueProp.Move, play);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars.Block.UpgradeValueBy(5); }
}

public sealed class CompleteOverhaul : ArtificerCard
{
    public CompleteOverhaul() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override bool IsPlayable => MachineRules.Count(Owner) > 0;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 4), new CardsVar(1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var oldCount = MachineRules.Count(Owner);
        var removed = 0;
        for (int i = 0; i < oldCount; i++)
        {
            if (!await MachineRules.Recycle(context, Owner, this)) break;
            removed++;
        }
        if (removed == 0) return;
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue * removed, Owner.Creature, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue * removed, Owner);
    }
    protected override void OnUpgrade() { DynamicVars["Components"].UpgradeValueBy(1); }
}


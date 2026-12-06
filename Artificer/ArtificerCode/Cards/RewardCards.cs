using Artificer.ArtificerCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils;

namespace Artificer.ArtificerCode.Cards;

public sealed class RivetGun : ArtificerCard
{
    public RivetGun() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}

public sealed class ReinforcedPlating : ArtificerCard
{
    public ReinforcedPlating() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(7, ValueProp.Move), new IntVar("Components", 1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}

public sealed class QuickFix : ArtificerCard
{
    public QuickFix() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(3, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2);
    }
}

public sealed class WorkshopTools : ArtificerCard
{
    public WorkshopTools() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 2), new CardsVar(1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Components"].UpgradeValueBy(1);
    }
}

public sealed class WrenchToss : ArtificerCard
{
    public WrenchToss() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).WithHitCount(2).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }
}

public sealed class ScrapShield : ArtificerCard
{
    public ScrapShield() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(9, ValueProp.Move), new IntVar("Components", 1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4);
    }
}

public sealed class HeavyOrdnance : ArtificerCard
{
    public HeavyOrdnance() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + 4 * Owner.Creature.GetPowerAmount<TurretPower>()).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}

public sealed class FieldRepairs : ArtificerCard
{
    public FieldRepairs() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move), new IntVar("Components", 2), new CardsVar(1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}

public sealed class PrecisionTools : ArtificerCard
{
    public PrecisionTools() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 1), new CardsVar(1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Components"].UpgradeValueBy(1);
    }
}

public sealed class AssemblyLine : ArtificerCard
{
    public AssemblyLine() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(10, ValueProp.Move), new IntVar("Components", 4)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
        DynamicVars["Components"].UpgradeValueBy(1);
    }
}

public sealed class IndustrialBarricade : ArtificerCard
{
    public IndustrialBarricade() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(16, ValueProp.Move), new IntVar("Components", 3)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(5);
    }
}

public sealed class SiegeProtocol : ArtificerCard
{
    public SiegeProtocol() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(14, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + 6 * Owner.Creature.GetPowerAmount<TurretPower>()).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}

public sealed class EmergencyStockpile : ArtificerCard
{
    public EmergencyStockpile() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 4), new CardsVar(2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Components"].UpgradeValueBy(2);
    }
}

public sealed class ArmoredWorkshop : ArtificerCard
{
    public ArmoredWorkshop() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(12, ValueProp.Move), new IntVar("Components", 5), new CardsVar(1)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4);
        DynamicVars["Components"].UpgradeValueBy(1);
    }
}

public sealed class FinalInspection : ArtificerCard
{
    public FinalInspection() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Components", 1), new CardsVar(2)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, DynamicVars["Components"].BaseValue, Owner.Creature, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Components"].UpgradeValueBy(1);
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}


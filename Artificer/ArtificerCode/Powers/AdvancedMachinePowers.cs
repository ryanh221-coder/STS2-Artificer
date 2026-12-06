using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Artificer.ArtificerCode.Powers;

public sealed class RecyclerPower : WorkshopMachinePower
{
    public override async Task ActivateOne(PlayerChoiceContext context, Player player)
    {
        Flash();
        await PowerCmd.Apply<ComponentsPower>(context, Owner, 2, Owner, null);
    }
}

public sealed class TeslaCoilPower : WorkshopMachinePower
{
    public override async Task ActivateOne(PlayerChoiceContext context, Player player)
    {
        var targets = Owner.CombatState?.HittableEnemies.ToArray();
        if (targets == null || targets.Length == 0) return;
        Flash();
        await CreatureCmd.Damage(context, targets, 2, ValueProp.Unpowered, Owner, null, null);
    }
}

public sealed class ResearchStationPower : WorkshopMachinePower
{
    public override async Task ActivateOne(PlayerChoiceContext context, Player player)
    {
        Flash();
        await CardPileCmd.Draw(context, 1, player);
    }
}

public sealed class AmplifierPower : WorkshopMachinePower
{
    public override async Task ActivateOne(PlayerChoiceContext context, Player player)
    {
        // Deliberately exclude every amplifier: amplification cannot recurse.
        var target = MachineRules.Active(player).FirstOrDefault(m => m is not AmplifierPower);
        if (target == null || Owner.CombatState?.HittableEnemies.Any() != true) return;
        Flash();
        await target.ActivateOne(context, player);
    }
}

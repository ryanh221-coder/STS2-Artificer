using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Artificer.ArtificerCode.Powers;

public abstract class WorkshopMachinePower : ArtificerPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public abstract Task ActivateOne(PlayerChoiceContext context, Player player);

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player.Creature != Owner) return;
        var count = Amount;
        for (int i = 0; i < count; i++)
        {
            if (Owner.CombatState?.HittableEnemies.Any() != true) break;
            await ActivateOne(context, player);
        }
    }
}

public sealed class ShieldGeneratorPower : WorkshopMachinePower
{
    public override async Task ActivateOne(PlayerChoiceContext context, Player player)
    {
        Flash();
        await CreatureCmd.GainBlock(Owner, 3, ValueProp.Unpowered, null);
    }
}

public sealed class FabricatorPower : WorkshopMachinePower
{
    public override async Task ActivateOne(PlayerChoiceContext context, Player player)
    {
        Flash();
        await PowerCmd.Apply<ComponentsPower>(context, Owner, 1, Owner, null);
    }
}

public sealed class CapacitorPower : WorkshopMachinePower
{
    public override async Task ActivateOne(PlayerChoiceContext context, Player player)
    {
        Flash();
        await PlayerCmd.GainEnergy(1, player);
    }
}

public sealed class ExpandedCapacityPower : ArtificerPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}

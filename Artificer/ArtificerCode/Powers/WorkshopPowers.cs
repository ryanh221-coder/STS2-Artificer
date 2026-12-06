using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Artificer.ArtificerCode.Powers;

public sealed class ComponentsPower : ArtificerPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}

public sealed class TurretPower : WorkshopMachinePower
{
    public override async Task ActivateOne(PlayerChoiceContext context, Player player)
    {
        var target = Owner.CombatState?.HittableEnemies.FirstOrDefault();
        if (target == null) return;
        Flash();
        await CreatureCmd.Damage(context, new[] { target }, 3, ValueProp.Unpowered, Owner, null, null);
    }
}

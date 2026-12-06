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

public sealed class TurretPower : ArtificerPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player.Creature != Owner) return;
        Flash();
        for (int i = 0; i < Amount; i++)
        {
            // Deterministic first-target behavior for the initial integration test.
            var target = Owner.CombatState?.HittableEnemies.FirstOrDefault();
            if (target == null) break;
            await CreatureCmd.Damage(context, new[] { target }, 3, ValueProp.Unpowered, Owner, null, null);
        }
    }
}

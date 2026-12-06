using Artificer.ArtificerCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Artificer.ArtificerCode;

public static class MachineRules
{
    public static int Count(Player player)
    {
        var c = player.Creature;
        return (int)(c.GetPowerAmount<TurretPower>() + c.GetPowerAmount<ShieldGeneratorPower>() +
            c.GetPowerAmount<FabricatorPower>() + c.GetPowerAmount<CapacitorPower>());
    }

    public static int Capacity(Player player) => 3 + (int)player.Creature.GetPowerAmount<ExpandedCapacityPower>();

    public static IEnumerable<WorkshopMachinePower> Active(Player player)
    {
        var c = player.Creature;
        WorkshopMachinePower?[] machines = [c.GetPower<TurretPower>(), c.GetPower<ShieldGeneratorPower>(),
            c.GetPower<FabricatorPower>(), c.GetPower<CapacitorPower>()];
        foreach (var m in machines)
            if (m != null && m.Amount > 0) yield return m;
    }

    public static bool CanBuild(Player player, decimal cost) =>
        Count(player) < Capacity(player) && player.Creature.GetPowerAmount<ComponentsPower>() >= cost;

    public static async Task<bool> Spend(PlayerChoiceContext context, Player player, decimal cost, CardModel card)
    {
        var c = player.Creature;
        var parts = c.GetPower<ComponentsPower>();
        if (parts == null || !CanBuild(player, cost)) return false;
        await PowerCmd.ModifyAmount(context, parts, -cost, c, card);
        return true;
    }

    public static async Task Activate(PlayerChoiceContext context, Player player, bool all)
    {
        foreach (var machine in Active(player).ToArray())
        {
            int repeats = all ? (int)machine.Amount : 1;
            for (int i = 0; i < repeats; i++)
            {
                if (player.Creature.CombatState?.HittableEnemies.Any() != true) return;
                await machine.ActivateOne(context, player);
            }
            if (!all) return;
        }
    }

    public static async Task<bool> Recycle(PlayerChoiceContext context, Player player, CardModel card)
    {
        var first = Active(player).FirstOrDefault();
        if (first == null) return false;
        await PowerCmd.ModifyAmount(context, first, -1, player.Creature, card);
        return true;
    }
}

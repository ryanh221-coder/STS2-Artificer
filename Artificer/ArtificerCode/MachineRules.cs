using Artificer.ArtificerCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Artificer.ArtificerCode;

public static class MachineRules
{
    public static int Count(Player player) => Active(player).Sum(m => (int)m.Amount);

    public static int Capacity(Player player) => 3 + (int)player.Creature.GetPowerAmount<ExpandedCapacityPower>();

    public static IEnumerable<WorkshopMachinePower> Active(Player player)
    {
        var c = player.Creature;
        WorkshopMachinePower?[] machines = [c.GetPower<TurretPower>(), c.GetPower<ShieldGeneratorPower>(),
            c.GetPower<FabricatorPower>(), c.GetPower<CapacitorPower>(), c.GetPower<RecyclerPower>(),
            c.GetPower<TeslaCoilPower>(), c.GetPower<ResearchStationPower>(), c.GetPower<AmplifierPower>()];
        foreach (var m in machines)
            if (m != null && m.Amount > 0) yield return m;
    }

    public static int FreeSlots(Player player) => Math.Max(0, Capacity(player) - Count(player));

    public static void RefreshCapacity(Player player) =>
        player.Creature.GetPower<WorkshopCapacityPower>()?.Refresh();

    public static async Task<bool> SpendParts(PlayerChoiceContext context, Player player, decimal cost, CardModel card)
    {
        if (cost <= 0) return true;
        var parts = player.Creature.GetPower<ComponentsPower>();
        if (parts == null || parts.Amount < cost) return false;
        await PowerCmd.ModifyAmount(context, parts, -cost, player.Creature, card);
        return true;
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

    public static async Task ActivateMatching(PlayerChoiceContext context, Player player, Func<WorkshopMachinePower, bool> predicate)
    {
        foreach (var machine in Active(player).Where(predicate).ToArray())
        {
            var repeats = machine.Amount;
            for (int i = 0; i < repeats; i++)
            {
                if (player.Creature.CombatState?.HittableEnemies.Any() != true) return;
                await machine.ActivateOne(context, player);
            }
        }
    }

    public static async Task ActivateChosen(PlayerChoiceContext context, Player player)
    {
        var machine = await MachineSelection.Choose(context, player, "ARTIFICER-CHOOSE_ACTIVATE");
        if (machine != null && player.Creature.CombatState?.HittableEnemies.Any() == true)
            await machine.ActivateOne(context, player);
    }

    public static async Task<bool> RecycleChosen(PlayerChoiceContext context, Player player, CardModel card, Func<WorkshopMachinePower, bool>? predicate = null)
    {
        var machine = await MachineSelection.Choose(context, player, "ARTIFICER-CHOOSE_RECYCLE", predicate);
        if (machine == null) return false;
        await PowerCmd.ModifyAmount(context, machine, -1, player.Creature, card);
        RefreshCapacity(player);
        return true;
    }

    public static async Task<bool> Recycle(PlayerChoiceContext context, Player player, CardModel card, Func<WorkshopMachinePower, bool>? predicate = null)
    {
        var first = Active(player).FirstOrDefault(m => predicate == null || predicate(m));
        if (first == null) return false;
        await PowerCmd.ModifyAmount(context, first, -1, player.Creature, card);
        RefreshCapacity(player);
        return true;
    }
}

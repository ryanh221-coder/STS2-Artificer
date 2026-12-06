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

    public const int RefitCost = DeploymentPolicy.RefitCost;

    private static DeploymentDecision DeploymentPlan<T>(Player player, decimal buildCost) where T : WorkshopMachinePower =>
        DeploymentPolicy.Decide(Count(player), Capacity(player), player.Creature.GetPowerAmount<T>() > 0,
            player.Creature.GetPowerAmount<ComponentsPower>(), buildCost);

    // At capacity, an existing type is refitted; an absent type replaces a chosen Machine.
    // With a free slot, deployment always builds an additional unit.
    public static bool CanDeploy<T>(Player player, decimal buildCost) where T : WorkshopMachinePower
    {
        return DeploymentPlan<T>(player, buildCost).CanPlay;
    }

    public static async Task<bool> BuildAndActivate<T>(PlayerChoiceContext context, Player player, CardModel card)
        where T : WorkshopMachinePower
    {
        if (FreeSlots(player) == 0 || player.Creature.CombatState?.HittableEnemies.Any() != true) return false;
        await PowerCmd.Apply<T>(context, player.Creature, 1, player.Creature, card);
        RefreshCapacity(player);
        var machine = player.Creature.GetPower<T>();
        if (machine != null && player.Creature.CombatState?.HittableEnemies.Any() == true)
            await machine.ActivateOne(context, player);
        return true;
    }

    public static async Task Deploy<T>(PlayerChoiceContext context, Player player, decimal buildCost, CardModel card)
        where T : WorkshopMachinePower
    {
        var plan = DeploymentPlan<T>(player, buildCost);
        if (!plan.CanPlay || player.Creature.CombatState?.HittableEnemies.Any() != true) return;

        if (plan.Mode != DeploymentMode.Build)
        {
            var existing = player.Creature.GetPower<T>();
            if (plan.Mode == DeploymentMode.Refit)
            {
                if (existing == null || existing.Amount <= 0) return;
                if (!await SpendParts(context, player, plan.Cost, card)) return;
                if (player.Creature.CombatState?.HittableEnemies.Any() == true)
                    await existing.ActivateOne(context, player);
                return;
            }

            // Replacement gives no salvage payout. Select before charging any Components.
            var old = await MachineSelection.Choose(context, player, "ARTIFICER-CHOOSE_REPLACE");
            if (old == null || player.Creature.CombatState?.HittableEnemies.Any() != true) return;
            var currentPlan = DeploymentPlan<T>(player, buildCost);
            if (!currentPlan.CanPlay || currentPlan.Mode != DeploymentMode.Replace ||
                !Active(player).Any(m => ReferenceEquals(m, old))) return;
            if (!await SpendParts(context, player, currentPlan.Cost, card)) return;
            await PowerCmd.ModifyAmount(context, old, -1, player.Creature, card);
            RefreshCapacity(player);
        }
        else if (!await SpendParts(context, player, plan.Cost, card)) return;

        await BuildAndActivate<T>(context, player, card);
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

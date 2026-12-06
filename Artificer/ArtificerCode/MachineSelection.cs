using Artificer.ArtificerCode.Cards;
using Artificer.ArtificerCode.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Artificer.ArtificerCode;

// Native grid choices are synchronized by the game's PlayerChoiceSynchronizer.
// Deployment cards are temporary visual proxies, never placed in any card pile.
public static class MachineSelection
{
    private static CardModel Preview(WorkshopMachinePower machine) => machine switch
    {
        TurretPower => ModelDb.Card<DeployTurret>(),
        ShieldGeneratorPower => ModelDb.Card<DeployShield>(),
        FabricatorPower => ModelDb.Card<DeployFabricator>(),
        CapacitorPower => ModelDb.Card<DeployCapacitor>(),
        RecyclerPower => ModelDb.Card<DeployRecycler>(),
        TeslaCoilPower => ModelDb.Card<DeployTeslaCoil>(),
        ResearchStationPower => ModelDb.Card<DeployResearchStation>(),
        AmplifierPower => ModelDb.Card<DeployAmplifier>(),
        _ => throw new InvalidOperationException("Unknown Machine type")
    };

    public static async Task<WorkshopMachinePower?> Choose(PlayerChoiceContext context, Player player, string prompt, Func<WorkshopMachinePower, bool>? predicate = null)
    {
        var machines = MachineRules.Active(player).Where(m => predicate == null || predicate(m)).ToArray();
        if (machines.Length == 0) return null;
        if (machines.Length == 1) return machines[0];
        var combat = player.Creature.CombatState;
        if (combat == null) return null;

        var options = new List<CardModel>();
        try
        {
            foreach (var machine in machines)
                options.Add(combat.CreateCard(Preview(machine), player));

            var prefs = new CardSelectorPrefs(new LocString("card_selection", prompt), 1);
            var selected = (await CardSelectCmd.FromSimpleGrid(context, options, player, prefs)).FirstOrDefault();
            var index = selected == null ? -1 : options.IndexOf(selected);
            if (index < 0 || player.Creature.CombatState != combat || machines[index].Amount <= 0)
                return null;
            return machines[index];
        }
        finally
        {
            foreach (var option in options)
                if (combat.ContainsCard(option)) combat.RemoveCard(option);
        }
    }
}

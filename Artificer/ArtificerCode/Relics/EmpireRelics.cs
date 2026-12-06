using Artificer.ArtificerCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Artificer.ArtificerCode.Relics;

public abstract class WorkshopTurnRelic : ArtificerRelic
{
    private int turn;
    protected bool Triggered { get; set; }

    public override Task BeforeCombatStart()
    {
        turn = 0;
        Triggered = false;
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner) return;
        turn++;
        if (player.Creature.CombatState?.HittableEnemies.Any() != true) return;
        await OnWorkshopTurn(context, player, turn);
    }

    protected abstract Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn);
}

public sealed class SalvageSatchel : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(turn == 1)) return;
        Flash();
        await PowerCmd.Apply<ComponentsPower>(context, player.Creature, 2, player.Creature, null);
    }
}

public sealed class RivetedApron : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(MachineRules.Count(player) == 0)) return;
        Flash();
        await CreatureCmd.GainBlock(player.Creature, 3, ValueProp.Unpowered, null);
    }
}

public sealed class SpareCell : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(turn == 2)) return;
        Flash();
        await PlayerCmd.GainEnergy(1, player);
    }
}

public sealed class InspectionLens : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(turn == 2)) return;
        Flash();
        await CardPileCmd.Draw(context, 2, player);
    }
}

public sealed class CopperBusbar : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(MachineRules.Count(player) >= 2) || Triggered) return;
        Triggered = true;
        Flash();
        await PlayerCmd.GainEnergy(2, player);
    }
}

public sealed class ScrapMagnet : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(MachineRules.FreeSlots(player) == 0)) return;
        Flash();
        await PowerCmd.Apply<ComponentsPower>(context, player.Creature, 1, player.Creature, null);
    }
}

public sealed class SafetyValve : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(player.Creature.GetPowerAmount<ComponentsPower>() >= 5)) return;
        Flash();
        await CreatureCmd.GainBlock(player.Creature, 4, ValueProp.Unpowered, null);
    }
}

public sealed class TuningFork : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(MachineRules.Count(player) >= 2) || Triggered) return;
        Triggered = true;
        Flash();
        await MachineRules.Activate(context, player, false);
    }
}

public sealed class WorkshopExtension : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(turn == 1)) return;
        Flash();
        await PowerCmd.Apply<ExpandedCapacityPower>(context, player.Creature, 1, player.Creature, null);
        MachineRules.RefreshCapacity(player);
    }
}

public sealed class AssemblyManual : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(turn == 1)) return;
        Flash();
        await PowerCmd.Apply<ComponentsPower>(context, player.Creature, 3, player.Creature, null);
        await CardPileCmd.Draw(context, 1, player);
    }
}

public sealed class MasterSwitch : WorkshopTurnRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override async Task OnWorkshopTurn(PlayerChoiceContext context, Player player, int turn)
    {
        if (!(MachineRules.FreeSlots(player) == 0) || Triggered) return;
        Triggered = true;
        Flash();
        await MachineRules.Activate(context, player, true);
    }
}


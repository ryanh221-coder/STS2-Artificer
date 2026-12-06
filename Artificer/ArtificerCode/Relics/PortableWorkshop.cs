using Artificer.ArtificerCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Artificer.ArtificerCode.Relics;

public sealed class PortableWorkshop : ArtificerRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    private bool granted;
    public override Task BeforeCombatStart()
    {
        granted = false;
        return Task.CompletedTask;
    }
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner || granted) return;
        granted = true;
        Flash();
        await PowerCmd.Apply<ComponentsPower>(context, Owner.Creature, 3, Owner.Creature, null);
        await PowerCmd.Apply<WorkshopCapacityPower>(context, Owner.Creature, 1, Owner.Creature, null);
        MachineRules.RefreshCapacity(Owner);
    }
}

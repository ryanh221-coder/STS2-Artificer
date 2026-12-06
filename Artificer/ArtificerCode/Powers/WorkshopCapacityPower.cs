using Artificer.ArtificerCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace Artificer.ArtificerCode.Powers;

// The underlying stack stays at one so the indicator remains present at zero free slots.
public sealed class WorkshopCapacityPower : ArtificerPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => "expanded_capacity_power.png".PowerImagePath();
    public override string CustomBigIconPath => "expanded_capacity_power.png".BigPowerImagePath();
    public override int DisplayAmount => IsMutable && Owner?.Player is Player p ? MachineRules.FreeSlots(p) : 3;

    public void Refresh() => InvokeDisplayAmountChanged();

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            if (IsMutable && Owner?.Player is Player p)
            {
                var status = new LocString("powers", "ARTIFICER-WORKSHOP_CAPACITY_POWER.status");
                status.Add("Used", MachineRules.Count(p));
                status.Add("Capacity", MachineRules.Capacity(p));
                status.Add("Free", MachineRules.FreeSlots(p));
                yield return new HoverTip(status);
            }
        }
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player.Creature == Owner) Refresh();
        return Task.CompletedTask;
    }
}

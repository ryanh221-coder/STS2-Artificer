using System;
using System.Collections.Generic;

namespace Artificer.Core;

public enum Machine { Turret, Fabricator, ShieldGenerator, Capacitor, Recycler, TeslaCoil, Amplifier, ResearchStation }
public interface ICombatEffects
{
    void DamageRandomEnemy(int amount);
    void DamageAllEnemies(int amount);
    void GainBlock(int amount);
    void GainEnergy(int amount);
    void Draw(int amount);
}

// One instance per player per combat. Game adapter owns effect execution.
public sealed class Workshop
{
    private readonly List<Machine> machines = new();
    public IReadOnlyList<Machine> Machines => machines.AsReadOnly();
    public int Components { get; private set; }
    public int Slots { get; private set; } = 3;
    public Workshop(int startingComponents = 3) { GainComponents(startingComponents); }
    public void GainComponents(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        Components = checked(Components + amount);
    }
    public void Expand() => Slots++;
    public static int Cost(Machine machine) => machine switch
    {
        Machine.Turret or Machine.Fabricator or Machine.ShieldGenerator => 3,
        Machine.Recycler => 4,
        Machine.Capacitor or Machine.TeslaCoil or Machine.Amplifier or Machine.ResearchStation => 5,
        _ => throw new ArgumentOutOfRangeException(nameof(machine))
    };
    public bool Assemble(Machine machine, int? replace = null)
    {
        int cost = Cost(machine);
        if (Components < cost) return false;
        if (replace.HasValue)
        {
            if (replace.Value < 0 || replace.Value >= machines.Count) return false;
            machines[replace.Value] = machine;
        }
        else
        {
            if (machines.Count >= Slots) return false;
            machines.Add(machine);
        }
        Components -= cost;
        return true;
    }
    public bool Recycle(int index)
    {
        if (index < 0 || index >= machines.Count) return false;
        machines.RemoveAt(index);
        GainComponents(4);
        return true;
    }
    public void ActivateAll(ICombatEffects effects)
    {
        for (int i = 0; i < machines.Count; i++) Activate(i, effects);
    }
    public bool Activate(int index, ICombatEffects effects)
    {
        if (index < 0 || index >= machines.Count) return false;
        switch (machines[index])
        {
            case Machine.Turret: effects.DamageRandomEnemy(3); break;
            case Machine.Fabricator: GainComponents(1); break;
            case Machine.ShieldGenerator: effects.GainBlock(3); break;
            case Machine.Capacitor: effects.GainEnergy(1); break;
            case Machine.Recycler: GainComponents(2); break;
            case Machine.TeslaCoil: effects.DamageAllEnemies(2); break;
            case Machine.Amplifier: Activate(index + 1, effects); break;
            case Machine.ResearchStation: effects.Draw(1); break;
        }
        return true;
    }
}

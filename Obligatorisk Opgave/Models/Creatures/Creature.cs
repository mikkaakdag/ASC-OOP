using Obligatorisk_Opgave.Models.Attacks;
using Obligatorisk_Opgave.Models.Defences;
using Obligatorisk_Opgave.Worlds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Obligatorisk_Opgave.Logging;
using Obligatorisk_Opgave.Models.Strategies;

namespace Obligatorisk_Opgave.Models.Creatures;

/// <summary>
/// Represents a creature in the world that can move, attack,
/// receive damage and interact with objects.
/// 
/// Responsibilities:
/// - Stores creature state such as position, health and equipment
/// - Uses an attack strategy to calculate attack damage
/// - Receives damage and applies defence reduction
/// - Loot items from the world with weight limitations
/// - Raises events when hit or killed (Observer pattern)
/// - Logs important actions using the logger (Singleton pattern)
/// </summary>

public abstract class Creature
{
    public string Name { get; set; }
    public int HitPoint { get; set; }
    public IAttackStrategy AttackStrategy { get; set; }

    public event Action<string>? OnHit;
    public event Action<string>? OnDeath;

    public int X { get; set; }
    public int Y { get; set; }
    public double MaxCarryWeight { get; set; }



    public List<AttackComponent> Attacks { get; set; }
    public List<DefenceItem> Defences { get; set; }

    public Creature()
    {
        Name = string.Empty;
        HitPoint = 100;

        Attacks = new List<AttackComponent>();
        Defences = new List<DefenceItem>();
        AttackStrategy = new NormalAttackStrategy();
        MaxCarryWeight = 10;
    }

    public int Hit()
    {
        int baseHit = CalculateAttack();

        return ModifyAttack(baseHit);
    }

    protected virtual int CalculateAttack()
    {
        return AttackStrategy.CalculateAttack(Attacks);
    }

    protected virtual int ModifyAttack(int baseHit)
    {
        return baseHit;
    }

    public void ReceiveHit(int hit)
    {
        int reducedHit = hit;

        foreach (DefenceItem defence in Defences)
        {
            reducedHit -= defence.ReduceHitPoint;
        }

        if (reducedHit < 0)
            reducedHit = 0;

        HitPoint -= reducedHit;

        // Observer
        OnHit?.Invoke($"{Name} received {reducedHit} damage");

        MyLogger.Instance.Log($"{Name} received {reducedHit} damage");

        if (HitPoint <= 0)
        {
            // Observer: death event
            OnDeath?.Invoke($"{Name} died");

            MyLogger.Instance.Log($"{Name} died");
        }
    }

    public void Loot(WorldObject obj)
    {
        if (!obj.Lootable)
            return;

        if (obj is AttackComponent attack)
        {
            double newWeight =
                GetTotalWeight() + attack.GetWeight();

            if (newWeight <= MaxCarryWeight)
            {
                Attacks.Add(attack);

                MyLogger.Instance.Log(
                    $"{Name} looted {attack.Name}"
                );
            }
            else
            {
                MyLogger.Instance.Log(
                    $"{Name} cannot carry {attack.Name}"
                );
            }
        }

        if (obj is DefenceItem defence)
        {
            Defences.Add(defence);
        }
    }

    public double GetTotalWeight()
    {
        double total = 0;

        foreach (var attack in Attacks)
        {
            total += attack.GetWeight();
        }

        return total;
    }

    public override string ToString()
    {
        return $"{{{nameof(Name)}={Name}, {nameof(HitPoint)}={HitPoint}}}";
    }
}

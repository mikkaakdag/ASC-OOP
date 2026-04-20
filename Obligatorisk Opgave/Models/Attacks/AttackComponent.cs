using Obligatorisk_Opgave.Worlds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorisk_Opgave.Models.Attacks;

public abstract class AttackComponent : WorldObject
{
    public double Weight { get; set; }

    protected AttackComponent()
    {
        Weight = 0;
    }

    public abstract int GetHit();

    public abstract double GetWeight();

    public static WeaponGroup operator +(
    AttackComponent a,
    AttackComponent b)
    {
        WeaponGroup group = new WeaponGroup();

        group.Add(a);
        group.Add(b);
        group.Lootable = true;

        return group;
    }
}

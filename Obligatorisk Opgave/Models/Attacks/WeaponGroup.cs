using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorisk_Opgave.Models.Attacks;

public class WeaponGroup : AttackComponent
{
    private List<AttackComponent> _weapons;

    public WeaponGroup()
    {
        _weapons = new List<AttackComponent>();
        Lootable = true;
    }

    public void Add(AttackComponent weapon)
    {
        _weapons.Add(weapon);
    }

    public void Remove(AttackComponent weapon)
    {
        _weapons.Remove(weapon);
    }

    public List<AttackComponent> GetWeapons()
    {
        return _weapons;
    }

    public override int GetHit()
    {
        int total = 0;

        foreach (var weapon in _weapons)
        {
            total += weapon.GetHit();
        }

        return total;
    }

    public override double GetWeight()
    {
        double total = 0;

        foreach (var weapon in _weapons)
        {
            total += weapon.GetWeight();
        }

        return total;
    }
}
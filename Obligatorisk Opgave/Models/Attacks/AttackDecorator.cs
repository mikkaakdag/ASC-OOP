using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorisk_Opgave.Models.Attacks;

public abstract class AttackDecorator : AttackComponent
{
    protected AttackComponent _component;

    protected AttackDecorator(AttackComponent component)
    {
        _component = component;

        Weight = component.GetWeight();
        Lootable = component.Lootable;
        Name = component.Name;
    }

    public override int GetHit()
    {
        return _component.GetHit();
    }

    public override double GetWeight()
    {
        return _component.GetWeight();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorisk_Opgave.Models.Attacks;


public class PoisonDecorator : AttackDecorator
{
    public PoisonDecorator(AttackComponent component)
        : base(component)
    {
        Name = component.Name + " (Poison)";
    }

    public override int GetHit()
    {
        return _component.GetHit() + 3;
    }
}

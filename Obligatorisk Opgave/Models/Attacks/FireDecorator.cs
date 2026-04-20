using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorisk_Opgave.Models.Attacks;


public class FireDecorator : AttackDecorator
{
    public FireDecorator(AttackComponent component)
        : base(component)
    {
        Name = component.Name + " (Fire)";
    }

    public override int GetHit()
    {
        return _component.GetHit() + 5;
    }
}
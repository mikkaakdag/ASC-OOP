using Obligatorisk_Opgave.Worlds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorisk_Opgave.Models.Attacks;

public class AttackItem : AttackComponent
{
    public int Hit { get; set; }
    public int Range { get; set; }

    public AttackItem()
    {
        Name = string.Empty;
        Hit = 0;
        Range = 0;
        Weight = 0;
    }

    public override int GetHit()
    {
        return Hit;
    }

    public override double GetWeight()
    {
        return Weight;
    }

    public override string ToString()
    {
        return $"{{{nameof(Name)}={Name}, Hit={Hit}, Weight={Weight}}}";
    }
}

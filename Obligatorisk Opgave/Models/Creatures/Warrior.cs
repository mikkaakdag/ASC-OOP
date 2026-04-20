using Obligatorisk_Opgave.Models.Attacks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorisk_Opgave.Models.Creatures;

public class Warrior : Creature
{
    protected override int ModifyAttack(int baseHit)
    { 
        return baseHit + 2;
    }
}

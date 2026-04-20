using Obligatorisk_Opgave.Models.Attacks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorisk_Opgave.Models.Strategies;

public class RandomAttackStrategy : IAttackStrategy
{

    public int CalculateAttack(List<AttackComponent> attacks)
    {
        int total = 0;

        foreach (var attack in attacks)
        {
            total += attack.GetHit();
        }

        return total;
    }
}

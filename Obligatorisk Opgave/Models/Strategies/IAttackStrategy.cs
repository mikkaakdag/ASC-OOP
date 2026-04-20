using Obligatorisk_Opgave.Models.Attacks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorisk_Opgave.Models.Strategies;

public interface IAttackStrategy
{
    int CalculateAttack(List<AttackComponent> attacks);
}

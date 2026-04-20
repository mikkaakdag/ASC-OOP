using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorisk_Opgave.Worlds;

/// <summary>
/// Represents an object placed in the world.
/// A WorldObject has a position (X,Y) and can optionally be
/// lootable and removable when a creature interacts with it.
/// Base class for items such as weapons and defence items.
/// </summary>

public class WorldObject
{
    public string Name { get; set; }
    public bool Lootable { get; set; }
    public bool Removeable { get; set; }
    public int X { get; set; }
    public int Y { get; set; }

    public WorldObject()
    {
        Name = string.Empty;
        Lootable = false;
        Removeable = false;
        X = 0;
        Y = 0;  
    }

    public override string ToString()
    {
        return $"{{{nameof(Name)}={Name}, {nameof(Lootable)}={Lootable.ToString()}, {nameof(Removeable)}={Removeable.ToString()}}}";
    }
}

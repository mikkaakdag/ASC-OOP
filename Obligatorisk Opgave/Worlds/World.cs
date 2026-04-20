using Obligatorisk_Opgave.Models.Creatures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Obligatorisk_Opgave.Config;

namespace Obligatorisk_Opgave.Worlds;

/// <summary>
/// Represents the game world that contains creatures and world objects.
/// The world manages positions, movement and interactions between creatures
/// and objects such as looting and combat.
/// 
/// Responsibilities:
/// - Stores all creatures and world objects
/// - Handles movement within world boundaries
/// - Allows creatures to loot objects
/// - Detects encounters between creatures and triggers attacks
/// </summary>

public class World
{
    public int MaxX { get; set; }
    public int MaxY { get; set; }

    private List<WorldObject> _worldObjects;
    private List<Creature> _creatures;

    public World(int maxX, int maxY)
    {
        MaxX = maxX;
        MaxY = maxY;

        _worldObjects = new List<WorldObject>();
        _creatures = new List<Creature>();
    }

    public void AddCreature(Creature creature)
    {
        _creatures.Add(creature);
    }

    public void AddWorldObject(WorldObject obj)
    {
        _worldObjects.Add(obj);
    }

    public WorldObject? FindObjectAt(int x, int y)
    {
        return _worldObjects
            .FirstOrDefault(o => o.X == x && o.Y == y);
    }

    public Creature? FindCreatureAt(int x, int y, Creature? exclude = null)
    {
        return _creatures
            .FirstOrDefault(c =>
                c.X == x &&
                c.Y == y &&
                c != exclude);
    }

    public void MoveCreature(Creature creature, int newX, int newY)
    {
        // Grænse check
        if (newX < 0 || newX >= MaxX ||
            newY < 0 || newY >= MaxY)
            return;

        creature.X = newX;
        creature.Y = newY;

        // Checker for world object
        WorldObject? obj =
            FindObjectAt(newX, newY);

        if (obj != null)
        {
            creature.Loot(obj);

            if (obj.Removeable)
            {
                _worldObjects.Remove(obj);
            }
        }

        // Checker for creature også attack
        Creature? other = FindCreatureAt(newX, newY, creature);
        if (other != null &&
            other != creature)
        {
            int damage = creature.Hit();

            other.ReceiveHit(damage);
        }
    }
}

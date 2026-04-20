using System.Diagnostics;
using Obligatorisk_Opgave.Logging;
using Obligatorisk_Opgave.Models.Attacks;
using Obligatorisk_Opgave.Models.Creatures;
using Obligatorisk_Opgave.Models.Defences;
using Obligatorisk_Opgave.Worlds;

// Enable logger output
MyLogger.Instance.AddListener(
    new ConsoleTraceListener());

Console.WriteLine("=== FULL FRAMEWORK TEST ===");

// Create world
World world = new World(10, 10);

//
// Create weapons
//

AttackItem sword = new AttackItem
{
    Name = "Sword",
    Hit = 10,
    Weight = 5,
    Lootable = true,
    Removeable = true,
    X = 2,
    Y = 2
};

AttackItem axe = new AttackItem
{
    Name = "Axe",
    Hit = 8,
    Weight = 4,
    Lootable = true,
    Removeable = true,
    X = 3,
    Y = 2
};

//
// Create defence item
//

DefenceItem shield = new DefenceItem
{
    Name = "Shield",
    ReduceHitPoint = 5,
    Lootable = true,
    Removeable = true,
    X = 1,
    Y = 2
};

//
// Decorate sword
//

AttackComponent fireSword =
    new FireDecorator(sword);

AttackComponent poisonFireSword =
    new PoisonDecorator(fireSword);

//
// Operator + test (Composite)
//

Console.WriteLine("\n--- Operator + Test ---");

WeaponGroup weaponGroup =
    poisonFireSword + axe;

Console.WriteLine(
    "WeaponGroup created using operator +");

Console.WriteLine(
    $"Total weapon damage: {weaponGroup.GetHit()}");

Console.WriteLine(
    $"Total weapon weight: {weaponGroup.GetWeight()}");

//
// Add objects to world
//

world.AddWorldObject(shield);
world.AddWorldObject(sword);
world.AddWorldObject(axe);

//
// Create creatures
//

Warrior hero = new Warrior
{
    Name = "Hero",
    X = 0,
    Y = 0
};

Warrior monster = new Warrior
{
    Name = "Monster",
    X = 5,
    Y = 2
};

//
// Give monster weapon
//

AttackItem claws = new AttackItem
{
    Name = "Claws",
    Hit = 10,
    Weight = 1
};

monster.Attacks.Add(claws);

//
// Subscribe to events
//

hero.OnHit += msg =>
    Console.WriteLine("EVENT: " + msg);

hero.OnDeath += msg =>
    Console.WriteLine("EVENT: " + msg);

monster.OnHit += msg =>
    Console.WriteLine("EVENT: " + msg);

monster.OnDeath += msg =>
    Console.WriteLine("EVENT: " + msg);

//
// Add creatures to world
//

world.AddCreature(hero);
world.AddCreature(monster);

//
// Show start status
//

Console.WriteLine("\n--- Start ---");

Console.WriteLine(
    $"Hero position: ({hero.X},{hero.Y})");

Console.WriteLine(
    $"Monster HP: {monster.HitPoint}");

//
// Hero loots shield
//

Console.WriteLine("\nHero moves to (1,2) to loot shield");

world.MoveCreature(hero, 1, 2);

Console.WriteLine(
    $"Hero defence items: {hero.Defences.Count}");

//
// Hero loots sword
//

Console.WriteLine("\nHero moves to (2,2)");

world.MoveCreature(hero, 2, 2);

Console.WriteLine(
    $"Hero weapons after loot: {hero.Attacks.Count}");

//
// Hero loots axe
//

Console.WriteLine("\nHero moves to (3,2)");

world.MoveCreature(hero, 3, 2);

Console.WriteLine(
    $"Hero weapons after second loot: {hero.Attacks.Count}");

//
// Replace with weapon group
//

hero.Attacks.Clear();
hero.Attacks.Add(weaponGroup);

Console.WriteLine(
    "\nHero now uses weapon group.");

//
// Combat test
//

Console.WriteLine("\n--- Combat begins ---");

while (monster.HitPoint > 0)
{
    world.MoveCreature(hero, 5, 2);

    Console.WriteLine(
        $"Monster HP: {monster.HitPoint}");
}

//
// Defence test (monster attacks hero)
//

Console.WriteLine("\n--- Defence Test ---");

Console.WriteLine(
    $"Hero HP before attack: {hero.HitPoint}");

world.MoveCreature(monster, hero.X, hero.Y);

Console.WriteLine(
    $"Hero HP after attack: {hero.HitPoint}");

Console.WriteLine("\n=== TEST COMPLETE ===");
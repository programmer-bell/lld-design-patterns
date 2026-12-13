Console.WriteLine("Enemy spawning - manual copying");

var goblinTemplate = new Enemy
{
    Name = "Goblin",
    Health = 80,
    Damage = 12,
    Loot = new List<string> { "Copper coin", "Health potion" }
};

var spawnOne = Copy(goblinTemplate);
spawnOne.Location = "West gate";

var spawnTwo = Copy(goblinTemplate);
spawnTwo.Location = "East gate";
spawnTwo.Loot.Add("Rare key");

Console.WriteLine($"template: {Describe(goblinTemplate)}");
Console.WriteLine($"spawn 1:  {Describe(spawnOne)}");
Console.WriteLine($"spawn 2:  {Describe(spawnTwo)}");

// CHANGE REQUEST:
// Add a boss variant with the boss name and equipment while keeping every loot,
// health, damage, and location rule in one place. This currently requires another
// object constructor or copy block in the spawner, and every future field added to
// Enemy must be copied manually. A forgotten reference copy or property assignment
// can create spawns that share mutable loot or use stale stats.

static Enemy Copy(Enemy source)
{
    return new Enemy
    {
        Name = source.Name,
        Health = source.Health,
        Damage = source.Damage,
        Location = source.Location,
        Loot = source.Loot
    };
}

static string Describe(Enemy enemy)
{
    return $"{enemy.Name} ({enemy.Health} HP, {enemy.Damage} damage) at " +
           $"{enemy.Location}; loot: {string.Join(", ", enemy.Loot)}";
}

sealed class Enemy
{
    public required string Name { get; init; }
    public required int Health { get; init; }
    public required int Damage { get; init; }
    public string Location { get; set; } = "Spawner";
    public required List<string> Loot { get; set; }
}

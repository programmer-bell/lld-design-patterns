Console.WriteLine("1. Shallow copy");
var shallowTemplate = new ShallowEnemy("Goblin", 80, 12, new[] { "Copper coin", "Health potion" });
var shallowOne = shallowTemplate.Clone();
var shallowTwo = shallowTemplate.Clone();
shallowOne.Location = "West gate";
shallowTwo.Location = "East gate";
shallowTwo.Loot.Add("Rare key");

Console.WriteLine($"template: {shallowTemplate}");
Console.WriteLine($"spawn 1:  {shallowOne}");
Console.WriteLine($"spawn 2:  {shallowTwo}");
Console.WriteLine($"loot shared: {ReferenceEquals(shallowTemplate.Loot, shallowOne.Loot)}");

Console.WriteLine();
Console.WriteLine("2. Deep copy");
var deepTemplate = new DeepEnemy("Goblin", 80, 12, new[] { "Copper coin", "Health potion" });
var deepOne = deepTemplate.Clone();
var deepTwo = deepTemplate.Clone();
deepOne.Location = "West gate";
deepTwo.Location = "East gate";
deepTwo.Loot.Add("Rare key");

Console.WriteLine($"template: {deepTemplate}");
Console.WriteLine($"spawn 1:  {deepOne}");
Console.WriteLine($"spawn 2:  {deepTwo}");
Console.WriteLine($"loot shared: {ReferenceEquals(deepTemplate.Loot, deepOne.Loot)}");

Console.WriteLine();
Console.WriteLine("3. Prototype registry");
var registry = new EnemyPrototypeRegistry();
registry.Register("goblin", new DeepEnemy("Goblin", 80, 12, new[] { "Copper coin", "Health potion" }));
registry.Register("boss", new DeepEnemy("Dark Warden", 500, 45, new[] { "Warden crown", "Ancient key" }));

var registeredGoblin = registry.Create("goblin", "West gate");
var registeredBoss = registry.Create("boss", "Throne room");
registeredGoblin.Loot.Add("Rare key");

Console.WriteLine($"goblin: {registeredGoblin}");
Console.WriteLine($"boss:   {registeredBoss}");
Console.WriteLine($"registry goblin: {registry.Create("goblin", "Spawn pool")}");

// CHANGE REQUEST HANDLING:
// Add a boss by registering one configured DeepEnemy prototype. Spawn it through
// the registry without editing a constructor or copy switch. Existing spawns can
// customize location or loot on their own copy rather than changing shared state.

abstract class EnemyPrototype
{
    public string Name { get; }
    public int Health { get; }
    public int Damage { get; }
    public string Location { get; set; } = "Spawner";
    public List<string> Loot { get; }

    protected EnemyPrototype(string name, int health, int damage, IEnumerable<string> loot)
    {
        Name = name;
        Health = health;
        Damage = damage;
        Loot = loot.ToList();
    }

    public abstract EnemyPrototype Clone();

    public override string ToString()
    {
        return $"{Name} ({Health} HP, {Damage} damage) at {Location}; " +
               $"loot: {string.Join(", ", Loot)}";
    }
}

// --- Shallow copy ---
// Copies the object but leaves reference-typed fields pointing to the original objects.
sealed class ShallowEnemy : EnemyPrototype
{
    public ShallowEnemy(string name, int health, int damage, IEnumerable<string> loot)
        : base(name, health, damage, loot)
    {
    }

    private ShallowEnemy(ShallowEnemy source)
        : base(source.Name, source.Health, source.Damage, source.Loot)
    {
        Location = source.Location;
    }

    public override EnemyPrototype Clone() => (ShallowEnemy)MemberwiseClone();
}

// --- Deep copy ---
// Copies both the enemy shell and its reference-typed mutable loot list.
sealed class DeepEnemy : EnemyPrototype
{
    public DeepEnemy(string name, int health, int damage, IEnumerable<string> loot)
        : base(name, health, damage, loot)
    {
    }

    private DeepEnemy(DeepEnemy source)
        : base(source.Name, source.Health, source.Damage, source.Loot)
    {
        Location = source.Location;
    }

    public override EnemyPrototype Clone() => new DeepEnemy(this);
}

// --- Prototype registry ---
// The registry stores configured templates and returns independent copies by key.
sealed class EnemyPrototypeRegistry
{
    private readonly Dictionary<string, EnemyPrototype> _templates =
        new(StringComparer.OrdinalIgnoreCase);

    public void Register(string key, EnemyPrototype prototype)
    {
        _templates[key] = prototype;
    }

    public DeepEnemy Create(string key, string location)
    {
        if (!_templates.TryGetValue(key, out var prototype))
        {
            throw new ArgumentException($"Unknown enemy prototype: {key}");
        }

        var clone = (DeepEnemy)prototype.Clone();
        clone.Location = location;
        return clone;
    }
}

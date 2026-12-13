Console.WriteLine("1. Classic Abstract Factory");
Render(new WindowsUiFactory());
Render(new LinuxUiFactory());

Console.WriteLine();
Console.WriteLine("2. Factory selected by configuration");
foreach (var platform in new[] { "windows", "linux", "unknown" })
{
    try
    {
        var factory = ConfiguredUiFactory.Create(platform);
        Render(factory);
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine(exception.Message);
    }
}

// CHANGE REQUEST HANDLING:
// Add macOS by creating one MacUiFactory that implements IUiFactory and one set of
// platform controls. The dialog loop needs no platform-specific class names. Configuration
// selection gains one explicit platform case, while unknown values fail before rendering.

static void Render(IUiFactory factory)
{
    Console.WriteLine($"{factory.Platform} dialog:");
    Console.WriteLine($"  {factory.CreateButton().Render()}");
    Console.WriteLine($"  {factory.CreateTextBox().Render()}");
    Console.WriteLine($"  {factory.CreateCheckBox().Render()}");
}

interface IButton
{
    string Render();
}

interface ITextBox
{
    string Render();
}

interface ICheckBox
{
    string Render();
}

interface IUiFactory
{
    string Platform { get; }
    IButton CreateButton();
    ITextBox CreateTextBox();
    ICheckBox CreateCheckBox();
}

sealed class WindowsButton : IButton
{
    public string Render() => "[Windows: rectangular button]";
}

sealed class WindowsTextBox : ITextBox
{
    public string Render() => "[Windows: bordered text box]";
}

sealed class WindowsCheckBox : ICheckBox
{
    public string Render() => "[Windows: square checkbox]";
}

sealed class LinuxButton : IButton
{
    public string Render() => "[Linux: flat button]";
}

sealed class LinuxTextBox : ITextBox
{
    public string Render() => "[Linux: inset text box]";
}

sealed class LinuxCheckBox : ICheckBox
{
    public string Render() => "[Linux: rounded checkbox]";
}

// --- Classic Abstract Factory ---
// One factory creates a complete family so the application cannot mix platform styles.
sealed class WindowsUiFactory : IUiFactory
{
    public string Platform => "Windows";
    public IButton CreateButton() => new WindowsButton();
    public ITextBox CreateTextBox() => new WindowsTextBox();
    public ICheckBox CreateCheckBox() => new WindowsCheckBox();
}

sealed class LinuxUiFactory : IUiFactory
{
    public string Platform => "Linux";
    public IButton CreateButton() => new LinuxButton();
    public ITextBox CreateTextBox() => new LinuxTextBox();
    public ICheckBox CreateCheckBox() => new LinuxCheckBox();
}

// --- Factory selected by configuration ---
// Configuration is converted once to a factory; the rest of rendering uses IUiFactory.
static class ConfiguredUiFactory
{
    public static IUiFactory Create(string platform) =>
        platform.Trim().ToLowerInvariant() switch
        {
            "windows" => new WindowsUiFactory(),
            "linux" => new LinuxUiFactory(),
            _ => throw new ArgumentException($"Unsupported UI platform: {platform}")
        };
}

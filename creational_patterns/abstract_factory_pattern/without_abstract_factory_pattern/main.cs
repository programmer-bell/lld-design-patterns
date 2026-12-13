Console.WriteLine("Cross-platform UI kit - manually mixed controls");

RenderWindowsDialog();
RenderLinuxDialog();

static void RenderWindowsDialog()
{
    Console.WriteLine("Windows dialog:");
    Console.WriteLine(new WindowsButton().Render());
    Console.WriteLine(new WindowsTextBox().Render());
    Console.WriteLine(new WindowsCheckBox().Render());
}

static void RenderLinuxDialog()
{
    Console.WriteLine("Linux dialog:");
    Console.WriteLine(new LinuxButton().Render());
    Console.WriteLine(new LinuxTextBox().Render());
    Console.WriteLine(new LinuxCheckBox().Render());
}

// CHANGE REQUEST:
// Add macOS controls. This requires editing every dialog constructor and adding a
// macOS branch or separate render method for every control family. A developer can
// accidentally mix a Windows button with a Linux text box, producing an inconsistent
// visual design. The application must know concrete platform classes in multiple places.

sealed class WindowsButton
{
    public string Render() => "[Windows: rectangular button]";
}

sealed class WindowsTextBox
{
    public string Render() => "[Windows: bordered text box]";
}

sealed class WindowsCheckBox
{
    public string Render() => "[Windows: square checkbox]";
}

sealed class LinuxButton
{
    public string Render() => "[Linux: flat button]";
}

sealed class LinuxTextBox
{
    public string Render() => "[Linux: inset text box]";
}

sealed class LinuxCheckBox
{
    public string Render() => "[Linux: rounded checkbox]";
}

Console.WriteLine("1. Basic Bridge");
var tvRemote = new BasicRemote(new TvDevice());
tvRemote.TogglePower();
tvRemote.VolumeUp();
tvRemote.VolumeDown();

var radioRemote = new BasicRemote(new RadioDevice());
radioRemote.TogglePower();
radioRemote.VolumeUp();

Console.WriteLine();
Console.WriteLine("2. Refined Abstraction");
var advancedTv = new AdvancedRemote(new TvDevice());
advancedTv.TogglePower();
advancedTv.SetChannel(14);
advancedTv.Mute();
advancedTv.VolumeUp();

// CHANGE REQUEST HANDLING:
// A new remote feature belongs in Remote or AdvancedRemote, not in TvDevice or
// RadioDevice. A new device implements IDevice and works with existing remotes.
// Both remote and device hierarchies can grow independently.

interface IDevice
{
    bool IsOn { get; }
    int Volume { get; }
    int Channel { get; }
    void TogglePower();
    void SetVolume(int volume);
    void SetChannel(int channel);
}

sealed class TvDevice : IDevice
{
    public bool IsOn { get; private set; }
    public int Volume { get; private set; } = 10;
    public int Channel { get; private set; } = 1;

    public void TogglePower()
    {
        IsOn = !IsOn;
        Console.WriteLine(IsOn ? "TV: on" : "TV: off");
    }

    public void SetVolume(int volume)
    {
        Volume = Math.Clamp(volume, 0, 100);
        Console.WriteLine($"TV volume: {Volume}");
    }

    public void SetChannel(int channel)
    {
        Channel = Math.Max(1, channel);
        Console.WriteLine($"TV channel: {Channel}");
    }
}

sealed class RadioDevice : IDevice
{
    public bool IsOn { get; private set; }
    public int Volume { get; private set; } = 20;
    public int Channel { get; private set; } = 88;

    public void TogglePower()
    {
        IsOn = !IsOn;
        Console.WriteLine(IsOn ? "Radio: on" : "Radio: off");
    }

    public void SetVolume(int volume)
    {
        Volume = Math.Clamp(volume, 0, 100);
        Console.WriteLine($"Radio volume: {Volume}");
    }

    public void SetChannel(int channel)
    {
        Channel = Math.Max(88, channel);
        Console.WriteLine($"Radio frequency: {Channel}");
    }
}

// --- Basic Bridge ---
// Remote abstraction holds a device implementation and delegates all platform operations.
class BasicRemote
{
    protected IDevice Device { get; }

    public BasicRemote(IDevice device)
    {
        Device = device;
    }

    public virtual void TogglePower()
    {
        Device.TogglePower();
    }

    public virtual void VolumeUp()
    {
        Device.SetVolume(Device.Volume + 1);
    }

    public virtual void VolumeDown()
    {
        Device.SetVolume(Device.Volume - 1);
    }
}

// --- Refined Abstraction ---
// The advanced remote adds features while remaining independent of concrete devices.
sealed class AdvancedRemote : BasicRemote
{
    private int _volumeBeforeMute;

    public AdvancedRemote(IDevice device) : base(device)
    {
    }

    public void Mute()
    {
        _volumeBeforeMute = Device.Volume;
        Device.SetVolume(0);
    }

    public void SetChannel(int channel)
    {
        Device.SetChannel(channel);
    }

    public override void VolumeUp()
    {
        base.VolumeUp();
        _volumeBeforeMute = Device.Volume;
    }
}

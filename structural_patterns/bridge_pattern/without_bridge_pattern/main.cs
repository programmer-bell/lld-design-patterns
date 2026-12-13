Console.WriteLine("Remote controls - coupled implementations");

var tvRemote = new TvRemote();
tvRemote.TogglePower();
tvRemote.VolumeUp();
tvRemote.ChannelUp();

var radioRemote = new RadioRemote();
radioRemote.TogglePower();
radioRemote.VolumeDown();

// CHANGE REQUEST:
// Add mute and jump-to-channel operations. That requires editing separate TV and
// radio remote classes or duplicating common remote logic. Adding a new device
// also requires a full remote implementation for every feature, creating an
// abstraction/device matrix that grows with each side.

sealed class TvRemote
{
    private readonly TvDevice _device = new();

    public void TogglePower()
    {
        Console.WriteLine(_device.IsOn ? "TV: turning off" : "TV: turning on");
        _device.TogglePower();
    }

    public void VolumeUp()
    {
        _device.SetVolume(_device.Volume + 1);
    }

    public void ChannelUp()
    {
        _device.SetChannel(_device.Channel + 1);
    }
}

sealed class RadioRemote
{
    private readonly RadioDevice _device = new();

    public void TogglePower()
    {
        Console.WriteLine(_device.IsOn ? "Radio: turning off" : "Radio: turning on");
        _device.TogglePower();
    }

    public void VolumeDown()
    {
        _device.SetVolume(_device.Volume - 1);
    }
}

sealed class TvDevice
{
    public bool IsOn { get; private set; }
    public int Volume { get; private set; } = 10;
    public int Channel { get; private set; } = 1;

    public void TogglePower() => IsOn = !IsOn;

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

sealed class RadioDevice
{
    public bool IsOn { get; private set; }
    public int Volume { get; private set; } = 20;

    public void TogglePower() => IsOn = !IsOn;

    public void SetVolume(int volume)
    {
        Volume = Math.Clamp(volume, 0, 100);
        Console.WriteLine($"Radio volume: {Volume}");
    }
}

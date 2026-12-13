var playlist = new Playlist();
playlist.Add("Imagine");
playlist.Add("Stay");
playlist.Add("Yellow");

Console.WriteLine("1. Custom iterator");
var iterator = playlist.CreateIterator();
while (iterator.MoveNext())
{
    Console.WriteLine(iterator.Current);
}

Console.WriteLine();
Console.WriteLine("2. IEnumerable<T> with yield");
foreach (var song in playlist)
{
    Console.WriteLine(song);
}

Console.WriteLine();
Console.WriteLine("3. Multiple traversals");
Console.WriteLine("Reverse:");
foreach (var song in playlist.Reverse())
{
    Console.WriteLine(song);
}
Console.WriteLine("Starts with Y:");
foreach (var song in playlist.Where(song => song.StartsWith('Y')))
{
    Console.WriteLine(song);
}

interface IPlaylistIterator
{
    bool MoveNext();
    string Current { get; }
}

sealed class CustomPlaylistIterator : IPlaylistIterator
{
    private readonly IReadOnlyList<string> _songs;
    private int _index = -1;

    public CustomPlaylistIterator(IReadOnlyList<string> songs)
    {
        _songs = songs;
    }

    public string Current => _songs[_index];

    public bool MoveNext()
    {
        _index++;
        return _index < _songs.Count;
    }
}

sealed class Playlist : IEnumerable<string>
{
    private readonly List<string> _songs = new();

    public void Add(string song) => _songs.Add(song);

    public IPlaylistIterator CreateIterator() =>
        new CustomPlaylistIterator(_songs);

    public IEnumerator<string> GetEnumerator()
    {
        foreach (var song in _songs)
        {
            yield return song;
        }
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() =>
        GetEnumerator();

    public IEnumerable<string> Reverse()
    {
        for (var index = _songs.Count - 1; index >= 0; index--)
        {
            yield return _songs[index];
        }
    }
}

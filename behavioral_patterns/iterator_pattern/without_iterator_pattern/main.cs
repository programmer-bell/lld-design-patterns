var playlist = new Playlist();
playlist.Add("Imagine");
playlist.Add("Stay");
playlist.Add("Yellow");

Console.WriteLine("Playlist - manual traversal");
for (var index = 0; index < playlist.Count; index++)
{
    Console.WriteLine(playlist[index]);
}

Console.WriteLine("Backward:");
for (var index = playlist.Count - 1; index >= 0; index--)
{
    Console.WriteLine(playlist[index]);
}

// CHANGE REQUEST:
// Add filtered and reverse traversal without exposing the storage index or copying
// loops into every caller. A new traversal must know internal bounds and can mutate
// the storage while another loop is in progress.

sealed class Playlist
{
    private readonly List<string> _songs = new();
    public int Count => _songs.Count;
    public string this[int index] => _songs[index];
    public void Add(string song) => _songs.Add(song);
}

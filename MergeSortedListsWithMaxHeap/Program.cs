var tests = new[]
      {
            [
                [1, 7, 3],
                [2, 1, 6, 7, 9],
                [3, 9, 5]
            ],
            new int[][]
            {
                [4, 1, 7],
                [2, 1],
                [5]
            }
        };

foreach (var playlists in tests)
{
    var result = PlaylistMerger.MergePlaylists(playlists);
    Console.WriteLine("Input:");
    
    foreach (var list in playlists)
        Console.WriteLine("  [" + string.Join(",", list) + "]");
    Console.WriteLine("Output: [" + string.Join(",", result) + "]");
    Console.WriteLine();
}

public class PlaylistMerger
{
    public static int[] MergePlaylists(int[][] playlists)
    {
        var result = new List<int>();

        // Max-heap: (rank, playlistIndex, songIndex)
        var pq = new PriorityQueue<(int song, int playlistIdx, int songIdx), int>(
            Comparer<int>.Create((a, b) => b.CompareTo(a))); // max-heap by rank

        // Initialize: add first song from each non-empty playlist
        for (int i = 0; i < playlists.Length; i++)
        {
            if (playlists[i].Length > 0)
            {
                pq.Enqueue((playlists[i][0], i, 0), 0); // rank 0 = highest
            }
        }

        while (pq.Count > 0)
        {
            var (song, playlistIdx, songIdx) = pq.Dequeue();
            result.Add(song);

            // Add next song from the same playlist (lower rank)
            if (songIdx + 1 < playlists[playlistIdx].Length)
            {
                int nextSong = playlists[playlistIdx][songIdx + 1];
                pq.Enqueue((nextSong, playlistIdx, songIdx + 1), songIdx + 1);
            }
        }

        return result.ToArray();
    }
}
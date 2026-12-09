using System.Text;

namespace Advent;

public class Day01
{
    public static async Task<long> SolvePart1(string inputFilePath)
    {
        var counts = await GetCounts(inputFilePath);

        var result = counts.OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate(1L, (product, next) =>
            {
                var value = long.Parse(next);
                return product * value;
            });

        return result;
    }

    public static async Task<long> SolvePart2(string inputFilePath)
    {
        var counts = await GetCounts(inputFilePath);

        var result = counts.OrderBy(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate(1L, (product, next) =>
            {
                var value = long.Parse(next);
                return product * value;
            });

        return result;
    }

    private static async Task<Dictionary<string, long>> GetCounts(string inputFilePath)
    {
        Dictionary<string, long> counts = [];

        int bufferSize = 128;
        using FileStream stream = new(inputFilePath, FileMode.Open);
        using StreamReader reader = new(stream, Encoding.UTF8, true, bufferSize);

        string? line;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            if (counts.TryGetValue(line, out long count))
            {
                counts[line] = count + 1;
            }
            else
            {
                counts[line] = 1;
            }
        }

        return counts;
    }
}

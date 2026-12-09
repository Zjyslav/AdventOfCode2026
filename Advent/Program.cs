using Advent;

string? day = args.FirstOrDefault();

if (string.IsNullOrWhiteSpace(day))
{
    Console.Write("Day number: ");
    day = Console.ReadLine();
}

var result = day switch
{
    "01-1" => await Day01.SolvePart1(@"Inputs/day01.txt"),
    "01-2" => await Day01.SolvePart2(@"Inputs/day01.txt"),
    _ => throw new InvalidOperationException($"{day} is not a valid day number.")
};

Console.WriteLine($"Result: {result}");
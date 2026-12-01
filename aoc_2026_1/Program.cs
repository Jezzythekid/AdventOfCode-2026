Console.WriteLine("Hello, World!");

Dictionary<int, int> dict = [];

try
{
    using StreamReader sr = new StreamReader("input.txt");
    while (sr.ReadLine() is { } line)
    {
        var item = int.Parse(line);
        if (!dict.TryAdd(item, 1))
            dict[item]++;
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

var list = dict.ToList();
list.Sort((pair1, pair2) => pair2.Value.CompareTo(pair1.Value));

foreach (var item in list)
{
    Console.WriteLine($"{item.Key}: {item.Value}");
}


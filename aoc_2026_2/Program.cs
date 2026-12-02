namespace aoc_2026_2;

class Waypoints(char initialPosition)
{
    private readonly List<char> _waypoints = ['r','o','y','g','b','v'];

    public char CurrentPosition { get; private set; } = initialPosition;

    public int Traverse(char Destination)
    {
        // calculate current index + 1
        var currentIdx = (_waypoints.IndexOf(CurrentPosition) + 1) % 6;
        CurrentPosition = _waypoints[currentIdx];
        var distanceTravelled = 1;

        while (_waypoints[currentIdx] != Destination)
        {
            // move along waypoint by one, moving to 0 when the end is reached
            currentIdx = (currentIdx + 1) % 6;
            CurrentPosition = _waypoints[currentIdx];
            
            // update distance traveled.
            distanceTravelled++;
        }
        
        return distanceTravelled;
    }
    
}

class Program
{
    public static int ReadFileReordered(char allowed_waypoint, StreamReader sr, Waypoints waypoints)
    {
        // reset stream
        sr.BaseStream.Position = 0;
        sr.DiscardBufferedData();
        
        var character = sr.Read();
        var total_distance = 0;
        
        while (character != -1)
        {
            var nextWaypoint = (char)character;

            if (nextWaypoint == allowed_waypoint)
            {
                var distanceTravelled = waypoints.Traverse(nextWaypoint);
                total_distance += distanceTravelled;
                
                Console.WriteLine($"travelling to {nextWaypoint}, distance travelled: {distanceTravelled} | total: {total_distance}");
            }
            
            // read next character
            character = sr.Read();
        }

        return total_distance;
    }

    static void Main(string[] args)
    {
        var fileName = "input.txt";
        
        // initialize Waypoints with initial waypoint red
        var waypoints = new Waypoints('r');
        
        // open file
        using StreamReader sr = new StreamReader(fileName);

        var total_distance = 0;
        var character = sr.Read();
        
        // Traverse waypoints
        while (character != -1)
        {
            var nextWaypoint = (char)character;
            var distance_travelled = waypoints.Traverse(nextWaypoint);
            total_distance +=  distance_travelled;
            
            // read next char
            character = sr.Read();
            
            Console.WriteLine($"distance travelled: {distance_travelled} | total: {total_distance}");
        }
        
        // part two
        Console.WriteLine("\n part two \n");

        // reset Waypoints class
        waypoints.Traverse('r');
        
        // reset total_distance
        total_distance = 0;

        // order of r, v, b, g, y, o
        total_distance += ReadFileReordered('r', sr, waypoints);
        total_distance += ReadFileReordered('v', sr, waypoints);
        total_distance += ReadFileReordered('b', sr, waypoints);
        total_distance += ReadFileReordered('g', sr, waypoints);
        total_distance += ReadFileReordered('y', sr, waypoints);
        total_distance += ReadFileReordered('o', sr, waypoints);
        
        Console.WriteLine($"Total distance: {total_distance}");
        
        Console.WriteLine("Hello, World!");
    }
}
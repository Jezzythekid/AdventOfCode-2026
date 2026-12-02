namespace aoc_2026_2;

// 2368 too low
// 3552 too low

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
    
    
    static void Main(string[] args)
    {
        // initialize Waypoints with initial waypoint red
        var waypoints = new Waypoints('r');
        
        // open file
        using StreamReader sr = new StreamReader("input.txt");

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
        
        // update total_distance
        
        Console.WriteLine("Hello, World!");
    }
}
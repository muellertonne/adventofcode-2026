using System;

namespace Program;

class Program
{
    static void Main()
    {
        List<string> input = File.ReadAllLines("input.txt").ToList();
        Dictionary<int, List<int>> connections = new();

        foreach (string line in input)
        {
            string[] split = line.Split('-');
            
            int key = int.Parse(split[0]);
            List<int> value = new();
            
            foreach (string item in split[1].Split(','))
                value.Add(int.Parse(item));
            
            connections.Add(key, value);
        }

        
        // make a list of all lamps and calculate the grid size
        HashSet<int> lamps = new();

        foreach (int key in connections.Keys)
            lamps.Add(key);
        
        foreach (List<int> value in connections.Values)
            foreach (int val in value)
                lamps.Add(val);
        
        int gridSize = (int)Math.Sqrt(lamps.Count);
        
        
        // calculate corners
        List<int> corners = new();

        foreach (int lamp in lamps)
        {
            int neighbours = GetNeighbours(connections, lamp).Count;
            
            if (neighbours == 2)
                corners.Add(lamp);
        }



        // black magic
        int distance = gridSize - 1; // how far the middle point has to be away from the corner
        
        IEnumerator<(int lamp, int distance)> corner1 = Bfs(connections, corners[0]);
        IEnumerator<(int lamp, int distance)> corner2 = Bfs(connections, corners[1]);
        IEnumerator<(int lamp, int distance)> corner3 = Bfs(connections, corners[2]);
        IEnumerator<(int lamp, int distance)> corner4 = Bfs(connections, corners[3]);

        List<List<int>> foundLampsAtDistance = new()
        {
            new(),
            new(), 
            new(), 
            new()
        };

        List<bool> pastDistance = new() {false, false, false, false};
        
        // do one step in bfs function, yield return current status, check if distance is the calculated one,
        // if yes add the lamp to the list, else do next step, if all are past the distance, end the loop
        while (true)
        {
            if (corner1.Current.distance == distance)
                foundLampsAtDistance[0].Add(corner1.Current.lamp);
            if (corner1.Current.distance <= distance) 
                corner1.MoveNext();
            else pastDistance[0] = true;

            
            if (corner2.Current.distance == distance)
                foundLampsAtDistance[1].Add(corner2.Current.lamp);
            if (corner2.Current.distance <= distance) 
                corner2.MoveNext();
            else pastDistance[1] = true;

            
            if (corner3.Current.distance == distance)
                foundLampsAtDistance[2].Add(corner3.Current.lamp);
            if (corner3.Current.distance <= distance) 
                corner3.MoveNext();
            else pastDistance[2] = true;
            
            
            if (corner4.Current.distance == distance)
                foundLampsAtDistance[3].Add(corner4.Current.lamp);
            if (corner4.Current.distance <= distance) 
                corner4.MoveNext();
            else pastDistance[3] = true;

            if (pastDistance[0] && pastDistance[1] && pastDistance[2] && pastDistance[3])
                break;
        }
        
        foreach (int l1 in foundLampsAtDistance[0])
            foreach (int l2 in foundLampsAtDistance[1])
                foreach (int l3 in foundLampsAtDistance[2])
                    foreach (int l4 in foundLampsAtDistance[3])
                        if (l1 == l2 && l2 == l3 && l3 == l4)
                            Console.WriteLine($"Part one:\nResult: " + l1);
        
        
        
        // part two
        
        // even more black magic
        Dictionary<int, HashSet<int>> adj = new();
        foreach (int lamp in lamps)
            adj[lamp] = new HashSet<int>();

        foreach (var entry in connections)
        {
            foreach (int val in entry.Value)
            {
                adj[entry.Key].Add(val);
                adj[val].Add(entry.Key);
            }
        }

        // a = origin corner, b = a corner at end of one side
        int a = corners[0];
        Dictionary<int, int> distA = GetDistances(adj, a);
        int b = corners.First(c => c != a && distA[c] == gridSize - 1);
        Dictionary<int, int> distB = GetDistances(adj, b);
        
        // abstract cords for every loop
        Dictionary<int, (int x, int y)> positions = new();
        foreach (int lamp in lamps)
        {
            int x = (distA[lamp] - distB[lamp] + (gridSize - 1)) / 2;
            int y = distA[lamp] - x;
            positions[lamp] = (x, y);
        }


        // pos of known lamps
        Dictionary<int, (int x, int y)> targets = new()
        {
            { 1, (47, 30) },
            { 2, (29, 59) },
            { 3, (56, 35) }
        };

        
        // #blackmagic
        foreach (bool swap in new[] { false, true })
        {
            foreach (int sx in new[] { 1, -1 })
            {
                foreach (int sy in new[] { 1, -1 })
                {
                    (int x, int y) Transform((int x, int y) pos) =>
                        swap ? (sx * pos.y, sy * pos.x) : (sx * pos.x, sy * pos.y);

                    var t1 = Transform(positions[1]);
                    int dx = targets[1].x - t1.x;
                    int dy = targets[1].y - t1.y;

                    bool ok = true;
                    foreach (int id in new[] { 2, 3 })
                    {
                        var trans = Transform(positions[id]);
                        if (trans.x + dx != targets[id].x || trans.y + dy != targets[id].y)
                        {
                            ok = false;
                            break;
                        }
                    }

                    if (ok)
                    {
                        (int x, int y) r = Transform(positions[2026]);
                        (int x, int y) result = (r.x + dx, r.y + dy);
                        
                        Console.WriteLine($"\nPart two:\nResult: {result.x},{result.y}");
                    }
                }
            }
        }
    }

    
    // bfs shit
    static IEnumerator<(int lamp, int distance)> Bfs(Dictionary<int, List<int>> connections, int startLamp)
    {
        Queue<int> queue = new();
        HashSet<int> visited = new();
        Dictionary<int, int> distances = new();
        
        queue.Enqueue(startLamp);
        visited.Add(startLamp);
        distances.Add(startLamp, 0);
        
        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            yield return (current, distances[current]);
            
            HashSet<int> neighbours = new();
            
            if (connections.ContainsKey(current))
                foreach (int neighbour in connections[current])
                    neighbours.Add(neighbour);
            
            foreach (var element in connections)
                if (element.Value.Contains(current))
                    neighbours.Add(element.Key);


            foreach (var neighbour in neighbours)
            {
                if (visited.Add(neighbour))
                {
                    queue.Enqueue(neighbour);
                    distances.Add(neighbour, distances[current] + 1);
                }
            }
        }
    }



    static List<int> GetNeighbours(Dictionary<int, List<int>> connections, int lamp)
    {
        List<int> neighbours = new();
        
        if (connections.ContainsKey(lamp))
            foreach (int n in connections[lamp])
                neighbours.Add(n);
        
        foreach (var entry in connections)
            if (entry.Value.Contains(lamp))
                if (connections.ContainsKey(lamp))
                    if (!connections[lamp].Contains(entry.Key))
                        neighbours.Add(entry.Key);
                    else ;
                else neighbours.Add(entry.Key);
        
        return neighbours;
    }



    static Dictionary<int, int> GetDistances(Dictionary<int, HashSet<int>> adj, int start)
    {
        Dictionary<int, int> dist = new() { [start] = 0 };
        Queue<int> queue = new();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            foreach (int n in adj[current])
            {
                if (!dist.ContainsKey(n))
                {
                    dist[n] = dist[current] + 1;
                    queue.Enqueue(n);
                }
            }
        }

        return dist;
    }
}
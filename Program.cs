/*
A1. A spanning tree connects each vertex of a graph by using its edges with no cycles. There is only 1 path between vertices. A min spanning tree is the tree with the smallest amount of summed edge weights.

A2. 6 towns, MST = 6 - 1 = 5. With one twon, each edge in the tree only connects to one town. V - 1 is what it takes to connect to the rest of the towns.

A3. Prim's at Ephraim (0)
Step    Towns Connected     Cheapest    Cost    Total
1       {0}                 0-1         7       7
2       {0, 1}              0-2         9       16
3       {0, 1, 2}           2-3         5       21
4       {0, 1, 2, 3}        3-4         10      31
5       {0, 1, 2, 3, 4}     1-5         20      51
Final Edges: (0, 1), (0, 2), (2, 3), (3, 4), (1, 5)
Total Cost: $51000

A4. Prim's at Gunnison (5)
Step    Towns Connected     Cheapest    Cost    Total
1       {5}                 5-1         20      20
2       {1, 5}              1-0         7       27
3       {0, 1, 5}           0-2         9       36
4       {0, 1, 2, 5}        2-3         5       41
5       {0, 1, 2, 3, 5}     3-4         10      51
The order changes because when we start at Gunnison, we get 5-1 and 5-4 available first. The total is still 51000.

A5. When we use a priority queue for a min spanning tree, becuase we are able to quickly find and retrieve the lowest cost edge. If the endpoints are already connected, Prim's alg will skip that edge. This makes it much more efficient.

A6. Ephraim (0) -> Spring City (2) -> Mt. Pleasant (3) -> Moroni (4). Cost = 9 + 5 + 10 = 24 = $24000
Direct cable cost is 12000, but primms reaches step 4 and sees spring city and mt pleasant are already connected. When we have moroni to mt pleasant it is 10000, so we save 2000 to add it going from ephraim. We use Prim's to minimize cost.
*/

/*
Prim has O(E log V) time for a connected graph where V is the vertices and E is the edges.

We only look at the neighbor once because we only enqueue edges that go to unvisited vertices. The log comes from the priority queue.
*/

using System;

public class Program
{
    static void Main()
    {
        string[] towns = { "Ephraim", "Manti", "Spring City", "Mt. Pleasant", "Moroni", "Gunnison" };
        WeightedGraph graph = new();

        graph.AddEdge(0, 1, 7);
        graph.AddEdge(0, 2, 9);
        graph.AddEdge(0, 3, 14);
        graph.AddEdge(0, 4, 12);
        graph.AddEdge(1, 4, 15);
        graph.AddEdge(1, 5, 20);
        graph.AddEdge(2, 3, 5);
        graph.AddEdge(2, 4, 13);
        graph.AddEdge(3, 4, 10);
        graph.AddEdge(4, 5, 25);

        foreach (int start in new int[] { 0, 5 })
        {
            List<MstEdge> mst = graph.Prim(start);
            int totalCost = 0;

            Console.WriteLine($"Starting at {towns[start]}");

            foreach (MstEdge edge in mst)
            {
                Console.WriteLine($"{towns[edge.From]} - {towns[edge.To]}: {edge.Weight}");
                totalCost += edge.Weight;
            }

            Console.WriteLine($"Total cost (in thousands): {totalCost}");
            Console.WriteLine($"Edges chosen: {mst.Count}");

            bool passed = totalCost == 51 && mst.Count == 5;
            Console.WriteLine(passed ? "Check passed" : "Check failed");

            graph.AddVertex(6);

            List<MstEdge> result = graph.Prim(0);
            if (result.Count < towns.Length - 1)
            {
                Console.WriteLine("The graph is not connected, so there is no spanning tree.");
            }
        }
    }
    class Edge
    {
        public int To;
        public int Weight;
        public Edge(int to, int weight)
        {
            To = to; Weight = weight;
        }
    }

    class MstEdge
    {
        public int From;
        public int To;
        public int Weight;
        public MstEdge(int from, int to, int weight)
        {
            From = from; To = to; Weight = weight;
        }
    }

    class WeightedGraph
    {
        private readonly Dictionary<int, List<Edge>> adjList = new();

        public void AddVertex(int vertex)
        {
            if (!adjList.ContainsKey(vertex))
            {
                adjList[vertex] = new List<Edge>();
            }
        }

        public void AddEdge(int vertex1, int vertex2, int weight)
        {
            AddVertex(vertex1);
            AddVertex(vertex2);

            adjList[vertex1].Add(new Edge(vertex2, weight));
            adjList[vertex2].Add(new Edge(vertex1, weight));
        }

        public void Print()
        {
            foreach (var vertex in adjList)
            {
                List<string> neighbors = new();

                foreach (Edge edge in vertex.Value)
                {
                    neighbors.Add($"{edge.To}({edge.Weight})");
                }

                Console.WriteLine($"{vertex.Key} -> {string.Join(", ", neighbors)}");
            }
        }

        public List<MstEdge> Prim(int start)
        {
            List<MstEdge> result = new();
            HashSet<int> visited = new();
            PriorityQueue<MstEdge, int> queue = new();

            if (!adjList.ContainsKey(start))
            {
                return result;
            }

            visited.Add(start);
            foreach (Edge edge in adjList[start])
            {
                queue.Enqueue(new MstEdge(start, edge.To, edge.Weight), edge.Weight);
            }

            while (queue.Count > 0)
            {
                MstEdge cheapest = queue.Dequeue();

                if (visited.Contains(cheapest.To))
                {
                    continue;
                }

                result.Add(cheapest);
                int newTown = cheapest.To;
                visited.Add(newTown);

                foreach (Edge edge in adjList[newTown])
                {
                    if (!visited.Contains(edge.To))
                    {
                        queue.Enqueue(new MstEdge(newTown, edge.To, edge.Weight), edge.Weight);
                    }
                }
            }

            return result;
        }
    }
}
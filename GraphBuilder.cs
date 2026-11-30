using static MumbaiTrainRouter.Models.StationViewModel;

namespace MumbaiTrainRouter.Controllers
{
    public class TrainGraph
    {
        public Dictionary<Node, List<Edge>> Adj { get; } = new();
        public Dictionary<string, List<Node>> NodesByStation { get; } = new(StringComparer.OrdinalIgnoreCase);
    }

    public static class GraphBuilder
    {
        // interchangePenalty = minutes charged for switching lines at a station.
        public static TrainGraph Build(NetworkData data, int interchangePenalty)
        {
            var g = new TrainGraph();

            // 1) One node per (station, line); edges between neighbours on the same line.
            foreach (var line in data.Lines)
            {
                for (int i = 0; i < line.Stations.Count; i++)
                {
                    var node = new Node(line.Stations[i], line.Name);
                    Register(g, node);

                    if (i > 0)
                    {
                        var prev = new Node(line.Stations[i - 1], line.Name);
                        g.Adj[prev].Add(new Edge(node, line.MinutesPerHop));
                        g.Adj[node].Add(new Edge(prev, line.MinutesPerHop)); // trains run both ways, undirected u->v & v->u
                    }
                }
            }

            // 2) Interchange edges: same station, different line, cost = penalty.
            foreach (var nodes in g.NodesByStation.Values)
                foreach (var a in nodes)
                    foreach (var b in nodes)
                        if (a != b) g.Adj[a].Add(new Edge(b, interchangePenalty));

            return g;
        }

        private static void Register(TrainGraph g, Node n)
        {
            g.Adj[n] = new List<Edge>();
            if (!g.NodesByStation.TryGetValue(n.Station, out var list))
                g.NodesByStation[n.Station] = list = new List<Node>();
            list.Add(n);
        }
    }
}

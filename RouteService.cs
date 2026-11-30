using static MumbaiTrainRouter.Models.StationViewModel;

namespace MumbaiTrainRouter.Controllers
{
    public class RouteService
    {
        private const int RealInterchangeMinutes = 5;   // used for the displayed time
        private readonly TrainGraph _fastest;
        private readonly TrainGraph _fewestChanges;
        private readonly Dictionary<string, int> _hopMinutes;
        private readonly List<string> _stations;

        public RouteService(NetworkData data)
        {
            // "fastest": small penalty. "fewest-changes": huge penalty, so Dijkstra
            // avoids switching lines unless there is no other way.
            _fastest = GraphBuilder.Build(data, RealInterchangeMinutes);
            _fewestChanges = GraphBuilder.Build(data, 60);
            _hopMinutes = data.Lines.ToDictionary(l => l.Name, l => l.MinutesPerHop);
            _stations = _fastest.NodesByStation.Keys.OrderBy(s => s).ToList();
        }

        public List<string> AllStations() => _stations;

        public RouteResult Find(string from, string to, string mode)
        {
            var graph = mode == "fewest-changes" ? _fewestChanges : _fastest;

            if (!graph.NodesByStation.TryGetValue(from, out var starts) || !graph.NodesByStation.ContainsKey(to))
                return new RouteResult(false, "Unknown station.", 0, 0, new(), new());

            // ---------- Dijkstra ----------
            var dist = new Dictionary<Node, int>();
            var parent = new Dictionary<Node, Node>();
            var pq = new PriorityQueue<Node, int>();

            // Multi-source start: the source station on every line it serves, cost 0.
            foreach (var s in starts) { dist[s] = 0; pq.Enqueue(s, 0); }

            Node? end = null;
            while (pq.TryDequeue(out var u, out var d))
            {
                if (d > dist[u]) continue;          // stale entry (lazy deletion, no decrease-key in .NET)
                if (string.Equals(u.Station, to, StringComparison.OrdinalIgnoreCase)) { end = u; break; }

                foreach (var e in graph.Adj[u])
                {
                    int nd = d + e.Minutes;
                    if (!dist.TryGetValue(e.To, out var old) || nd < old)
                    {
                        dist[e.To] = nd;
                        parent[e.To] = u;
                        pq.Enqueue(e.To, nd);
                    }
                }
            }

            if (end is null) return new RouteResult(false, "No route found.", 0, 0, new(), new());

            // ---------- Rebuild path from parent map ----------
            var path = new List<Node>();
            for (var cur = end; ; cur = parent[cur])
            {
                path.Add(cur);
                if (!parent.ContainsKey(cur)) break;
            }
            path.Reverse();

            return Describe(path);
        }

        // Turns the node path into minutes, interchange count and readable steps.
        private RouteResult Describe(List<Node> path)
        {
            int minutes = 0, changes = 0;
            for (int i = 1; i < path.Count; i++)
            {
                if (path[i].Line == path[i - 1].Line) minutes += _hopMinutes[path[i].Line];
                else { minutes += RealInterchangeMinutes; changes++; }
            }

            var steps = new List<string>();
            int a = 0;
            while (a < path.Count)
            {
                int b = a;
                while (b + 1 < path.Count && path[b + 1].Line == path[a].Line) b++;
                if (b > a) steps.Add($"Take {path[a].Line} line: {path[a].Station} to {path[b].Station}");
                a = b + 1;
            }

            var stations = path.Select(n => n.Station).Distinct().ToList();
            return new RouteResult(true, "OK", minutes, changes, steps, stations);
        }
    }
}

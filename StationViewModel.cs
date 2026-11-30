namespace MumbaiTrainRouter.Models
{
    public class StationViewModel
    {
        // ---- Shape of Data/network.json ----
        public record LineData(string Name, int MinutesPerHop, List<string> Stations);
        public record NetworkData(List<LineData> Lines);

        // ---- Graph building blocks ----
        // A node is a (station, line) pair, so "Dadar on Western" != "Dadar on Central".
        // Records give us value-equality for free, so they work as dictionary keys.
        public record Node(string Station, string Line);
        public record Edge(Node To, int Minutes);

        // ---- What the API returns ----
        public record RouteResult(
            bool Found,
            string Message,
            int EstimatedMinutes,
            int Interchanges,
            List<string> Instructions,
            List<string> Stations);
    }
}

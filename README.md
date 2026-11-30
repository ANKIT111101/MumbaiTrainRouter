🚆 Mumbai Local Route Finder:-

Pick two stations and get the quickest way across the Western, Central and Harbour lines. Built in C# / ASP.NET Core with Dijkstra's algorithm implemented from scratch.



✨ What makes it different:-

Most route finders treat a station as a single point. Here, every node is a (station, line) pair, so Dadar on Western and Dadar on Central are different nodes. Changing lines becomes an edge with a time cost.

> ⚡ Fastest mode: small interchange penalty (5 min)

> 🔁 Fewest changes mode: large penalty (60 min), so Dijkstra avoids switching lines

> Same algorithm for both. Only the edge weights change.



🧠 How it works:-

network.json → GraphBuilder → graph of (station, line) nodes

                                   ↓
                                   
Browser → GET /api/route → RouteService.Find() → Dijkstra (PriorityQueue)

                                   ↓
                                   
                      path → minutes, changes, steps → JSON → UI
                      
-> Min-heap priority queue with lazy deletion (.NET has no decrease-key)

-> Multi-source start: all lines at the source station begin at cost 0

-> Early exit when the destination is first popped, then path rebuilt from parent pointers

-> Complexity: O((V + E) log V)



🛠 Tech stack:-

C# · .NET · ASP.NET Core Minimal API · PriorityQueue · HTML / CSS / JavaScript

📁 Project structure:-

├── Program.cs                  :   Startup, DI, API endpoints, Entry point: loads JSO  N, registers RouteService

├── Data/network.json           :   The rail network: Lines, stations, minutes per hop

├── Models/StationViewModel     :  Node, Edge, RouteResult, JSON shapes

├── Controller/GraphBuilder.cs  :  JSON → graph (ride + interchange edges)

├── Controller/RouteService.cs  :  Dijkstra + path and step output

└── Views/Home/Index.html       :  Frontend



▶️ Run it:-

git clone <github.com/ANKIT111101/MumbaiTrainRouter>

cd MumbaiTrainRouter

dotnet run

Open the URL shown in the terminal.



🔌 API:-

Endpoint	                                                        Description
GET /api/stations	                                                Sorted list of stations
GET /api/route?from=Churchgate&to=Thane&mode=fastest	            Route result. mode is fastest or fewest-changes



Example response (trimmed):-

{
  "found": true,
  "estimatedMinutes": 32,
  "interchanges": 1,
  "instructions": ["Take Western line: Churchgate to Dadar", "Take Central line: Dadar to Thane"]
}



⚠️ Limitations:-

-> Static, approximate travel times (no real schedules or delays)

-> Subset of stations, no fast vs slow trains

-> "Fewest changes" is a penalty-based approximation, not an exact lexicographic optimum


Screenshot:-




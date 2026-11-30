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
1) Deafult page, with default stations
<img width="1916" height="918" alt="image" src="https://github.com/user-attachments/assets/cab06ec4-1f2d-4495-bda2-798b97699f3b" />
2) stations on same line, western line, fastest mode, min time, no line change, instructions and all stations
<img width="1913" height="912" alt="image" src="https://github.com/user-attachments/assets/62f0b7b0-b4d2-4500-961b-d3374c20437d" />
3) stations on different line, western-central, fastest mode, min time, 1 line change, instructions and all stations
<img width="1916" height="915" alt="image" src="https://github.com/user-attachments/assets/6271061c-3b64-4a8f-9ecb-d2b3c8a0f99f" />
4) stations on different line, western-harbour, fastest mode, min time, 2 line change, instructions and all stations
<img width="1916" height="918" alt="image" src="https://github.com/user-attachments/assets/926fecda-5539-4c05-ae4b-92e052dfb565" />
5) stations on different line, western-central, fewestchanges mode, min time, 1 line change, instructions and all stations
<img width="1916" height="917" alt="image" src="https://github.com/user-attachments/assets/2deb29d6-550f-4276-9ff7-53cfe688fe5d" />
6) self nodes, same stations
<img width="1915" height="920" alt="image" src="https://github.com/user-attachments/assets/ef466ecd-d067-4801-86db-c6018e9e2272" />








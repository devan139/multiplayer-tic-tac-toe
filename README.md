# Multiplayer Tic Tac Toe

A server-authoritative multiplayer Tic Tac Toe game built using **Unity 6** and **ASP.NET Core Web API**.

This project was developed as part of a Technical Lead coding assignment, with a focus on clean architecture, maintainability, and backend-authoritative multiplayer design.

Unlike peer-to-peer implementations, all game rules and state transitions are handled exclusively by the backend. The Unity client acts only as a presentation layer, sending player actions (Create Game, Join Game, Make Move) while rendering the authoritative state returned by the server.

---

## 1. Project Overview

Multiplayer Tic Tac Toe is a 2-player real-time turn-based game where players can create game rooms, share a 6-character join code, and compete against each other over HTTP.

- **Backend-Authoritative**: The server controls game creation, player assignment, move validation, win/draw detection, and turn rotation.
- **Client Presentation Layer**: The Unity client relies on reactive polling and server state DTOs to drive UI views.

---

## 2. Demo

1. Player X creates a game.
2. Player O joins using the join code.
3. Both players enter the lobby.
4. Game starts automatically.
5. Moves synchronize between clients.
6. Server validates every move.
7. Win/Draw is detected by the backend.

---

## 3. Technology Stack

### Client

- Unity 6.3 LTS
- C#
- TextMeshPro
- UnityWebRequest
- Newtonsoft.Json

### Server

- ASP.NET Core Web API (.NET 10)
- REST APIs
- ConcurrentDictionary (In-Memory Repository)

### Communication

- HTTP REST
- Client-side polling (750 ms)

---

## 4. Architecture

```mermaid
flowchart LR

A[Unity Client A]
B[Unity Client B]

A -->|REST| S[ASP.NET Core Backend]
B -->|REST| S

S --> G[Authoritative Game State]
```

---

## 5. Why REST + Polling?

The assignment allowed REST APIs, WebSockets, Server-Sent Events, or polling.

For this project, REST with client-side polling was selected because Tic Tac Toe is a turn-based game with:

- Two players
- Maximum of nine moves
- Small payload sizes
- Low update frequency

Polling every 750 ms provides a simple, reliable solution without introducing the additional complexity of persistent WebSocket connections.

For a fast-paced real-time multiplayer game, WebSockets or UDP would be the preferred choice.

---

## 6. Server Authoritative Design

To prevent cheating and desynchronization:
- The client cannot mutate the board state locally.
- Clicking a cell sends `MakeMoveRequest(playerToken, cellIndex)` to the backend.
- The server verifies:
  1. Does the game exist?
  2. Is the game status `InProgress`?
  3. Does the request token match `CurrentTurn` player?
  4. Is the target cell empty?
- Only after successful validation does the server update the board, increment `Version`, evaluate win/draw conditions, and rotate turns.

---

## 7. Features

- **Server-Authoritative Gameplay**: All game state changes are validated and applied on the server.
- **6-Character Join Code**: Easy room sharing with one-click clipboard copying.
- **Turn-Based REST Polling**: Optimized polling with version-based diffing (`game.Version`).
- **Strict Backend Move Validation**: Rejects out-of-turn moves, occupied cell selection, and invalid tokens.
- **Constant Time Win/Draw Detection**: Server evaluates win conditions in $O(1)$ constant time.
- **State-Driven UI**: Dynamic status indicators and color feedback:
  - 🟩 **Green** → Your Turn
  - 🟧 **Orange** → Opponent's Turn
  - 🟦 **Blue** → You Win!
  - 🟥 **Red** → You Lose!
- **Session Persistence**: `PlayerSession` securely tracks player tokens, join codes, and symbols across Unity scene loads.
- **Thread-Safe Repository**: Concurrent in-memory game state management on the backend.
- **User-Friendly Error Handling**: Friendly client-side messages for invalid join codes, out-of-turn attempts, or server connection drops.
- **Double-Click & Spam Protection**: Automatically locks UI buttons during pending HTTP requests.

---

## 8. Project Structure

```
TicTacToe/
├── Client/
│   └── TicTacToe/                 # Unity Client Project
│       └── Assets/_Project/
│           └── Scripts/
│               ├── Controllers/   # GameController, LobbyController, MainMenuController
│               ├── Models/        # DTOs (GameDto, PlayerDto, MakeMoveRequest, etc.)
│               ├── Networking/    # ApiClient, ApiConfig, ApiRoutes, GameApiService
│               ├── Persistence/   # PlayerSession
│               └── UI/            # BoardCell & UI components
│
├── Server/
│   └── TicTacToe.Server/          # ASP.NET Core Web API Backend
│       ├── Controllers/           # REST Controllers
│       ├── Domain/                # Game, Board, Player, GameStatus, WinEvaluator
│       ├── DTOs/                  # Request & Response DTOs
│       └── Services/              # GameService & Repository
│
├── Docs/                          # Architecture Documents
│   ├── HLD.md                     # High-Level Design Specification
│   └── LLD.md                     # Low-Level Design Specification
│
├── Builds/                        # Standalone Builds
│   └── Windows/
│
├── Screenshots/                   # UI Mockups & Screenshots
│   ├── MainMenu.png
│   ├── Lobby.png
│   └── Gameplay.png
│
├── .gitignore                     # Unity & .NET Git Ignore Rules
├── LICENSE                        # MIT License
└── README.md
```

---

## 9. Backend API Specification

| Method | Endpoint | Description | Request Payload | Response Payload |
|---|---|---|---|---|
| `POST` | `/api/games` | Creates a new game session | `{ "playerName": "Alice" }` | `{ "game": GameDto, "player": PlayerDto }` |
| `POST` | `/api/games/{joinCode}/join` | Joins an existing game session | `{ "playerName": "Bob" }` | `{ "game": GameDto, "player": PlayerDto }` |
| `GET` | `/api/games/{joinCode}` | Fetches current game state | *None* | `GameDto` |
| `POST` | `/api/games/{joinCode}/move` | Executes a move on the board | `{ "playerToken": "...", "cellIndex": 4 }` | `GameDto` |

---

## 10. Running the Project

### Option A: Run Backend API

Prerequisites: [.NET 8.0 SDK / .NET 10.0 SDK](https://dotnet.microsoft.com/)

```bash
cd Server/TicTacToe.Server
dotnet run
```
The API server starts listening at `http://localhost:5000`.

### Option B: Run Unity Client

Prerequisites: **Unity 6 (or Unity 2022.3 LTS+)**

1. Open **Unity Hub** and click **Add**.
2. Select the `Client/TicTacToe` folder.
3. Open the project and navigate to `Assets/_Project/Scenes/MainMenu.unity`.
4. Press **Play** in Unity Editor.

---

## 11. Testing Multiplayer Locally

To test two clients locally:
1. Build a Standalone Windows Executable in Unity (**File ➔ Build Settings ➔ Build** to `Builds/Windows/`).
2. Run one instance via the Standalone Windows Executable (Player 1).
3. Run the second instance inside the **Unity Editor** (Player 2).
4. Player 1 creates a game and copies the Join Code.
5. Player 2 enters the Join Code and joins.
6. Observe real-time turn synchronization and state rendering across both windows!

---

## 12. Screenshots

### Main Menu

![Main Menu](Screenshots/MainMenu.png)

### Lobby

![Lobby](Screenshots/Lobby.png)

### Gameplay

![Gameplay](Screenshots/Gameplay.png)

---

## 13. Validation & Error Handling

- **Deserialized Error Banners**: Backend JSON error objects (`{ "message": "It is not your turn." }`) are deserialized by `ApiClient` into clean, human-readable exception messages.
- **Button Locking**: Buttons (`CreateGame`, `JoinGame`, `BoardCell`) disable themselves while network requests are in-flight to prevent spam or duplicate submissions.
- **Coroutine Safety**: All polling and loading animation coroutines are cancelled in `OnDestroy()` to prevent memory leaks during scene transitions.

---

## 14. Future Improvements

- **SignalR Real-Time Push**: Upgrade from HTTP REST polling to SignalR WebSockets for instant push events.
- **Database Persistence**: Integrate PostgreSQL / Entity Framework Core for match history & leaderboards.
- **Matchmaking Queue**: Add random automated matchmaking for players without join codes.
- **Reconnection Logic**: Allow players to reconnect if their internet drops mid-match.

---

## 15. Assumptions

- Server listens locally at `http://localhost:5000` (configurable in `ApiConfig.cs`).
- Maximum of 2 players per match (`Player X` host, `Player O` guest).
- `Player X` always moves first.

---

## License

This project is open-source and licensed under the [MIT License](file:///d:/TicTacToe/LICENSE).

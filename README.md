# Multiplayer Tic Tac Toe

A **server-authoritative multiplayer Tic Tac Toe** game built using **Unity 6.3 LTS** and **ASP.NET Core Web API**.

This project was developed as part of a Technical Lead coding assignment, focusing on clean architecture, maintainability, and backend-authoritative multiplayer design.

Unlike peer-to-peer implementations, **the backend is the single source of truth**. The Unity client only sends player intentions (Create Game, Join Game, Make Move) and renders the authoritative game state returned by the server.

---

# 🎥 Demo

**Demo Video**

[Watch Demo Video](https://drive.google.com/file/d/1Z3yFWRps4co-HxKpjvnifCeTj05U3pua/view?usp=drive_link)

---

# Project Overview

Multiplayer Tic Tac Toe is a two-player turn-based game where players can create game rooms, share a six-character join code, and play against each other over HTTP.

### Design Highlights

- Backend is the single source of truth.
- Unity never computes game outcomes.
- Client sends only player intentions.
- REST + Polling chosen intentionally for a turn-based game.
- Clean separation between Presentation, Networking, Domain, and Services.
- Thread-safe in-memory game management.

---

# Features

### Multiplayer

- Server-authoritative multiplayer gameplay
- Create and join games using a six-character join code
- Copy Join Code functionality
- Automatic game start once the second player joins
- Direct Game Scene transition for Player O (no unnecessary Lobby screen)

### Gameplay

- Backend move validation
- Win and draw detection
- Version-based board synchronization
- Real-time state updates through REST polling (750 ms)

### User Experience

- Animated loading indicators
- Friendly error messages
- Double-click and spam protection
- Game Over panel with delayed popup
- Play Again functionality
- Exit Game functionality
- Player name persistence across matches

### Backend

- Thread-safe in-memory repository
- Structured logging
- Global exception handling
- DTO-based API contracts

---

# Screenshots

## Main Menu

![Main Menu](Screenshots/MainMenu.png)

## Lobby

![Lobby](Screenshots/Lobby.png)

## Gameplay

![Gameplay](Screenshots/Gameplay.png)

---

# Technology Stack

## Client

- Unity 6.3 LTS
- C#
- TextMeshPro
- UnityWebRequest
- Newtonsoft.Json

## Server

- ASP.NET Core Web API
- REST APIs
- ConcurrentDictionary (In-Memory Repository)

## Communication

- HTTP REST
- Client-side Polling (750 ms)

---

# Architecture

```mermaid
flowchart LR

A[Unity Client A]
B[Unity Client B]

A -->|REST| S[ASP.NET Core Backend]
B -->|REST| S

S --> GS[Game Service]

GS --> R[(Authoritative Game State)]
```

---

# Why REST + Polling?

The assignment allowed REST APIs, WebSockets, Server-Sent Events, or polling.

REST with client-side polling was selected because Tic Tac Toe is a turn-based game with:

- Two players
- Maximum of nine meaningful moves
- Small payload sizes
- Low update frequency

Polling every **750 ms** provides a simple and reliable synchronization mechanism without introducing the additional complexity of persistent WebSocket connections.

For a fast-paced multiplayer game, WebSockets or UDP-based networking would be more appropriate.

---

# Server-Authoritative Design

The backend owns all game rules and state transitions.

The Unity client never modifies the board directly.

For every move, the client only sends:

- Player Token
- Cell Index

The backend validates:

- Game exists
- Player belongs to the game
- Game is in progress
- Correct player's turn
- Cell is empty
- Move is valid

Only then does the backend:

- Update the board
- Increment the game version
- Detect win or draw
- Switch turns
- Return the updated authoritative state

The Unity client simply renders the returned state.

---

# Project Structure

```text
TicTacToe/
│
├── Client/
│   └── TicTacToe/
│       └── Assets/_Project/
│           ├── Controllers/
│           ├── Models/
│           ├── Networking/
│           ├── Persistence/
│           └── UI/
│
├── Server/
│   └── TicTacToe.Server/
│       ├── Controllers/
│       ├── Domain/
│       ├── DTOs/
│       ├── Repositories/
│       └── Services/
│
├── Docs/
│   ├── HLD.md
│   └── LLD.md
│
├── Screenshots/
│
├── README.md
├── LICENSE
└── .gitignore
```

---

# Backend API

| Method | Endpoint | Description |
|----------|-------------------------------|----------------|
| POST | `/api/games` | Create Game |
| POST | `/api/games/{joinCode}/join` | Join Game |
| GET | `/api/games/{joinCode}` | Get Current Game State |
| POST | `/api/games/{joinCode}/move` | Submit Player Move |

---

# Running the Project

## Backend

```bash
cd Server/TicTacToe.Server
dotnet run
```

The backend starts on:

```
http://localhost:5000
```

---

## Unity Client

1. Open Unity Hub.
2. Open `Client/TicTacToe`.
3. Open `Assets/_Project/Scenes/MainMenu`.
4. Press **Play**.

---

# Testing Multiplayer

1. Start the backend.
2. Run one client from the Unity Editor.
3. Run another client using the Windows Build.
4. Player X creates a game.
5. Player O joins using the Join Code.
6. Player X waits in the Lobby while Player O transitions directly to the Game scene.
7. Play until a win or draw is reached.
8. Use **Play Again** to start a new match while retaining the player's name.

---

# Validation & Error Handling

The backend validates every player action before updating the game state.

Validation includes:

- Invalid Join Codes
- Invalid Player Tokens
- Incorrect Turn
- Occupied Cells
- Invalid Cell Index
- Finished Games

The client displays user-friendly messages returned by the backend and disables interactive UI during pending network requests to prevent duplicate submissions.

---

# Future Improvements

- WebSocket / SignalR support
- Database persistence
- Match history
- Player authentication
- Matchmaking
- Spectator mode
- Reconnection support
- Docker deployment

---

# Assumptions

- Maximum of two players per match
- Player X always starts first
- Backend uses in-memory storage
- Backend and clients run on the same local network during development

---

# License

This project is licensed under the MIT License.
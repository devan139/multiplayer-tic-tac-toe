# High-Level Design (HLD)

# Multiplayer Tic Tac Toe

## 1. Overview

This project is a **server-authoritative multiplayer Tic Tac Toe** application consisting of two major components:

- **Unity Client**
- **ASP.NET Core Web API Backend**

The backend owns the complete game state and validates every player action. The Unity client is responsible only for user interaction and rendering the authoritative state returned by the server.

---

# 2. High-Level Architecture

```mermaid
flowchart LR

subgraph Client
A[Unity Client A]
B[Unity Client B]
end

subgraph Server
C[ASP.NET Core Web API]
D[Game Service]
E[(In-Memory Repository)]
end

A -->|REST APIs| C
B -->|REST APIs| C

C --> D
D --> E
```

---

# 3. System Components

## Unity Client

Responsibilities:

- Main Menu UI
- Lobby UI
- Game UI
- Player input
- REST API communication
- Polling backend for state updates
- Rendering board state

The client never performs game rule validation or modifies the board directly.

---

## ASP.NET Core Backend

Responsibilities:

- Create game sessions
- Join existing games
- Validate moves
- Maintain authoritative board state
- Detect wins and draws
- Manage player turns
- Return updated game state

---

## In-Memory Repository

Responsibilities:

- Store active game sessions
- Retrieve games using Join Code
- Support concurrent requests safely

Implementation:

- ConcurrentDictionary

---

# 4. Multiplayer Flow

```mermaid
sequenceDiagram

participant PX as Player X
participant Server
participant PO as Player O

PX->>Server: Create Game
Server-->>PX: Join Code

PO->>Server: Join Game
Server-->>PO: Game State

loop Every 750 ms

PX->>Server: Get Game State
Server-->>PX: Updated State

PO->>Server: Get Game State
Server-->>PO: Updated State

end

PX->>Server: Make Move

Server->>Server: Validate Move
Server->>Server: Update Board
Server->>Server: Check Win/Draw

Server-->>PX: Updated State
Server-->>PO: Updated State
```

---

# 5. Networking Strategy

Communication between the Unity client and backend uses **REST APIs**.

To synchronize multiplayer state, each client polls the backend every **750 milliseconds**.

This approach was selected because:

- Tic Tac Toe is turn-based.
- Maximum of nine meaningful moves.
- Very small payload sizes.
- Simpler implementation than persistent WebSocket connections.
- Easy to debug and maintain.

---

# 6. Server Authoritative Design

The backend is the only component allowed to modify game state.

For each move, the Unity client sends only:

- Player Token
- Cell Index

The backend validates:

- Game exists
- Player belongs to the game
- Game is active
- Correct player's turn
- Target cell is empty

Only after successful validation does the backend:

- Update board state
- Detect win or draw
- Rotate turns
- Return the updated authoritative state

---

# 7. Design Principles

The project follows these architectural principles:

- Separation of Concerns
- Single Responsibility Principle
- Backend Authoritative Multiplayer
- DTO-based API Contracts
- Thread-safe Repository
- Stateless REST Communication
- Maintainable Layered Architecture

---

# 8. Future Enhancements

Possible future improvements include:

- SignalR/WebSocket communication
- Persistent database storage
- Player authentication
- Match history
- Spectator mode
- Matchmaking
- Docker deployment

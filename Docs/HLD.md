# High-Level Design Document (HLD) - TicTacToe System

## 1. System Overview

The **TicTacToe System** is a real-time, online multiplayer game platform consisting of a cross-platform client (built with Unity) and a scalable, server-authoritative backend (built with .NET / C# Clean Architecture).

The system supports player authentication, matchmaking, real-time turn-based gameplay, move validation, game outcome evaluation, and persistent leaderboard tracking.

---

## 2. Architecture & System Topology

### 2.1 High-Level Architecture Diagram

```mermaid
graph TD
    subgraph Client ["Unity Client (Presentation & Local State)"]
        UI["UI Layer / Views"]
        NetClient["SignalR / WebClient Layer"]
        LocalState["Local Board & Game State"]
    end

    subgraph Backend ["Server (.NET Clean Architecture)"]
        API["API Layer (REST Controllers / SignalR Hub)"]
        App["Application Layer (CQRS / Use Cases)"]
        Domain["Domain Layer (Entities / Win Engine / Rules)"]
        Infra["Infrastructure Layer (EF Core / Persistence / PubSub)"]
    end

    subgraph External ["Data & Storage"]
        DB[("Database (PostgreSQL / SQL Server)")]
        Cache[("Redis (Matchmaking & Session Cache)")]
    end

    UI --> LocalState
    LocalState --> NetClient
    NetClient <-->|WebSockets / SignalR| API
    NetClient -->|HTTPS REST API| API
    API --> App
    App --> Domain
    App --> Infra
    Infra --> DB
    Infra --> Cache
```

### 2.2 System Components

1. **Client (Unity Frontend)**:
   - Built using Unity (URP).
   - Responsible for rendering 2D/3D board graphics, playing animations/audio, managing user inputs, and maintaining UI state.
   - Communicates with the backend via REST (for auth/stats) and SignalR WebSockets (for active game events).

2. **Server (.NET Clean Architecture)**:
   - **API Layer**: Exposes RESTful endpoints and SignalR Hubs (`GameHub`, `MatchmakingHub`). Handles authentication middleware.
   - **Application Layer**: Encapsulates CQRS commands/queries, orchestrating gameplay actions, matchmaking requests, and state updates.
   - **Domain Layer**: Pure business logic containing rich domain entities (`Game`, `Board`, `Player`), move validation rules, and win-condition algorithms. Independent of frameworks.
   - **Infrastructure Layer**: Database persistence via Entity Framework Core, cache access (Redis), and external messaging/notifications.

---

## 3. Core Workflows & Use Cases

### 3.1 Matchmaking & Game Setup Flow

```mermaid
sequenceDiagram
    autonumber
    actor P1 as Player 1 (Client)
    actor P2 as Player 2 (Client)
    participant Hub as SignalR MatchmakingHub
    participant App as Application Service
    participant Cache as Redis Queue

    P1->>Hub: JoinMatchmakingQueue()
    Hub->>Cache: Add Player 1 to Queue
    P2->>Hub: JoinMatchmakingQueue()
    Hub->>Cache: Add Player 2 to Queue
    App->>Cache: Evaluate Matchmaking Pair
    Cache-->>App: Match Found (P1, P2)
    App->>App: Create Game Instance (ID: G101)
    App-->>Hub: Broadcast Game Created (G101)
    Hub-->>P1: MatchFound (GameID: G101, Symbol: X)
    Hub-->>P2: MatchFound (GameID: G101, Symbol: O)
```

### 3.2 Real-time Turn Execution Flow

```mermaid
sequenceDiagram
    autonumber
    actor PlayerX as Player X
    participant Server as GameHub / Application
    participant Domain as Game Domain Entity
    actor PlayerO as Player O

    PlayerX->>Server: SendMove(GameID, Row: 1, Col: 1)
    Server->>Domain: Execute Move (PlayerX, 1, 1)
    Domain->>Domain: Validate Move & Check Win Condition
    alt Move Valid
        Domain-->>Server: Move Accepted, Next Turn: Player O
        Server-->>PlayerX: MoveConfirmed(1, 1)
        Server-->>PlayerO: OpponentMoved(1, 1, NextTurn: Player O)
    else Move Invalid
        Domain-->>Server: Invalid Move Error
        Server-->>PlayerX: MoveRejected(Reason)
    end
```

---

## 4. Key Non-Functional Requirements

| Metric / Requirement | Target / Strategy |
| :--- | :--- |
| **Authority** | 100% Server-Authoritative to prevent client spoofing/cheating. |
| **Real-time Latency** | Sub-100ms round-trip latency for move propagation via WebSockets. |
| **Scalability** | Stateless server nodes behind a load balancer; Redis Backplane for SignalR scale-out. |
| **Security** | JWT-based authentication, TLS encrypted communication, sanitized inputs. |
| **Resilience** | Automatic turn timers (e.g., 30s limit per move) to handle disconnected players. |

---

## 5. Technology Stack Summary

- **Client**: Unity (C#), SignalR Client SDK, UniTask / C# Async.
- **Backend Framework**: .NET 10 Web API, SignalR, Entity Framework Core.
- **Database**: PostgreSQL / SQL Server for user statistics and match logs.
- **Caching & State**: Redis for active matchmaking queues and SignalR backplane.
- **Testing**: xUnit, FluentAssertions, Moq.

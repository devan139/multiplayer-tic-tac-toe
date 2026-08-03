# Low-Level Design Document (LLD) - TicTacToe System

## 1. Domain Model & Class Specifications

### 1.1 Core Entities & Value Objects (Domain Layer)

```mermaid
classDiagram
    class TileState {
        <<enumeration>>
        Empty
        X
        O
    }

    class GameStatus {
        <<enumeration>>
        WaitingForPlayers
        InProgress
        FinishedXWins
        FinishedOWins
        FinishedDraw
        Aborted
    }

    class Player {
        +Guid PlayerId
        +string Username
        +int Rating
    }

    class Board {
        -TileState[3,3] _grid
        +TileState GetTile(int row, int col)
        +bool SetTile(int row, int col, TileState state)
        +bool IsFull()
        +TileState CheckWinner()
    }

    class Game {
        +Guid GameId
        +Player PlayerX
        +Player PlayerO
        +Board Board
        +GameStatus Status
        +Player CurrentTurnPlayer
        +DateTime LastMoveTimestamp
        +MakeMove(Guid playerId, int row, int col) Result
        -SwitchTurn()
    }

    Game "1" *-- "1" Board
    Game "1" o-- "2" Player
    Board ..> TileState
    Game ..> GameStatus
```

#### Detailed Class Descriptions

1. **`Board` (Value Object)**:
   - Encapsulates the 3x3 grid array (`TileState[3, 3]`).
   - Implements zero-allocation evaluation of win conditions:
     - 3 horizontal rows
     - 3 vertical columns
     - 2 diagonals
   - Guarantees immutability outside domain rules.

2. **`Game` (Aggregate Root)**:
   - Holds reference to both players, turn counter, and state machine.
   - Enforces rules:
     - Moves can only occur when `Status == GameStatus.InProgress`.
     - Move must be placed on an `Empty` tile.
     - Move must originate from `CurrentTurnPlayer`.

---

## 2. Server Architecture (Clean Architecture Breakdown)

### 2.1 Layer Interfaces & Data Flow

```
[ HTTP / WebSockets ]
        │
        ▼
┌────────────────────────────────────────────────────────┐
│  Api Layer                                             │
│  - GamesController (HTTP REST)                         │
│  - GameHub (SignalR WebSockets)                        │
└───────────────────────┬────────────────────────────────┘
                        │ Commands / Queries
                        ▼
┌────────────────────────────────────────────────────────┐
│  Application Layer                                     │
│  - MakeMoveCommandHandler : IRequestHandler<MakeMove>  │
│  - JoinQueueCommandHandler                             │
│  - IGameRepository, INotificationService               │
└───────────────────────┬────────────────────────────────┘
                        │ Mutates Domain
                        ▼
┌────────────────────────────────────────────────────────┐
│  Domain Layer                                          │
│  - Game Aggregate, Board, WinEvaluator                 │
└────────────────────────────────────────────────────────┘
```

### 2.2 Application Services & CQRS Contracts

```csharp
public record MakeMoveCommand(Guid GameId, Guid PlayerId, int Row, int Col) : IRequest<MoveResultDto>;

public record MoveResultDto(
    bool Success, 
    string? ErrorMessage, 
    TileState PlayedSymbol, 
    GameStatus CurrentStatus, 
    Guid NextTurnPlayerId
);
```

---

## 3. SignalR Real-Time Protocol Specification

### 3.1 Server Hub Interface (`IGameClient`)

```csharp
public interface IGameClient
{
    Task OnGameStarted(GameStartedEvent message);
    Task OnMoveExecuted(MoveExecutedEvent message);
    Task OnGameEnded(GameEndedEvent message);
    Task OnPlayerDisconnected(PlayerDisconnectedEvent message);
    Task OnError(string message);
}
```

### 3.2 Event Data Transfer Objects (DTOs)

- **`GameStartedEvent`**:
  ```json
  {
    "gameId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "playerXId": "b1a2c3d4-...",
    "playerOId": "e5f6a7b8-...",
    "yourSymbol": "X",
    "firstTurnPlayerId": "b1a2c3d4-..."
  }
  ```

- **`MoveExecutedEvent`**:
  ```json
  {
    "gameId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "row": 1,
    "col": 2,
    "symbol": "X",
    "nextTurnPlayerId": "e5f6a7b8-..."
  }
  ```

- **`GameEndedEvent`**:
  ```json
  {
    "gameId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "winnerId": "b1a2c3d4-...",
    "isDraw": false,
    "finalStatus": "FinishedXWins"
  }
  ```

---

## 4. Client (Unity) Architecture

### 4.1 Script Structure (`Assets/_Project/Scripts`)

```
Assets/_Project/Scripts/
├── Application/
│   ├── GameController.cs
│   └── MatchmakingService.cs
├── Models/
│   ├── BoardModel.cs
│   └── GameState.cs
├── Networking/
│   ├── SignalRConnectionManager.cs
│   └── NetworkContracts.cs
└── Presentation/
    ├── BoardView.cs
    ├── TileView.cs
    └── HUDManager.cs
```

### 4.2 Presentation & Binding Strategy

```mermaid
graph LR
    User[User Input / Click] --> TileView
    TileView --> BoardView
    BoardView --> GameController
    GameController --> SignalRManager
    SignalRManager <--> Network[Server Hub]
    SignalRManager --> GameController
    GameController --> BoardModel
    BoardModel --> BoardView
```

- **`TileView`**: Attach to grid buttons/colliders. Detects click events `(row, col)`.
- **`BoardView`**: Handles visual grid state, playing placement animations (X cross / O circle fade-in).
- **`GameController`**: Mediator between UI presentation layer and SignalR network service.

---

## 5. Database Schema & Persistence

### 5.1 Relational Entity Relationship Diagram

```mermaid
erDiagram
    PLAYERS ||--o{ MATCHES : participates
    MATCHES ||--o{ MOVES : contains

    PLAYERS {
        guid id PK
        string username
        int rating
        datetime created_at
    }

    MATCHES {
        guid id PK
        guid player_x_id FK
        guid player_o_id FK
        string status
        guid winner_id FK
        datetime started_at
        datetime ended_at
    }

    MOVES {
        guid id PK
        guid match_id FK
        guid player_id FK
        int move_number
        int row_idx
        int col_idx
        string symbol
        datetime played_at
    }
```

---

## 6. Win Detection Algorithm

The Win Evaluator runs in $O(1)$ constant time after each move by inspecting row, column, and diagonal counters:

Let grid size $N = 3$:
- Row Sum: $R[row] += \text{value}$ (where $X = +1, O = -1$)
- Column Sum: $C[col] += \text{value}$
- Main Diagonal Sum (if $row == col$): $D_1 += \text{value}$
- Anti Diagonal Sum (if $row + col == N - 1$): $D_2 += \text{value}$

**Winning Rule**:
- If any $|R[i]| == 3$, $|C[i]| == 3$, $|D_1| == 3$, or $|D_2| == 3$:
  - Sum is $+3 \implies$ Player X Wins
  - Sum is $-3 \implies$ Player O Wins
- If total moves executed equals $N^2 = 9$ and no winner $\implies$ Game is Draw.

# BlackjackWebApp

## Overview
This is a web-based Blackjack game built with **ASP.NET Core (C# backend)** and a simple **HTML/CSS/JavaScript frontend**.  
It was implemented as a technical sample to demonstrate problem-solving, coding practices, and rule adherence.

The project follows standard Blackjack rules (based on Bicycle Cards) and includes a clean, user-friendly web UI.

## Features
### Core Blackjack Rules
- Correct dealing order (Player -> Dealer -> Player -> Dealer).
- Handles **Ace values** (11 or 1 if bust).
- Player actions: **Hit** and **Stand**.
- Dealer hits until total is 17 or more.
- Win conditions: Blackjack, Bust, Higher Total, Push (Tie).
- Blackjack payout at **1.5x bet**.

### Additional Features
- **Betting system**: Player must place a bet before each round, with balance tracking.
- **Error handling**: Invalid bets return **HTTP 400** with clear error messages.
- **UI polish**:
  - Chip buttons for quick bets with highlight feedback.
  - Start Game disabled until a valid bet is placed.
  - Styled card rendering (suit + rank, face cards shown with letters).
  - Status messages with color coding (win/lose/push/blackjack).

## Project Structure
- `Models/` -> `Card`, `Deck`, `Hand`, `GameState` (data and rules representation).
- `Services/` -> `BlackjackService` (game logic).
- `Controllers/` -> `GameController` (API endpoints).
- `wwwroot/` -> Static frontend (HTML, CSS, JS).

This separation ensures each part of the app is **focused and cohesive**.

## How to Run

### Prerequisites
- [.NET 7 SDK](https://dotnet.microsoft.com/download) or later.

### Steps
1. Clone or extract the project.
2. Open a terminal in the project folder.
3. Run:
   ```bash
   dotnet build
   dotnet run
   ```
4. Open browser at [http://localhost:5000](http://localhost:5000).

The frontend will load automatically and connect to the API.

## Notes
- Only core rules + betting are implemented.  
- Advanced features like splitting, doubling down, multiplayer, or insurance are **not included** (optional per spec).

---

This solution demonstrates:
- **Rule adherence** (Aces, Blackjack, bust logic).
- **Program structure** (Models, Service, Controller, UI separation).
- **Readability** (professional comments, clean naming).
- **Polish** (error handling, UI design, user feedback).


## Tests
Run all tests:
```bash
dotnet test
```

Covered scenarios:
- Ace adjustment (11→1 on bust)
- Blackjack detection
- Bust detection (>21)
- Blackjack payout (1.5× bet)
- Dealing creates two cards each
- Dealer hits until ≥17 or busts
- Push keeps balance the same
- Invalid bet validation (HTTP 400 path covered by service)
- Balance persistence across rounds
- Game ends after Blackjack

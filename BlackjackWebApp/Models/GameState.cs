namespace BlackjackWebApp.Models;

// Represents the full state of the Blackjack game.
public class GameState
{
    public Hand PlayerHand { get; set; } = new();
    public Hand DealerHand { get; set; } = new();

    public bool IsGameOver { get; set; } = false;
    public string Status { get; set; } = "Place a bet to start.";
    public bool RevealDealerHole { get; set; } = false;

    public int Balance { get; set; } = 500;
    public int CurrentBet { get; set; } = 0;
}

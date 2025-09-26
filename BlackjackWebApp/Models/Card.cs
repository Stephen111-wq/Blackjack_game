namespace BlackjackWebApp.Models;

// Represents a single playing card used in Blackjack.
public class Card
{
    // Suit of the card (Hearts, Diamonds, Clubs, Spades)
    public string Suit { get; set; } = "";

    // Rank of the card (2–10, J, Q, K, A)
    public string Rank { get; set; } = "";

    // Value of the card for Blackjack (A = 11, J/Q/K = 10)
    public int Value { get; set; }
}

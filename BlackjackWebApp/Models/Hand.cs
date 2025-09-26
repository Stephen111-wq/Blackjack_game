using System.Collections.Generic;
using System.Linq;

namespace BlackjackWebApp.Models;

// Represents a Blackjack hand (player or dealer).
// Handles Ace adjustment (11 -> 1 when total exceeds 21).
public class Hand
{
    public List<Card> Cards { get; } = new();

    // Calculates hand total with Ace handling
    public int Total
    {
        get
        {
            int total = Cards.Sum(c => c.Value);
            int aces = Cards.Count(c => c.Rank == "A");

            // Adjust Ace values if bust
            while (total > 21 && aces-- > 0)
                total -= 10;

            return total;
        }
    }

    // Flags for game logic
    public bool IsBust => Total > 21;
    public bool IsBlackjack => Cards.Count == 2 && Total == 21;
}

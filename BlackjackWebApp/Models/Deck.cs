using System.Collections.Generic;
using System.Linq;

namespace BlackjackWebApp.Models;

// Represents a 52-card deck, with shuffle and draw logic.
public class Deck
{
    private Stack<Card> _cards = new();

    private static readonly string[] Suits = { "Hearts", "Diamonds", "Clubs", "Spades" };
    private static readonly string[] Ranks = { "2","3","4","5","6","7","8","9","10","J","Q","K","A" };

    public Deck()
    {
        var deck = new List<Card>();

        // Build a standard deck
        foreach (var suit in Suits)
        {
            foreach (var rank in Ranks)
            {
                int value = int.TryParse(rank, out int n) ? n : (rank == "A" ? 11 : 10);
                deck.Add(new Card { Suit = suit, Rank = rank, Value = value });
            }
        }

        // Shuffle the deck
        var rng = new Random();
        _cards = new Stack<Card>(deck.OrderBy(_ => rng.Next()));
    }

    // Draw the next card. If deck is empty, rebuild a new deck.
    public Card Draw()
    {
        if (_cards.Count == 0)
            _cards = new Deck()._cards;

        return _cards.Pop();
    }
}

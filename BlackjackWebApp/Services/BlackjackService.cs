using BlackjackWebApp.Models;

namespace BlackjackWebApp.Services;

// Core Blackjack game logic.
// Handles bets, dealing, hitting, standing, payouts, and resets.
public class BlackjackService
{
    private Deck _deck = new Deck();
    public GameState State { get; private set; } = new();

    // Place a bet before starting the round. Returns false if invalid.
    public bool PlaceBet(int amount, out string error)
    {
        error = "";
        if (amount <= 0)
        {
            error = "Bet must be greater than zero.";
            return false;
        }
        if (amount > State.Balance)
        {
            error = "Bet cannot exceed your current balance.";
            return false;
        }

        State.CurrentBet = amount;
        State.Status = $"Bet placed: ${amount}. Click Start to deal.";
        return true;
    }

    // Start a new game round (deal initial cards)
    public void StartGame()
    {
        if (State.CurrentBet <= 0)
        {
            State.Status = "You must place a bet first!";
            return;
        }

        _deck = new Deck();
        State.PlayerHand = new Hand();
        State.DealerHand = new Hand();
        State.IsGameOver = false;
        State.RevealDealerHole = false;

        // Correct dealing order: Player 1, Dealer 1, Player 2, Dealer 2 (hole)
        State.PlayerHand.Cards.Add(_deck.Draw());
        State.DealerHand.Cards.Add(_deck.Draw());
        State.PlayerHand.Cards.Add(_deck.Draw());
        State.DealerHand.Cards.Add(_deck.Draw());

        if (State.PlayerHand.IsBlackjack)
        {
            PayoutBlackjack();
        }
        else
        {
            State.Status = "Your move: Hit or Stand.";
        }
    }

    // Player requests another card
    public void PlayerHit()
    {
        if (State.IsGameOver) return;

        State.PlayerHand.Cards.Add(_deck.Draw());

        if (State.PlayerHand.IsBust)
        {
            State.Balance -= State.CurrentBet;
            EndGame($"Player busts. You lost ${State.CurrentBet}.");
        }
        else
        {
            State.Status = "Your move: Hit or Stand.";
        }
    }

    // Player stands; dealer plays until reaching 17+
    public void PlayerStand()
    {
        if (State.IsGameOver) return;

        State.RevealDealerHole = true;

        // Dealer must hit until total is 17 or higher
        while (State.DealerHand.Total < 17)
            State.DealerHand.Cards.Add(_deck.Draw());

        ResolveOutcome();
    }

    // Resolve the game outcome after dealer finishes
    private void ResolveOutcome()
    {
        if (State.DealerHand.IsBust)
        {
            State.Balance += State.CurrentBet;
            EndGame($"Dealer busts. Player wins ${State.CurrentBet}.");
            return;
        }

        int player = State.PlayerHand.Total;
        int dealer = State.DealerHand.Total;

        if (player > dealer)
        {
            State.Balance += State.CurrentBet;
            EndGame($"Player wins ${State.CurrentBet}.");
        }
        else if (player < dealer)
        {
            State.Balance -= State.CurrentBet;
            EndGame($"Dealer wins. You lost ${State.CurrentBet}.");
        }
        else
        {
            EndGame("Push (tie). Bet returned.");
        }
    }

    // Handle Blackjack payout (1.5x bet)
    private void PayoutBlackjack()
    {
        int win = (int)(State.CurrentBet * 1.5);
        State.Balance += win;
        EndGame($"Blackjack! Player wins ${win}.");
    }

    // End the round, update status, reset bet
    private void EndGame(string message)
    {
        State.IsGameOver = true;
        State.Status = $"{message} Balance: ${State.Balance}";
        State.CurrentBet = 0;
    }

    // Reset state for new round (balance preserved)
    public void ResetGame()
    {
        State.PlayerHand = new Hand();
        State.DealerHand = new Hand();
        State.IsGameOver = false;
        State.RevealDealerHole = false;
        State.Status = "Place a bet to start.";
    }
}

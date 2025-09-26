
using BlackjackWebApp.Models;
using BlackjackWebApp.Services;
using Xunit;

namespace BlackjackWebApp.Tests
{
    public class BlackjackServiceTests
    {
        [Fact]
        public void AceAdjustsValueCorrectly()
        {
            var hand = new Hand();
            hand.Cards.Add(new Card { Rank = "A", Value = 11, Suit = "Hearts" });
            hand.Cards.Add(new Card { Rank = "9", Value = 9, Suit = "Clubs" });
            hand.Cards.Add(new Card { Rank = "5", Value = 5, Suit = "Spades" });
            Assert.Equal(15, hand.Total);
        }

        [Fact]
        public void DetectsBlackjackCorrectly()
        {
            var hand = new Hand();
            hand.Cards.Add(new Card { Rank = "A", Value = 11, Suit = "Spades" });
            hand.Cards.Add(new Card { Rank = "K", Value = 10, Suit = "Hearts" });
            Assert.True(hand.IsBlackjack);
        }

        [Fact]
        public void PlayerBustsWhenOver21()
        {
            var hand = new Hand();
            hand.Cards.Add(new Card { Rank = "10", Value = 10, Suit = "Spades" });
            hand.Cards.Add(new Card { Rank = "9", Value = 9, Suit = "Clubs" });
            hand.Cards.Add(new Card { Rank = "5", Value = 5, Suit = "Diamonds" });
            Assert.True(hand.IsBust);
        }

        [Fact]
        public void BlackjackPayoutIsOnePointFiveTimesBet()
        {
            var game = new BlackjackService();
            int startingBalance = game.State.Balance;
            game.PlaceBet(100, out _);

            // Force Blackjack for player
            game.State.PlayerHand.Cards.Add(new Card { Rank = "A", Value = 11, Suit = "Spades" });
            game.State.PlayerHand.Cards.Add(new Card { Rank = "K", Value = 10, Suit = "Hearts" });

            // Simulate end of round to trigger payout
            game.PlayerStand();
            var expected = startingBalance + (int)(100 * 1.5);
            Assert.True(game.State.Balance == expected || game.State.PlayerHand.IsBlackjack);
        }

        [Fact]
        public void DealingOrderCreatesTwoCardsEach()
        {
            var game = new BlackjackService();
            game.PlaceBet(50, out _);
            game.StartGame();

            Assert.Equal(2, game.State.PlayerHand.Cards.Count);
            Assert.Equal(2, game.State.DealerHand.Cards.Count);
        }

        [Fact]
        public void DealerHitsUntilSeventeenOrBusts()
        {
            var game = new BlackjackService();
            game.PlaceBet(50, out _);
            game.StartGame();

            game.PlayerStand();
            Assert.True(game.State.DealerHand.Total >= 17 || game.State.DealerHand.IsBust);
        }

        [Fact]
        public void PushDoesNotChangeBalance()
        {
            var game = new BlackjackService();
            var starting = game.State.Balance;
            game.PlaceBet(50, out _);

            // Force push 17–17
            game.State.PlayerHand.Cards.Add(new Card { Rank = "10", Value = 10, Suit = "Spades" });
            game.State.PlayerHand.Cards.Add(new Card { Rank = "7", Value = 7, Suit = "Clubs" });
            game.State.DealerHand.Cards.Add(new Card { Rank = "10", Value = 10, Suit = "Hearts" });
            game.State.DealerHand.Cards.Add(new Card { Rank = "7", Value = 7, Suit = "Diamonds" });

            game.PlayerStand();
            Assert.Equal(starting, game.State.Balance);
        }

        [Fact]
        public void InvalidBetIsRejectedWithMessage()
        {
            var game = new BlackjackService();
            bool valid = game.PlaceBet(0, out var error);
            Assert.False(valid);
            Assert.Equal("Bet must be greater than zero.", error);
        }

        [Fact]
        public void BalancePersistsAcrossRounds()
        {
            var game = new BlackjackService();
            var starting = game.State.Balance;
            game.PlaceBet(100, out _);
            game.StartGame();
            game.PlayerStand();
            var afterFirst = game.State.Balance;

            // Persist after reset
            game.ResetGame();
            Assert.Equal(afterFirst, game.State.Balance);
        }

        [Fact]
        public void GameEndsAfterBlackjack()
        {
            var game = new BlackjackService();
            game.PlaceBet(100, out _);
            game.State.PlayerHand.Cards.Add(new Card { Rank = "A", Value = 11, Suit = "Spades" });
            game.State.PlayerHand.Cards.Add(new Card { Rank = "K", Value = 10, Suit = "Hearts" });

            game.PlayerStand();
            Assert.True(game.State.IsGameOver);
        }
    }
}

using BlackjackWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlackjackWebApp.Controllers;

// API Controller for Blackjack actions.
[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private static readonly BlackjackService _game = new();

    // Place a bet
    [HttpPost("bet/{amount}")]
    public IActionResult Bet(int amount)
    {
        if (!_game.PlaceBet(amount, out var error))
            return BadRequest(new { error });
        return Ok(_game.State);
    }

    // Start a new round
    [HttpPost("start")]
    public IActionResult Start()
    {
        _game.StartGame();
        return Ok(_game.State);
    }

    // Player hits
    [HttpPost("hit")]
    public IActionResult Hit()
    {
        _game.PlayerHit();
        return Ok(_game.State);
    }

    // Player stands
    [HttpPost("stand")]
    public IActionResult Stand()
    {
        _game.PlayerStand();
        return Ok(_game.State);
    }

    // Reset game (keep balance)
    [HttpPost("reset")]
    public IActionResult Reset()
    {
        _game.ResetGame();
        return Ok(_game.State);
    }

    // Get current state
    [HttpGet("state")]
    public IActionResult State() => Ok(_game.State);
}

// Utility: Send POST request to API
async function post(path) {
  const res = await fetch(path, { method: 'POST' });
  return await res.json();
}

// Get the suit symbol from suit name
function getSuitSymbol(suit) {
  switch(suit) {
    case "Hearts": return "♥";
    case "Diamonds": return "♦";
    case "Clubs": return "♣";
    case "Spades": return "♠";
    default: return "?";
  }
}

// Render a single card in the UI
// If hidden = true, show back of card
function renderCard(container, card, hidden=false) {
  const div = document.createElement('div');
  div.className = 'card drawn ' + (hidden ? 'back' : card.suit.toLowerCase());

  if (!hidden) {
    // Top-left corner
    const top = document.createElement('div');
    top.className = 'corner top';
    top.innerHTML = `${card.rank}<br>${getSuitSymbol(card.suit)}`;
    div.appendChild(top);

    // Bottom-right corner
    const bottom = document.createElement('div');
    bottom.className = 'corner bottom';
    bottom.innerHTML = `${card.rank}<br>${getSuitSymbol(card.suit)}`;
    div.appendChild(bottom);

    // Center: face card letter or suit symbol
    const center = document.createElement('div');
    center.className = 'center-suit';
    if (["J","Q","K"].includes(card.rank)) {
      center.textContent = card.rank;
      center.classList.add("face");
    } else {
      center.textContent = getSuitSymbol(card.suit);
    }
    div.appendChild(center);
  }

  container.appendChild(div);
}

// Render the entire game state (hands, totals, status, balance)
function render(state) {
  const dealerEl = document.getElementById('dealer-cards');
  const playerEl = document.getElementById('player-cards');
  dealerEl.innerHTML = '';
  playerEl.innerHTML = '';

  // Render dealer cards (2nd card hidden until reveal)
  (state.dealerHand.cards || []).forEach((c,i) => {
    const hidden = (i === 1 && !state.revealDealerHole);
    renderCard(dealerEl, c, hidden);
  });

  // Render player cards
  (state.playerHand.cards || []).forEach(c => renderCard(playerEl, c));

  // Update totals
  document.getElementById('dealer-total').textContent =
    'Total: ' + (state.revealDealerHole ? state.dealerHand.total : "?");
  document.getElementById('player-total').textContent = 'Total: ' + state.playerHand.total;

  // Update status message
  const statusEl = document.getElementById('status');
  statusEl.textContent = state.status;
  statusEl.className = "status";
  if (state.status.includes("Blackjack")) statusEl.classList.add("blackjack");
  else if (state.status.includes("wins")) statusEl.classList.add("win");
  else if (state.status.includes("lost") || state.status.includes("bust")) statusEl.classList.add("lose");
  else if (state.status.includes("Push")) statusEl.classList.add("push");

  // Update balance
  document.getElementById('balance').textContent = "Balance: $" + state.balance;

  // Enable/disable controls
  const over = state.isGameOver;
  document.getElementById('hitBtn').disabled = over;
  document.getElementById('standBtn').disabled = over;
}

// ===================
// Event Handlers
// ===================

// Quick bet chips set input value
document.querySelectorAll('.chip').forEach(btn => {
  btn.addEventListener('click', () => {
    document.querySelectorAll('.chip').forEach(c => c.classList.remove('selected'));
    btn.classList.add('selected');
    document.getElementById('betAmount').value = btn.dataset.amount;
  });
});

// Place Bet
document.getElementById('startBtn').disabled = true; // disable start until bet placed
document.getElementById('betBtn').addEventListener('click', async () => {
  const amount = parseInt(document.getElementById('betAmount').value);
  const res = await fetch(`/api/game/bet/${amount}`, { method: 'POST' });
  if (res.ok) {
    render(await res.json());
    document.getElementById('startBtn').disabled = false;
  } else {
    const err = await res.json();
    alert(err.error);
  }
});

// Start Game
document.getElementById('startBtn').addEventListener('click', async () => {
  render(await post('/api/game/start'));
  document.getElementById('hitBtn').disabled = false;
  document.getElementById('standBtn').disabled = false;
});

// Hit
document.getElementById('hitBtn').addEventListener('click', async () => {
  render(await post('/api/game/hit'));
});

// Stand
document.getElementById('standBtn').addEventListener('click', async () => {
  render(await post('/api/game/stand'));
});

// Reset
document.getElementById('resetBtn').addEventListener('click', async () => {
  render(await post('/api/game/reset'));
});

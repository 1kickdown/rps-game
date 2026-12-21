import { startRound, play, ApiError } from './api.js';
import { verifyCommitment } from './verify.js';
import { initSettings } from './settings.js';


const DEFAULT_MOVES = ['Rock', 'Scissors', 'Paper'];
const STATUS_NOT_FOUND = 404;
const WAITING_TEXT = 'Starting a round…';
const NO_COMMITMENT_TEXT = '—';
const OUTCOME_TEXT = { win: 'You win!', lose: 'You lose', draw: 'Draw' };

const VERIFIED_TEXT = 'Verified: the computer played the move it committed to.';
const MISMATCH_TEXT = 'Mismatch: the computer changed its move!';

const errorBox = document.getElementById('error');
const hmacBox = document.getElementById('hmac');
const movesBox = document.getElementById('moves');
const resultBox = document.getElementById('result');
const playerMoveBox = document.getElementById('player-move');
const computerMoveBox = document.getElementById('computer-move');
const outcomeBox = document.getElementById('outcome');
const againButton = document.getElementById('again');
const keyBox = document.getElementById('key');
const verdictBox = document.getElementById('verdict');

let moves = DEFAULT_MOVES;
let round = null;

function showError(message) {
  errorBox.textContent = message;
  errorBox.classList.remove('d-none');
}

function hideError() {
  errorBox.classList.add('d-none');
}

function setMovesEnabled(enabled) {
  for (const button of movesBox.querySelectorAll('button')) {
    button.disabled = !enabled;
  }
}

function renderMoves() {
  movesBox.replaceChildren();
  moves.forEach((name, index) => {
    const column = document.createElement('div');
    column.className = 'col-6 col-md-4';

    const button = document.createElement('button');
    button.type = 'button';
    button.className = 'move-card';
    button.textContent = name;
    button.addEventListener('click', () => choose(index));

    column.append(button);
    movesBox.append(column);
  });
}

async function begin() {
  resultBox.classList.add('d-none');
  againButton.classList.add('d-none');
  renderMoves();
  setMovesEnabled(false);
  hmacBox.textContent = WAITING_TEXT;

  try {
    round = await startRound(moves);
    hmacBox.textContent = round.hmac;
    setMovesEnabled(true);
  } catch (error) {
    hmacBox.textContent = NO_COMMITMENT_TEXT;
    showError(error.message);
    againButton.classList.remove('d-none');
  }
}

function showResult(playerIndex, answer) {
  const cards = movesBox.querySelectorAll('.move-card');
  cards[playerIndex].classList.add('is-chosen');
  cards[answer.computerMove].classList.add('is-computer');

  playerMoveBox.textContent = moves[playerIndex];
  computerMoveBox.textContent = moves[answer.computerMove];
  outcomeBox.textContent = OUTCOME_TEXT[answer.result];
  outcomeBox.className = `outcome outcome-${answer.result}`;

  resultBox.classList.remove('d-none');
  againButton.classList.remove('d-none');
}

async function showVerification(answer) {
  keyBox.textContent = answer.key;
  const verified = await verifyCommitment(answer.key, moves[answer.computerMove], round.hmac);
  verdictBox.textContent = verified ? VERIFIED_TEXT : MISMATCH_TEXT;
  verdictBox.className = `verdict ${verified ? 'verdict-ok' : 'verdict-bad'}`;
}

async function choose(playerIndex) {
  hideError();
  setMovesEnabled(false);

  let answer;
  try {
    answer = await play(round.roundId, playerIndex);
  } catch (error) {
    showError(error.message);
    if (error instanceof ApiError && error.status === STATUS_NOT_FOUND) {
      await begin();
    } else {
      setMovesEnabled(true);
    }
    return;
  }

  showResult(playerIndex, answer);
  await showVerification(answer);
}

againButton.addEventListener('click', () => {
  hideError();
  begin();
});

initSettings({
  getMoves: () => moves,
  onSave: (newMoves) => {
    moves = newMoves;
    hideError();
    begin();
  },
});

begin();

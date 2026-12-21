const NETWORK_ERROR = 'Cannot reach the server. Check your connection and try again.';
const UNKNOWN_ERROR = 'Something went wrong. Please try again.';

export class ApiError extends Error {
  constructor(message, status) {
    super(message);
    this.status = status;
  }
}

async function post(url, body) {
  let response;
  try {
    response = await fetch(url, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body),
    });
  } catch {
    throw new ApiError(NETWORK_ERROR);
  }

  const data = await response.json().catch(() => ({}));
  if (!response.ok) {
    throw new ApiError(data.error ?? UNKNOWN_ERROR, response.status);
  }
  return data;
}

export const startRound = (moves) => post('/api/rounds', { moves });

export const play = (roundId, playerMove) =>
  post(`/api/rounds/${encodeURIComponent(roundId)}/play`, { playerMove });

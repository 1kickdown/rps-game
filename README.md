# Rock Paper Scissors for any odd number of moves

A one-player web game. It starts as classic Rock / Paper / Scissors, but the
rules work for any odd number of moves, not only three.

**Live demo:** _link will be added after deployment_

## How to play

1. Choose a move. The computer shows its move and the result: win, lose or draw.
2. Press **Settings** to change the game:
   - **Add 2 moves** / **Remove 2 moves** change the number of moves (always odd, from 3 to 99).
     New moves get random names such as "Osiris" or "Crimson Atlas".
   - Rename any move.
   - Drag a move by the handle to change the order.
3. **Save** starts a new round with the new set.

## Rules

The moves form a ring. In a list of `n` moves each move beats the next
`(n - 1) / 2` moves and loses to the previous `(n - 1) / 2` moves. The order in
Settings is the only thing that defines who beats whom, so the relation is not
transitive: with Rock, Scissors, Paper, Rock beats Scissors, Scissors beats
Paper and Paper beats Rock.

## Checking that the computer plays fair

The computer picks its move **before** you choose, and proves it did not change it:

1. Before your choice the page shows `HMAC-SHA256(key, computer move)` under
   "Computer committed". The key is secret, so the HMAC does not reveal the move.
2. After your choice the server reveals the key and the page shows it.
3. Your browser computes the HMAC again from the revealed key and the computer's
   move and compares it with the one shown before. The page shows **Verified**
   or **Mismatch**.

You can also check it by hand. The key is a hex string, the message is the
move name in UTF-8:

```bash
printf '%s' "Rock" | openssl dgst -sha256 -mac HMAC -macopt hexkey:<secret key from the page>
```

The result must equal the "Computer committed" value.

## Run it

With .NET 10:

```bash
dotnet run --project RpsGame
```

Then open http://localhost:5077 (set the `PORT` environment variable to use another port).

With Docker:

```bash
docker build -t rps-game .
docker run --rm -e PORT=8080 -p 8080:8080 rps-game
```

Tests (game rules, HMAC, validation, round storage):

```bash
dotnet test RpsGame.Test
```

## How it is built

- `RpsGame/Game` is the game logic: ring rules, HMAC commitment, validation of the moves list, round storage.
- `RpsGame/Program.cs` has two endpoints: `POST /api/rounds` starts a round and returns the HMAC, `POST /api/rounds/{id}/play` plays it and reveals the key.
- `RpsGame/wwwroot` is the page: Bootstrap for the look, SortableJS for drag and drop, and the Web Crypto API for the HMAC check in the browser.
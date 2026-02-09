# First Turn Doubles Test

Open browser console and run this to test Black AI first turn 3:3:

```javascript
// Reset game
resetMatch();

// Set Black as current player
gameState.currentPlayer = 'black';

// Manually trigger AI turn
aiTurn();

// Watch console for:
// - How many times Black moves
// - Debug logs showing dice usage
// - Whether it uses 2nd checker from point 12
```

## Expected Behavior

**Black rolls 3:3 on first turn:**

1. Move 1: Point 12 → 9 (die 0 used, `headMoved = true`)
2. Move 2: Point 9 → 6 (die 1 used)
3. Move 3: Point 6 → 3 (die 2 used)
4. **Move 4: Point 12 → 9** (die 3 used, from 2nd checker) ✅

Should use 4/4 dice, moving 2 checkers.

## Actual Behavior (Bug)

Only uses 3/4 dice, stops after Move 3.

## Why?

Need to check console logs to see:
- Does `hasValidMoves()` return false?
- Is point 12 → 9 considered invalid?
- Is head rule blocking it?

Run and check!

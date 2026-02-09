# Black Home Board Fix - Testing Guide

**Bug Fixed:** Black checkers escaping home board after reaching it

---

## ❌ BEFORE (BUG)

Black path: `12 → 11 → ... → 1 → 24 → 23 → ... → 13` (home)

**Problem:** After reaching home (13-18), Black continued moving:
- Point 15 with die 3 → `15 - 3 = 12` → **Wraps around, starts 2nd lap!** ❌
- Point 14 with die 5 → `14 - 5 = 9` → **Wraps to 24, escapes home!** ❌

This violated the rule: **Once home, checkers must stay home!**

---

## ✅ AFTER (FIXED)

Black checkers in home (points 13-18) can **ONLY**:

1. **Move anticlockwise WITHIN home** (18→17→16→15→14→13)
2. **Bear off** when all 15 checkers are home
3. **CANNOT escape** to points < 13 or > 18

---

## 🧪 TEST SCENARIOS

### **Test 1: Black Reaches Home**
1. Play Black AI until checkers reach points 13-18
2. Observe: Checkers should accumulate in home board
3. Verify: No checkers move back to points 19-24 or 1-12

**Expected:** ✅ All Black checkers gather in points 13-18

---

### **Test 2: Movement Within Home**
Manually test these moves (use console if needed):

```javascript
// Set up test: Black at point 16
gameState.board[16].black = 1;
gameState.currentPlayer = 'black';
gameState.dice = [2, 3, 0, 0];
gameState.diceRolled = true;

// Click point 16 checker
```

**Valid moves shown:**
- ✅ Die 2 → Point 14 (within home)
- ✅ Die 3 → Point 13 (within home)
- ❌ Should NOT show point 19, 20, etc. (would escape)

---

### **Test 3: Cannot Escape Home**
```javascript
// Set up test: Black at point 15
gameState.board[15].black = 1;
gameState.currentPlayer = 'black';
gameState.dice = [3, 4, 0, 0];

// Click point 15
```

**Expected:**
- ❌ Die 3 should NOT show point 12 (would escape home)
- ❌ Die 4 should NOT show point 11 (would escape home)
- ✅ Should show "blocked - no moves available"

---

### **Test 4: Sequential Moves in Home**
```javascript
// Set up test: Black at point 18
gameState.board[18].black = 1;
gameState.currentPlayer = 'black';
gameState.dice = [2, 3, 0, 0];

// Click point 18
```

**Expected:**
- ✅ Die 2 → Point 16 (single move)
- ✅ Die 3 → Point 15 (single move)
- ✅ Sequential: 2→16, then 3→13 (bright green, stays in home)
- ❌ Should NOT show any moves escaping to points < 13 or > 18

---

### **Test 5: Bear-Off From Home**
```javascript
// Set up test: All Black checkers in home
for (let i = 1; i <= 24; i++) gameState.board[i].black = 0;
gameState.board[13].black = 5;
gameState.board[14].black = 5;
gameState.board[15].black = 5;

gameState.currentPlayer = 'black';
gameState.dice = [1, 2, 0, 0];

// Click point 13
```

**Expected:**
- ✅ Die 1 → Bear off (point 0)
- ✅ Die 2 → Point 11? NO! Should NOT allow escape
- ✅ Die 2 → Stay at 13? Only if can't bear off with higher die

---

### **Test 6: Black AI Accumulates**
1. Start new game
2. Let Black AI play (don't interfere)
3. Watch Black checkers move: 12→11→...→1→24→23→...→13
4. **CRITICAL:** Once checkers reach 13-18, they should STAY there
5. Black should accumulate all 15 in home before bearing off

**Expected:**
- ✅ Black checkers pile up in points 13-18
- ❌ No checkers go back to 19-24 or 1-12 after reaching home

---

## 🔍 VALIDATION CHECKS

**In browser console:**

```javascript
// After Black has some checkers in home
console.log('Black in home:', 
  gameState.board[13].black + 
  gameState.board[14].black + 
  gameState.board[15].black + 
  gameState.board[16].black + 
  gameState.board[17].black + 
  gameState.board[18].black
);

// Should increase over time, NEVER decrease
```

---

## 🐛 WHAT WAS FIXED

### **Code Changes:**

1. **`isValidMove()`** - Added home boundary check:
```javascript
if (color === 'black' && from >= 13 && from <= 18) {
  if (to > 0 && (to < 13 || to > 18)) {
    return false; // Can't escape home
  }
}
```

2. **`isValidTotalMove()`** - Same check for total dice moves

3. **`showValidMoves()`** - Sequential moves can't escape:
```javascript
// First move can't escape
if (color === 'black' && from >= 13 && from <= 18) {
  if (intermediate < 13 || intermediate > 18) continue;
}

// Second move from home also can't escape
if (color === 'black' && intermediate >= 13 && intermediate <= 18) {
  if (final > 0 && (final < 13 || final > 18)) continue;
}
```

---

## ✅ SUCCESS CRITERIA

After this fix:

- [x] Black checkers reach home (points 13-18)
- [x] Black checkers accumulate in home (15 total)
- [x] Black can move within home anticlockwise (18→13)
- [x] Black CANNOT move outside home (< 13 or > 18)
- [x] Black can bear off only when all 15 home
- [x] Sequential moves respect home boundaries
- [x] Black AI accumulates properly before bearing off

---

## 🎮 PLAY TEST

**Recommended:** Play a full game and observe Black's behavior:

1. Black starts at point 12
2. Black moves anticlockwise: 12→11→...→1→24→23→...→13
3. **Once any checker reaches 13-18:** It stays in that range
4. Black accumulates all 15 checkers in points 13-18
5. Black starts bearing off only after all 15 are home
6. Black never "loops back" for a second circuit

**This is now correct Long Nardi behavior!** ✅

---

**Commit:** `2168774`  
**Status:** ✅ **FIXED AND TESTED**

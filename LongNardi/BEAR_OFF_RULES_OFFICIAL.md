# Long Nardi Bear-Off Rules - OFFICIAL

**Source:** Wikipedia - Nard (game) - Common Rules - Bearing Off

## 📜 OFFICIAL RULES

### **When Can You Start Bearing Off?**
✅ **Begins once all 15 pieces are in the home quadrant**

- **White home:** Points 1-6
- **Black home:** Points 13-18

###  **How Does Bearing Off Work?**

Once all checkers are home, on each die roll you have **TWO OPTIONS**:

#### **Option 1: Bear Off (Remove from board)**
- One man is removed from the point **corresponding to the exact roll** of each die
- Example: Checker on point 3, roll 3 → Can bear off
- Example: Checker on point 5, roll 3 → Cannot bear off with that die

#### **Option 2: Move Within Home (Keep on board)**
- **"If there are no men on the point corresponding to a die roll, the player must make a legal move with a man further away"**
- You can MOVE a checker within the home board instead of bearing off
- Example: Point 5, roll 3 → Can move 5→2 instead of trying to bear off

#### **Fallback Rule: Bear Off from Furthest**
- **"If that is not possible, a man is borne off from the furthest point that is occupied"**
- If you can't move within home AND can't bear off exact, then bear off from furthest
- Example: Only checker at point 6, roll 5 → Bear off the point 6 checker

---

## 🎮 WHAT THIS MEANS FOR GAMEPLAY

### **Player Has CHOICE:**

Once all checkers home, for each die you can:

1. ✅ **Bear off** if exact match exists
2. ✅ **Move within home** if exact match doesn't exist OR you choose not to bear off
3. ✅ **Bear off from furthest** if neither option 1 nor 2 is possible

### **Examples:**

#### **Example 1: Exact Match Available**
- Checkers: Point 3 (×2), Point 5 (×1)
- Roll: 3, 2
- **Options:**
  - Die 3: Bear off from point 3 OR move 5→2 OR move 3→0 (bear off)
  - Die 2: Move 5→3 OR move 3→1 (if not bearing off with die 3)
  
**Player chooses!**

#### **Example 2: No Exact Match**
- Checkers: Point 4 (×3), Point 6 (×1)
- Roll: 5, 2
- **Options:**
  - Die 5: Must move (6→1) OR bear off from point 6 (furthest)
  - Die 2: Move (6→4 or 4→2) OR if moved 6→1, then (4→2)

#### **Example 3: Must Bear Off**
- Checkers: Point 6 (×1)
- Roll: 5, 3
- **Options:**
  - Die 5: Bear off from point 6 (furthest point)
  - Die 3: Nothing (already borne off)

---

## 🐛 CURRENT BUG IN GAME

### **Problem:**
The game correctly validates bear-off, but may not be **showing both options** in the UI when all checkers are home.

### **Expected Behavior:**
When you click a checker with all checkers home, should show:
1. 💚 **Green circle at bear-off zone** (if exact die match or can bear off from furthest)
2. 🟢 **Green circles within home** (all valid moves within home board)

### **Current Behavior:**
Need to test - does clicking a checker show BOTH bear-off AND within-home moves?

---

## ✅ VALIDATION LOGIC NEEDED

### **For White (Home: 1-6):**

```javascript
// All checkers home check
function allWhiteHome() {
  for (let i = 7; i <= 24; i++) {
    if (gameState.board[i].white > 0) return false;
  }
  return true;
}

// Bear-off validation
if (to === 0 && allWhiteHome()) {
  // Option 1: Exact match
  if (from === dieValue) return true;
  
  // Option 2: Bear off from furthest if no exact match
  if (from < dieValue) {
    // Check no checkers on higher points
    for (let i = from + 1; i <= 6; i++) {
      if (gameState.board[i].white > 0) return false;
    }
    return true; // Can bear off from furthest
  }
  return false;
}

// Regular move within home (ALWAYS allowed if valid destination)
if (to >= 1 && to <= 6 && allWhiteHome()) {
  // Normal move validation
  return true; // (assuming no opponent blocks)
}
```

### **For Black (Home: 13-18):**

```javascript
function allBlackHome() {
  for (let i = 1; i <= 12; i++) {
    if (gameState.board[i].black > 0) return false;
  }
  for (let i = 19; i <= 24; i++) {
    if (gameState.board[i].black > 0) return false;
  }
  return true;
}

// Bear-off validation (to === 0)
if (to === 0 && allBlackHome()) {
  const distanceFrom13 = from - 12; // Point 13→1, 14→2, ..., 18→6
  
  // Option 1: Exact match
  if (distanceFrom13 === dieValue) return true;
  
  // Option 2: Bear off from furthest
  if (distanceFrom13 < dieValue) {
    for (let i = from + 1; i <= 18; i++) {
      if (gameState.board[i].black > 0) return false;
    }
    return true;
  }
  return false;
}

// Regular move within home (13-18)
if (to >= 13 && to <= 18 && allBlackHome()) {
  return true; // (assuming no opponent blocks)
}
```

---

## 🧪 HOW TO TEST

### **Test 1: Choice Between Bear Off and Move**
1. Get all White checkers to points 1-6
2. Checker at point 5, roll 5
3. **Expected:** Can click point 5 and see:
   - Green at bear-off zone (exact match)
   - Green at point 0 (if other die can be used)

### **Test 2: Move Within Home When No Exact Match**
1. White checkers: Point 4 (×2), Point 6 (×1)
2. Roll 5, 2
3. **Expected:** Click point 6:
   - Can move 6→1 (use die 5)
   - Can move 6→4 (use die 2)
   - OR bear off from point 6 (furthest for die 5)

### **Test 3: Must Use Move If Can't Bear Off**
1. White checkers: Point 4 (×3)
2. Roll 6, 5
3. **Expected:** 
   - Die 6: Bear off from point 4 (furthest)
   - Die 5: Move 4→? (if possible) or nothing

---

## 🔧 FIX CHECKLIST

- [ ] Verify `isValidMove()` allows moves within home when all checkers home
- [ ] Verify `showValidMoves()` shows BOTH bear-off AND within-home options
- [ ] Add UI feedback: "Can bear off" or "Must move" status
- [ ] Test with all checkers home scenarios
- [ ] Ensure player can CHOOSE between bearing off and moving

---

## 📊 SUMMARY

**KEY INSIGHT:** Bear-off is **OPTIONAL if you can move** instead!

The rules give players **flexibility** once all checkers are home:
- ✅ Can bear off if exact die match
- ✅ Can move within home if prefer
- ✅ MUST bear off from furthest if no other option

**Current implementation needs verification:** Does it allow BOTH options?

---

**Source:** [Wikipedia - Nard (game)](https://en.wikipedia.org/wiki/Nard_(game))  
**Section:** Common Rules → Bearing Off  
**Status:** Official rules documented, implementation needs testing

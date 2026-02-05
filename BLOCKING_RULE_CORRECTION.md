# CORRECTION: Blocking Rule Clarification

**Date:** 2026-02-04  
**Correction:** Single opponent checker blocks a point

---

## The Confusion

Earlier documentation stated "2+ checkers block a point" - this was **INCORRECT** for the basic landing rule.

## Correct Rules

### 1. Basic Landing Rule (CORRECTED)
**ANY opponent checker (1+) blocks a point.**

```
If opponent has 1+ checkers on point X:
  → You CANNOT land on point X
  → Point is BLOCKED for you
```

**Code Fix:**
```csharp
// OLD (WRONG):
if (opponentCount >= 2) // blocked

// NEW (CORRECT):
if (opponentCount >= 1) // blocked
```

### 2. Creating a Block/Prime (STILL CORRECT)
**You need 2+ of YOUR OWN checkers to create a block.**

```
If you have 2+ checkers on point X:
  → Point is BLOCKED for opponent
  → Contributes to a "prime" (6 consecutive blocked points)
```

## Key Distinction

| Scenario | Requirement | Effect |
|----------|-------------|--------|
| **Landing on point** | Opponent has 0 checkers | Can land |
| **Landing on point** | Opponent has 1+ checkers | **CANNOT land** |
| **Creating a block** | You have 2+ checkers | Point blocked for opponent |
| **Bridge rule** | 6 consecutive points with 2+ of your checkers | Prime created |

## Examples

**Example 1: Single checker blocks**
- White has 1 checker on point 20
- Black cannot land on point 20 (blocked by 1 white checker)

**Example 2: Creating a block**
- White has 2 checkers on point 20
- Black cannot land on point 20 (blocked)
- Point 20 counts toward a 6-point prime

**Example 3: Coexistence is IMPOSSIBLE**
- White has checkers on point 20
- Black CANNOT have checkers on point 20
- They never coexist on same point

## Files Updated

- ✅ `BoardState.cs` - Line 29: Changed `Count >= 2` to `Count >= 1`
- ✅ `demo.html` - Fixed blocking check
- ✅ `demo-fixed.html` - Fixed blocking check
- ✅ `demo-final.html` - Fixed blocking check

## Rule Summary

**"No hitting" means:**
1. No checker is ever hit to the bar
2. Checkers NEVER coexist on the same point
3. Single opponent checker = complete block
4. To create strategic blocks: 2+ of your own checkers

---

*Correction applied 2026-02-04*

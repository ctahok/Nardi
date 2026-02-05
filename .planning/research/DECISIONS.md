# Design Decision Log

**Project:** Long Nardi Mobile Game  
**Date:** 2026-02-04  
**Decision ID:** DEC-001

---

## Decision: Simplify Win Types

### Context
Traditional Long Nardi has three win types:
- Normal (1x) - standard win
- Mars (2x) - opponent has 0 borne off
- Oin (3x) - opponent has 0 borne off AND checkers in winner's home

### Decision
**Simplify to two win types:**
- Normal (1x)
- Mars (3x) - *increased from 2x*
- **Remove Oin entirely**

### Rationale

**1. Simplicity**
- Two options easier to understand than three
- Reduces cognitive load during gameplay
- Clearer distinction between win types

**2. Mars More Rewarding**
- Increasing Mars from 2x to 3x makes dominant wins feel more significant
- Compensates for removing Oin
- Still incentivizes preventing opponent from bearing off

**3. Edge Case Confusion**
- Oin requires tracking if opponent has checkers in winner's home
- Creates ambiguity: "Does this count as Mars or Oin?"
- Simpler rule: 0 borne off = Mars (period)

**4. Competitive Balance**
- 3x Mars still significant reward for dominant win
- Normal wins (1x) maintain standard progression
- ELO calculations simpler with two tiers

### Impact

**On Gameplay:**
- No change to core mechanics
- Win detection simpler (just check opponent bear-off count)
- Mars more satisfying (3x feels substantial)

**On Code:**
- Remove Oin detection logic
- Update WinDetector.cs
- Update ELO calculations (1x vs 3x instead of 1x/2x/3x)
- Simplify win type UI

**On Documentation:**
- Tutorial simpler to explain
- Rules screen cleaner
- Less confusion for new players

### Trade-offs

**Pros:**
+ Easier to learn
+ Clearer scoring
+ Simpler UI
+ Faster win detection
+ More satisfying Mars (3x)

**Cons:**
- Less granularity in scoring
- Deviation from traditional rules (may purists)
- Loses "perfect game" distinction (Oin was rare achievement)

### Verification

**Acceptance Criteria:**
- [ ] WinDetector only returns Normal or Mars
- [ ] Mars awards 3x points (not 2x)
- [ ] UI shows only two win type badges
- [ ] Tutorial explains simplified scoring
- [ ] ELO calculator uses 1x/3x multipliers

### Implementation Notes

Files to update:
1. `WinDetector.cs` - Remove Oin check, change Mars to 3x
2. `ELOCalculator.cs` - Update multipliers (1x, 3x)
3. `MatchEndController.cs` - Remove Oin UI
4. `TutorialController.cs` - Simplified explanation
5. `GameEnums.cs` - Remove WinType.Oin

### Decision Status
✅ **APPROVED** - Simplified scoring improves UX

### Related Decisions
- ELO K-factor remains 32 (standard)
- Mars multiplier: 1.5x K-factor (so 3x point gain)

---

**Decision Owner:** Product Manager  
**Stakeholders:** Tech Lead, UI/UX Designer  
**Date Approved:** 2026-02-04

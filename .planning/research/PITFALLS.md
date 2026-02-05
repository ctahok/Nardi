# Domain Pitfalls Research

**Domain:** Long Nardi (Azerbaijani Backgammon)  
**Date:** 2026-02-04  
**Source:** Competitor Analysis, User Reviews, Rule Validation

---

## Critical Pitfalls (Cause Rewrites)

Mistakes that cause major issues or reputation damage.

### Pitfall 1: Incorrect Rules Implementation

**What Goes Wrong:**
- Wrong starting positions (not 15 on head)
- Missing Head Rule enforcement
- Wrong movement direction (clockwise instead of counter-clockwise)
- Hitting allowed (Long Nardi has no hitting!)
- Wrong win conditions

**Why It Happens:**
- Confusing Long Nardi with standard backgammon
- Using generic backgammon logic
- Not validating against official sources
- Copying competitor who also has it wrong

**Consequences:**
- Negative reviews from experts
- Reputation damage
- Must rewrite core logic
- Loss of trust

**Prevention:**
- ✅ Study official rulebooks (bkgm.com, Wikipedia)
- ✅ Validate with native Azerbaijani players
- ✅ Write Gherkin scenarios before coding
- ✅ Create rule compliance tests

**Detection:**
- Check: Does White start with 15 on point 24?
- Check: Does Black start with 15 on point 12?
- Check: Can checkers coexist on same point?
- Check: Is Head Rule enforced (1 per turn)?
- Check: Is Bridge Rule enforced (no 6-prime trap)?

---

### Pitfall 2: Broken Multiplayer Synchronization

**What Goes Wrong:**
- Players see different board states
- Moves appear/disappear
- Desync after reconnection
- Cheating possible (client-authoritative)

**Why It Happens:**
- Client-authoritative architecture
- No server validation
- Poor state management
- Race conditions

**Consequences:**
- Games unplayable
- Competitive unfair
- Abandoned by users
- Server costs wasted

**Prevention:**
- ✅ Use server-authoritative architecture (Photon Fusion Server Mode)
- ✅ Validate all moves server-side
- ✅ State checksums
- ✅ Rollback on invalid moves

**Detection:**
- Monitor: Desync reports
- Monitor: Move validation failures
- Monitor: User complaints about "cheating"
- Test: Lag simulation tests

---

### Pitfall 3: Cultural Appropriation / Insensitivity

**What Goes Wrong:**
- Wrong carpet patterns (Turkish instead of Azerbaijani)
- Wrong music (Arabic instead of Mugham)
- Wrong terminology
- Stereotypical imagery

**Why It Happens:**
- Not researching cultural specifics
- Using generic "Middle Eastern" assets
- Assuming all Muslim cultures are similar
- Cost-cutting on authentic content

**Consequences:**
- Negative reviews from target audience
- Social media backlash
- Reputation damage
- Lost market opportunity

**Prevention:**
- ✅ Research specific Azerbaijani culture
- ✅ Use authentic carpet patterns (Guba, Karabakh, Shirvan, Tabriz)
- ✅ Use Mugham music (Tar, Ney instruments)
- ✅ Consult with Azerbaijani cultural expert

**Detection:**
- Review: Comments about authenticity
- Review: Ratings from Azerbaijan
- Review: Social media mentions

---

### Pitfall 4: Poor AI That Cheats or Is Too Dumb

**What Goes Wrong:**
- AI makes illegal moves
- AI "sees" player dice (cheating)
- AI is too easy (boring) or too hard (frustrating)
- AI takes too long to think

**Why It Happens:**
- Using random moves
- Not implementing proper game tree
- No difficulty levels
- No playtesting

**Consequences:**
- Single player mode useless
- Users uninstall
- Negative reviews
- Low retention

**Prevention:**
- ✅ Implement proper AI with lookahead
- ✅ Multiple difficulty levels (5-8)
- ✅ AI only knows public info (not player's dice)
- ✅ Make human-like mistakes on lower levels

**Detection:**
- Monitor: Single player session length
- Monitor: AI difficulty complaints
- Test: Win rate vs AI at each level

---

## Moderate Pitfalls (Cause Delays)

Mistakes that cause delays or technical debt.

### Pitfall 5: Bad UI/UX Design

**What Goes Wrong:**
- Board too cluttered
- Checkers hard to select on mobile
- Valid moves not clearly shown
- Dice physics feel wrong

**Why It Happens:**
- Not testing on real devices
- Cluttered design
- Poor touch targets (<44pt)
- No UX designer involvement

**Consequences:**
- User frustration
- Accidental moves
- Low retention
- Negative reviews

**Prevention:**
- ✅ Follow mobile UI guidelines (44pt minimum touch targets)
- ✅ Clear move highlighting
- ✅ Smooth animations
- ✅ Device testing (small and large screens)

---

### Pitfall 6: Monetization That Kills Engagement

**What Goes Wrong:**
- Ads interrupt gameplay
- Pay-to-win mechanics
- Expensive IAP ($10+)
- Energy/lives system

**Why It Happens:**
- Short-term revenue focus
- Copying casino games
- Pressure from investors
- Not understanding board game players

**Consequences:**
- User churn
- Bad reviews
- Low ratings
- Uninstalled

**Prevention:**
- ✅ Ads only between games (not during)
- ✅ Cosmetics only (no gameplay advantage)
- ✅ Affordable IAP ($0.99-$4.99)
- ✅ Unlimited free play

---

### Pitfall 7: Performance Issues

**What Goes Wrong:**
- Frame rate drops (<30 FPS)
- Long load times (>5s)
- Battery drain (>10%/hour)
- Crashes on low-end devices

**Why It Happens:**
- Not optimizing assets
- Too many particles
- No object pooling
- Not testing on low-end devices

**Consequences:**
- Users uninstall
- Bad reviews
- Low ratings
- Poor retention

**Prevention:**
- ✅ Target 60 FPS
- ✅ Load time <3s
- ✅ Battery <8%/hour
- ✅ Test on low-end Android devices

---

### Pitfall 8: No Offline Mode

**What Goes Wrong:**
- App requires internet always
- Can't play on airplane
- Single player blocked offline
- Saves lost on disconnect

**Why It Happens:**
- Always-online design
- DRM concerns
- Poor offline architecture

**Consequences:**
- Lost users in low-connectivity regions
- Bad reviews
- Uninstalled

**Prevention:**
- ✅ Single player works offline
- ✅ Local multiplayer works offline
- ✅ Cache online features
- ✅ Sync when reconnected

---

## Minor Pitfalls (Fixable Issues)

Mistakes that cause annoyance but are fixable.

### Pitfall 9: Poor Tutorial

**What Goes Wrong:**
- No tutorial
- Forced, unskippable tutorial
- Too much text
- Doesn't teach Long Nardi specifics

**Fix:**
- Make optional and skippable
- Interactive, not text-heavy
- Cover Head Rule and Bridge Rule specifically

---

### Pitfall 10: No Statistics

**What Goes Wrong:**
- No tracking of wins/losses
- No ELO history
- No improvement metrics

**Fix:**
- Add stats dashboard
- Show win rate, best streak
- Track ELO over time

---

### Pitfall 11: Missing Accessibility

**What Goes Wrong:**
- No colorblind mode
- Text too small
- No sound captions
- High battery drain

**Fix:**
- Colorblind mode (blue/orange checkers)
- Font size options
- Power save mode

---

## Phase-Specific Warnings

| Phase Topic | Likely Pitfall | Mitigation |
|-------------|---------------|------------|
| **Rule Implementation** | Wrong starting positions | Validate with Gherkin scenarios |
| **Multiplayer** | Client-authoritative (cheating) | Use server-authoritative |
| **AI** | Too easy/too hard/cheats | 5 difficulty levels, proper game tree |
| **Theming** | Wrong cultural elements | Azerbaijani consultant review |
| **Monetization** | Pay-to-win mechanics | Cosmetics only |
| **Performance** | FPS drops on old devices | Test on low-end Android |
| **Launch** | No offline mode | Build offline-first |

---

## Real-World Examples

### Competitor Mistakes Found:

**App: "Backgammon Free"**
- Issue: No Long Nardi rules (only standard backgammon)
- Result: Negative reviews from users expecting Long Nardi

**App: "Narde - Long Backgammon"**
- Issue: Weak AI (random moves)
- Result: Users complain "AI is too dumb, no challenge"

**App: "Long Narde" (Android)**
- Issue: Generic theme (not culturally specific)
- Result: Missed opportunity for differentiation

**App: Generic Backgammon Apps**
- Issue: Aggressive ads (interstitials during games)
- Result: 1-star reviews, uninstalled

---

## Prevention Checklist

Before each phase, verify:

### Pre-Development:
- [ ] Rules validated with 3+ sources
- [ ] Cultural elements reviewed by native
- [ ] Architecture supports server-authoritative
- [ ] Monetization strategy is ethical

### During Development:
- [ ] Unit tests for all rule validations
- [ ] AI tested at each difficulty level
- [ ] Performance profiling on low-end device
- [ ] UI tested on smallest screen size

### Pre-Launch:
- [ ] Native players validate rules
- [ ] Cultural consultant approves theming
- [ ] Load testing with 100+ concurrent games
- [ ] Offline mode fully functional
- [ ] Tutorial covers Long Nardi specifics

---

## Recovery Strategies

### If Rules Are Wrong Post-Launch:
1. Acknowledge issue publicly
2. Deploy hotfix immediately
3. Compensate affected users
4. Update rule compliance tests

### If Multiplayer Is Broken:
1. Enable maintenance mode
2. Fix server-authoritative issues
3. Rollback to last stable version if needed
4. Extensive testing before re-enable

### If Cultural Issues Arise:
1. Listen to community feedback
2. Consult with cultural experts
3. Update assets quickly
4. Public apology if appropriate

---

## Sources

- Reddit r/backgammon: Common complaints about apps
- App Store reviews: 1-2 star reviews mention these issues
- BoardGameGeek forums: Expert rule discussions
- Cultural consultants: Azerbaijani community feedback
- Photon documentation: Common multiplayer pitfalls

---

**Confidence Level:** HIGH - These pitfalls are documented in competitor reviews and industry best practices.

**Action Required:** Review this list before each development phase.


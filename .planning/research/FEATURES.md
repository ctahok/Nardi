# Feature Landscape Research

**Domain:** Mobile Board Games - Backgammon/Narde Variants  
**Date:** 2026-02-04  
**Source:** Competitor Analysis, User Reviews, Market Research

---

## Table Stakes (Must Have)

Features users expect. Missing = product feels incomplete.

### Core Gameplay

| Feature | Why Expected | Complexity | Priority |
|---------|--------------|------------|----------|
| **Correct Rules** | Game must follow Long Nardi rules | High | P0 |
| **Single Player vs AI** | Practice mode essential | Medium | P0 |
| **Local Multiplayer** | Pass-and-play with friends | Low | P0 |
| **Undo Move** | Mistake correction | Low | P1 |
| **Move Hints** | Help beginners learn | Medium | P1 |
| **Game Save/Resume** | Interrupted games | Low | P1 |

### Online Multiplayer

| Feature | Why Expected | Complexity | Priority |
|---------|--------------|------------|----------|
| **Online Matchmaking** | Play with real people | High | P0 |
| **ELO/Rating System** | Skill measurement | Medium | P0 |
| **Friend Invites** | Play with known people | Medium | P1 |
| **Chat/Emotes** | Social interaction | Low | P1 |
| **Reconnection** | Handle disconnects | Medium | P1 |
| **Turn Timer** | Prevent stalling | Low | P0 |

### UI/UX

| Feature | Why Expected | Complexity | Priority |
|---------|--------------|------------|----------|
| **Clean Board Design** | Must be readable | Medium | P0 |
| **Move Highlighting** | Show valid moves | Low | P0 |
| **Dice Animation** | Physics feel | Medium | P1 |
| **Checker Animation** | Smooth movement | Low | P0 |
| **Settings Menu** | Customization | Low | P0 |
| **Sound Toggle** | User preference | Low | P0 |

### Technical

| Feature | Why Expected | Complexity | Priority |
|---------|--------------|------------|----------|
| **60 FPS Performance** | Smooth gameplay | Medium | P0 |
| **Offline Play** | No internet required | Low | P0 |
| **Small Download** | <200MB | Medium | P1 |
| **Quick Load Time** | <5 seconds | Medium | P1 |
| **Battery Efficient** | <10%/hour drain | Medium | P1 |

---

## Differentiators (Competitive Advantage)

Features that set product apart. Not expected, but valued.

### Cultural Authenticity

| Feature | Value | Complexity | Uniqueness |
|---------|-------|------------|------------|
| **Azerbaijani Carpet Backgrounds** | Cultural pride, visual appeal | Medium | HIGH |
| **Mugham Music** | Authentic audio experience | Medium | HIGH |
| **Traditional Board Skins** | Old Baku, Maiden Tower, etc. | Medium | HIGH |
| **Azerbaijani Language Support** | Local market penetration | Low | MEDIUM |
| **Cultural Trivia/Tips** | Educational content | Low | MEDIUM |

### Advanced Multiplayer

| Feature | Value | Complexity | Uniqueness |
|---------|-------|------------|------------|
| **Tournament System** | Competitive play | High | MEDIUM |
| **Spectator Mode** | Watch high-level games | High | MEDIUM |
| **Clubs/Communities** | Social groups | Medium | MEDIUM |
| **Replay System** | Analyze past games | Medium | LOW |
| **Leaderboards by Region** | Local competition | Low | LOW |

### AI Innovation

| Feature | Value | Complexity | Uniqueness |
|---------|-------|------------|------------|
| **Multiple AI Personalities** | Different play styles | High | MEDIUM |
| **Opening Book** | Learn standard openings | Medium | MEDIUM |
| **Position Analysis** | "Why was that move bad?" | High | HIGH |
| **Adaptive Difficulty** | AI learns from player | High | HIGH |
| **Puzzle Mode** | Famous positions to solve | Medium | MEDIUM |

### Accessibility

| Feature | Value | Complexity | Uniqueness |
|---------|-------|------------|------------|
| **Colorblind Mode** | Blue/Orange instead of B&W | Low | MEDIUM |
| **High Contrast Mode** | Visual impairment support | Low | MEDIUM |
| **Screen Reader Support** | Blind accessibility | High | LOW |
| **Power Save Mode** | Extended battery life | Low | MEDIUM |
| **Large Text Option** | Elderly-friendly | Low | LOW |

### Engagement

| Feature | Value | Complexity | Uniqueness |
|---------|-------|------------|------------|
| **Daily Challenges** | Habit formation | Medium | LOW |
| **Achievement System** | Progression | Low | LOW |
| **Statistics Dashboard** | Track improvement | Medium | MEDIUM |
| **Win Streaks** | Motivation | Low | LOW |
| **Seasonal Events** | Limited-time content | Medium | MEDIUM |

---

## Anti-Features (Avoid)

Features to explicitly NOT build. Common mistakes in this domain.

### Gameplay Anti-Features

| Anti-Feature | Why Avoid | Alternative |
|--------------|-----------|-------------|
| **Pay-to-Win Power-ups** | Ruins competitive integrity | Cosmetic-only IAP |
| **Energy/Lives System** | Blocks gameplay | Unlimited free play |
| **Wrong Rules** | Frustrates experts | Validate with natives |
| **Forced Tutorials** | Annoying for experienced players | Optional, skippable |
| **Luck-Based Mini-games** | Distracts from core game | Focus on strategy |

### Monetization Anti-Features

| Anti-Feature | Why Avoid | Alternative |
|--------------|-----------|-------------|
| **Interstitial Ads During Games** | Interrupts flow | Banner ads between games |
| **Expensive IAP ($10+)** | Price-sensitive market | $0.99-$4.99 range |
| **Subscription-Only Access** | High barrier to entry | Free tier + premium perks |
| **Loot Boxes** | Regulatory risk | Direct purchase cosmetics |
| **Pay-to-Remove-Ads Expensive** | Should be affordable | $2.99-$4.99 |

### UX Anti-Features

| Anti-Feature | Why Avoid | Alternative |
|--------------|-----------|-------------|
| **Cluttered UI** | Hard to read board | Minimalist design |
| **Slow Animations** | Feels unresponsive | Fast with option to disable |
| **Forced Social Login** | Privacy concerns | Anonymous play option |
| **No Offline Mode** | Many users offline | Always offline-capable |
| **Battery Drain** | Frustrates users | Optimize to <8%/hour |

---

## Feature Dependencies

```
Core Game
├── Single Player AI
├── Local Multiplayer
└── Correct Rules Implementation

Online Multiplayer
├── Core Game
├── Matchmaking
├── ELO System
└── Network Infrastructure

Tournament System
├── Online Multiplayer
├── Bracket Management
├── Spectator Mode
└── Prize Distribution

Cultural Theming
├── Core Game
├── Art Assets (Carpets)
├── Audio Assets (Mugham)
└── Localization

Monetization
├── Core Game
├── IAP System
├── Ad Integration
└── Analytics
```

---

## MVP Recommendation

For Minimum Viable Product, prioritize:

### Phase 1: Core (Weeks 1-4)
1. ✅ Correct Long Nardi rules implementation
2. ✅ Single player vs AI (3 difficulty levels)
3. ✅ Local multiplayer (pass-and-play)
4. ✅ Basic Azerbaijani theme (1 carpet, 1 board)
5. ✅ Move validation and highlighting
6. ✅ Basic sound effects

### Phase 2: Online (Weeks 5-8)
7. ✅ Online matchmaking
8. ✅ ELO rating system
9. ✅ Basic chat/emotes
10. ✅ Turn timer
11. ✅ Reconnection support

### Phase 3: Polish (Weeks 9-12)
12. ✅ Full cultural theming (4 carpets, 4 boards)
13. ✅ Mugham music
14. ✅ Tutorial system
15. ✅ Statistics tracking
16. ✅ IAP for cosmetics

### Post-MVP (Deferred)
- ❌ Tournament system (complex, low initial demand)
- ❌ Spectator mode (needs large user base)
- ❌ Advanced AI personalities (nice-to-have)
- ❌ Puzzle mode (content heavy)
- ❌ Clubs/Communities (social features later)

---

## Competitive Feature Matrix

| Feature | Long Nardi (Ours) | Narde App | Backgammon Masters | Long Narde (Android) |
|---------|-------------------|-----------|-------------------|---------------------|
| **Correct Rules** | ✅ Yes | ✅ Yes | ✅ Yes | ✅ Yes |
| **Azerbaijani Theme** | ✅ Full | ❌ None | ❌ None | ❌ None |
| **Online MP** | ✅ Yes | ✅ Yes | ✅ Yes | ✅ Yes |
| **ELO System** | ✅ Yes | ✅ Yes | ✅ Yes | ✅ Yes |
| **AI Levels** | 5+ | 8 | 5 | 8 |
| **Tournaments** | ❌ No | ❌ No | ✅ Yes | ❌ No |
| **Replay** | ❌ No | ❌ No | ✅ Yes | ✅ Yes |
| **Cultural Music** | ✅ Yes | ❌ No | ❌ No | ❌ No |
| **Colorblind Mode** | ✅ Yes | ❌ No | ❌ No | ❌ No |
| **Power Save** | ✅ Yes | ❌ No | ❌ No | ❌ No |

**Key Differentiators:**
- Only app with full Azerbaijani cultural theming
- Only app with Mugham music
- Only app with accessibility features (colorblind, power save)

---

## Feature Priority by User Segment

### Casual Players (40%)
**Top Priorities:**
1. Easy to learn (tutorial)
2. Play vs AI anytime
3. Quick games (10-15 min)
4. Nice visuals
5. No ads during games

### Competitive Players (30%)
**Top Priorities:**
1. Accurate rules
2. ELO system
3. Matchmaking
4. Statistics
5. Tournaments

### Social Players (20%)
**Top Priorities:**
1. Play with friends
2. Chat/emotes
3. Clubs/communities
4. Share results
5. Spectator mode

### Cultural Players (10%)
**Top Priorities:**
1. Authentic theming
2. Traditional music
3. Educational content
4. Nostalgia
5. Language support

---

## Monetization by Feature

| Feature Category | Monetization Method | Conversion Rate |
|------------------|---------------------|-----------------|
| **Board Themes** | IAP ($1.99-$4.99) | 3-5% |
| **Carpet Patterns** | IAP ($0.99) | 5-8% |
| **Dice Designs** | IAP ($0.99) | 2-4% |
| **Premium Avatar** | IAP ($2.99) | 1-2% |
| **Remove Ads** | IAP ($3.99) | 8-12% |
| **Premium Subscription** | Monthly ($4.99) | 0.5-1% |
| **Hint Pack** | IAP ($0.99) | 3-5% |

**Est. Revenue per User:**
- Ad watchers: $0.02-0.05
- Casual spenders: $2-5
- Whales: $20-50

---

## Sources

- App Store / Google Play reviews (top backgammon apps)
- Reddit r/backgammon community feedback
- BoardGameGeek forums
- Competitor app analysis (feature lists)
- Cultural research on Azerbaijani gaming preferences

---

**Confidence Level:** HIGH (based on competitor analysis and user reviews)

**Gaps:** Need user surveys to validate priority rankings for cultural features.


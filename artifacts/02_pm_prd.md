# Long Nardi - Product Requirements Document (Stage 2: Product Manager)

## Document Control
| Field | Value |
|-------|-------|
| Version | 1.0.0 |
| Status | Draft |
| Author | Product Manager Agent |
| Input Artifact | `00_tech_stack_rules.md` |

---

## Executive Summary

**Long Nardi** is a premium mobile game bringing the traditional Azerbaijani backgammon variant to iOS and Android. Unlike Western backgammon, Long Nardi features unique rules: no hitting, same-direction movement, and the culturally significant "Head" rule. The game combines hyper-realistic 3D physics with authentic Azerbaijani aesthetics to create an immersive cultural gaming experience.

### Target Market
- **Primary**: Azerbaijani diaspora worldwide (8+ million)
- **Secondary**: Backgammon enthusiasts seeking new variants
- **Tertiary**: Casual mobile gamers interested in strategy

### Key Differentiators
1. Only authentic Long Nardi implementation with proper Head rule
2. Azerbaijani cultural aesthetics (carpets, architecture)
3. Hyper-realistic physics-based dice
4. ELO-ranked competitive play

---

## The Vibe (Visual Personality)

### Design Philosophy: "Heritage Meets Precision"
The visual identity merges traditional Azerbaijani craftsmanship with modern mobile gaming aesthetics. Every element should feel like it could exist in a Baku teahouse - warm, tactile, and culturally authentic.

### Color Palette
| Usage | Color | Hex | Cultural Reference |
|-------|-------|-----|-------------------|
| Primary | Deep Burgundy | #722F37 | Carpet dyes |
| Secondary | Warm Gold | #D4A847 | Maiden Tower sunset |
| Accent | Turquoise | #40E0D0 | Caspian Sea |
| Background | Aged Cream | #F5F0E6 | Parchment |
| Dark Text | Charcoal | #2C2C2C | Iron lattice |

### Typography
| Element | Font | Weight | Cultural Note |
|---------|------|--------|---------------|
| Headers | Playfair Display | Bold | Elegance, traditional feel |
| Body | Inter | Regular | Modern readability |
| Numbers (Dice/Score) | Oswald | Bold | Athletic, competitive |
| Azerbaijani Text | Noto Sans | Medium | Unicode support |

### Visual Elements

#### Board Design
- **Surface**: Photorealistic wood grain with subtle imperfections
- **Inlay**: Geometric patterns inspired by Sheki Khan's Palace
- **Points**: Alternating burgundy and gold triangles with beveled edges
- **Border**: Carved wood motif featuring "Buta" (paisley) patterns

#### Checkers
- **Material**: Polished walnut (Player 1) and ivory-white stone (Player 2)
- **Style**: Slight dome shape with carved concentric rings
- **Animation**: Subtle bounce on placement, satisfying click sound

#### Dice
- **Material**: Bone-colored with aged patina
- **Pips**: Deep burgundy recessed dots
- **Physics**: Realistic tumble with variable spin based on throw force
- **Sound**: Distinct clatter on wood, muffled on felt areas

#### Carpet Backgrounds
| Pattern | Region | Description |
|---------|--------|-------------|
| Guba | Northern Azerbaijan | Dense geometric medallions, blues and reds |
| Karabakh | Southern region | Large floral motifs, earth tones |
| Shirvan | Eastern coast | Stylized animals, diagonal stripes |
| Tabriz | Cross-cultural | Intricate arabesques, cream and gold |

#### UI Components
- **Buttons**: Rounded rectangles with subtle gradient and shadow
- **Cards**: Frosted glass effect (Glassmorphism) over carpet backgrounds
- **Modals**: Slide-up with spring animation
- **Icons**: Line-art style, 2px stroke, burgundy/gold tones

### Audio Signature
| Action | Sound | Notes |
|--------|-------|-------|
| Dice throw | Wood clatter + felt thud | Layered for variety |
| Checker move | Satisfying click | Different pitch per distance |
| Checker stack | Soft stone-on-stone | Subtle, not intrusive |
| Win | Tar (string instrument) flourish | 3-second celebratory |
| Loss | Minor key ney (flute) | Graceful, not sad |
| Ambient | Teahouse murmur | Optional, toggle in settings |

---

## User Stories

### Epic 1: Onboarding
| ID | Story | Priority | SKILL Dependency |
|----|-------|----------|------------------|
| US-001 | As a new player, I want to see an animated splash screen with Long Nardi branding so I feel the cultural authenticity | High | SKILL-004 |
| US-002 | As a new player, I want to login via Google/Apple/Guest so I can start playing quickly | High | Firebase Auth |
| US-003 | As a new player, I want an interactive tutorial explaining Long Nardi rules so I understand the Head rule and no-hitting | High | SKILL-001 |

### Epic 2: Solo Play
| ID | Story | Priority | SKILL Dependency |
|----|-------|----------|------------------|
| US-010 | As a solo player, I want to play against AI at beginner/intermediate/expert levels | High | SKILL-001 |
| US-011 | As a solo player, I want to throw dice with realistic physics and haptic feedback | High | SKILL-002 |
| US-012 | As a solo player, I want to see legal moves highlighted when I select a checker | Medium | SKILL-001 |
| US-013 | As a solo player, I want to undo my last move before ending my turn | Low | SKILL-005 |
| US-014 | As a local player, I want to play 2-player on the same device (pass-and-play) | Medium | SKILL-001 |

### Epic 3: Online Multiplayer
| ID | Story | Priority | SKILL Dependency |
|----|-------|----------|------------------|
| US-020 | As a competitive player, I want to find opponents with similar ELO rating | High | SKILL-003 |
| US-021 | As a competitive player, I want real-time synchronization of board state | High | Photon Fusion |
| US-022 | As a competitive player, I want to see my opponent's dice roll with server-verified results | High | SKILL-002 |
| US-023 | As a ranked player, I want my ELO to update after each match with full history | High | SKILL-003 |
| US-024 | As a social player, I want to add friends and challenge them directly | Medium | Firebase |
| US-025 | As a competitive player, I want to report suspected cheaters | Low | Firebase |

### Epic 4: Game Rules
| ID | Story | Priority | SKILL Dependency |
|----|-------|----------|------------------|
| US-030 | As a player, I want checkers to move counter-clockwise around the board | Critical | SKILL-001 |
| US-031 | As a player, I want the Head rule enforced (max 1 checker from start per turn) | Critical | SKILL-001 |
| US-032 | As a player, I want all points to be safe (no hitting) | Critical | SKILL-001 |
| US-033 | As a player, I want Mars (double points) detected when opponent bears off zero | High | SKILL-001 |
| US-034 | As a player, I want the bridge rule enforced (can't block 6 consecutive empty) | High | SKILL-001 |

### Epic 5: Customization
| ID | Story | Priority | SKILL Dependency |
|----|-------|----------|------------------|
| US-040 | As a player, I want to select different carpet backgrounds | Medium | SKILL-004 |
| US-041 | As a player, I want to select different board skins (Old Baku, Maiden Tower) | Medium | SKILL-004 |
| US-042 | As a player, I want to toggle sound effects and ambient audio independently | Medium | SKILL-004 |
| US-043 | As a player, I want to adjust dice throw sensitivity | Low | SKILL-002 |

### Epic 6: History & Stats
| ID | Story | Priority | SKILL Dependency |
|----|-------|----------|------------------|
| US-050 | As a player, I want to view my match history with win/loss/Mars stats | High | SKILL-005 |
| US-051 | As a player, I want to replay any completed game move-by-move | Medium | SKILL-005 |
| US-052 | As a player, I want to see my ELO progression chart over time | Medium | SKILL-003 |
| US-053 | As a player, I want to view the global and regional leaderboards | Medium | SKILL-003 |

---

## Feature Specifications

### F-001: Long Narde Movement Engine
**Linked Skills**: SKILL-001 (LongNardeRules)

#### Board Layout
```
          13 14 15 16 17 18       19 20 21 22 23 24 (White Home/Head)
         ┌─────────────────────┬─────────────────────┐
         │ ▽  ▽  ▽  ▽  ▽  ▽   │  ▽  ▽  ▽  ▽  ▽  ▽  │
         │                     │                     │
  BAR    │                     │                     │  BEAR OFF
         │                     │                     │
         │ △  △  △  △  △  △   │  △  △  △  △  △  △  │
         └─────────────────────┴─────────────────────┘
          12 11 10  9  8  7        6  5  4  3  2  1 (Black Home/Head)
```

#### Initial Position
- White: 15 checkers on point 24 (Head)
- Black: 15 checkers on point 12 (Head)
- Movement: Counter-clockwise (White: 24→1, Black: 12→1→24→13)

#### Movement Rules
1. **Direction**: Both players move counter-clockwise
2. **Dice Usage**: Each die can move one checker the exact pip count
3. **Doubles**: Roll doubles = 4 moves of that value (not 2)
4. **Head Rule**: Only 1 checker may leave the Head position per turn
   - Exception: On first roll of 6-6, 4-4, or 3-3, may move 2 from Head
5. **No Hitting**: Opponent checkers are never removed; points can be shared
6. **Blocking**: A point with 2+ of your checkers blocks opponent
7. **Bridge Rule**: Cannot form a prime (6 consecutive blocked points) blocking all opponent checkers
8. **Bearing Off**: Must have all 15 checkers in home quadrant

#### Win Conditions (Simplified)
| Type | Condition | Points |
|------|-----------|--------|
| Normal | Bear off all 15 first | 1 |
| Mars | Opponent has 0 borne off | 3 |

*Design Decision: Oin removed for simplicity. Mars increased from 2x to 3x to maintain reward for dominant wins.*

### F-002: 3D Dice Physics
**Linked Skills**: SKILL-002 (DicePhysics)

#### Physics Parameters
| Parameter | Value | Notes |
|-----------|-------|-------|
| Mass | 0.025 kg | Realistic bone die |
| Friction | 0.6 | Wood surface |
| Bounciness | 0.4 | Slight bounce |
| Angular Drag | 0.8 | Natural tumble decay |
| Settle Time | < 3 seconds | Force early settling if needed |

#### Throw Mechanics
1. Swipe gesture determines initial force vector
2. Gyroscope adds subtle rotation variation
3. Dice start from cupped-hand position
4. Bounces calculated with PhysX rigidbody
5. Final face detection via raycast up-vector

#### Haptic Feedback
- Light pulse on each bounce
- Medium pulse on final settle
- Long pulse on doubles

### F-003: ELO Rating System
**Linked Skills**: SKILL-003 (ELORating)

#### Formula
```
New Rating = Old Rating + K × (Actual - Expected)

Where:
- K = 32 (standard factor)
- Expected = 1 / (1 + 10^((OpponentRating - YourRating) / 400))
- Actual = 1 (win), 0.5 (draw - N/A in Nardi), 0 (loss)
- Mars multiplier: K × 1.5
```

#### Rating Brackets
| Rank | ELO Range | Icon |
|------|-----------|------|
| Novice | 0-999 | Bronze checker |
| Amateur | 1000-1199 | Silver checker |
| Club | 1200-1399 | Gold checker |
| Expert | 1400-1599 | Platinum checker |
| Master | 1600-1799 | Diamond checker |
| Grandmaster | 1800+ | Flame checker |

---

## Wireframe Descriptions

### Screen 1: Main Menu
```
┌────────────────────────────────────────┐
│  [Carpet Pattern Background - Guba]    │
│                                        │
│         ╔══════════════════╗           │
│         ║   LONG NARDI     ║           │
│         ║   [Dice Icon]    ║           │
│         ╚══════════════════╝           │
│                                        │
│    ┌────────────────────────────┐      │
│    │   ▶  PLAY ONLINE          │      │ ← Gold border, pulse animation
│    └────────────────────────────┘      │
│    ┌────────────────────────────┐      │
│    │   🎮  SOLO MODE           │      │
│    └────────────────────────────┘      │
│    ┌────────────────────────────┐      │
│    │   📜  HOW TO PLAY         │      │
│    └────────────────────────────┘      │
│                                        │
│  [Avatar]          [Settings] [Trophy] │
│  ELO: 1247                            │
└────────────────────────────────────────┘
```

### Screen 2: Game Board
```
┌────────────────────────────────────────┐
│ [Opp Avatar] ████████ [Opp Time]  [≡] │ ← Top bar with menu
├────────────────────────────────────────┤
│                                        │
│    ┌──────────────────────────────┐    │
│    │     GAME BOARD (3D View)     │    │ ← Carpet border frame
│    │                              │    │
│    │  [Interactive Board with     │    │
│    │   Checkers and Points]       │    │
│    │                              │    │
│    │     [Dice Area - Center]     │    │
│    └──────────────────────────────┘    │
│                                        │
├────────────────────────────────────────┤
│ [Your Avatar] ████████ [Your Time]    │
│                                        │
│  [Dice: 5] [Dice: 3]    [End Turn]    │ ← After roll
│                                        │
│  [Undo]  [History]  [Resign]          │ ← Action bar
└────────────────────────────────────────┘
```

### Screen 3: Match End
```
┌────────────────────────────────────────┐
│                                        │
│     ╔════════════════════════════╗     │
│     ║     🏆 VICTORY! 🏆         ║     │ ← or "DEFEAT"
│     ╠════════════════════════════╣     │
│     ║  Win Type: MARS (2x)       ║     │
│     ║                            ║     │
│     ║  Your ELO: 1247 → 1279     ║     │ ← Green for gain
│     ║  +32 points                ║     │
│     ║                            ║     │
│     ║  Duration: 12:34           ║     │
│     ║  Moves: 47                 ║     │
│     ╚════════════════════════════╝     │
│                                        │
│    [Rematch]     [New Opponent]        │
│                                        │
│           [View Replay]                │
│                                        │
└────────────────────────────────────────┘
```

---

## Non-Functional Requirements

### Performance
| Metric | Target | Measurement |
|--------|--------|-------------|
| Frame Rate | 60 FPS (30 power-save) | Unity Profiler |
| Load Time | < 5 seconds cold start | Stopwatch |
| Battery | < 8% per hour active play | Device monitor |
| App Size | < 150 MB installed | Store listing |
| RAM | < 512 MB peak | Memory Profiler |

### Network
| Metric | Target |
|--------|--------|
| Matchmaking | < 30 seconds average |
| Move latency | < 100ms P95 |
| Reconnection | Automatic within 30s |
| Offline mode | Full AI play, sync on reconnect |

### Accessibility
- Colorblind mode (pattern-differentiated checkers)
- Text scaling 80%-150%
- Screen reader support for moves
- Reduced motion option (disable physics flair)

---

## Data Models

### GameState
```json
{
  "matchId": "uuid",
  "createdAt": "ISO8601",
  "status": "in_progress|completed|abandoned",
  "players": {
    "white": { "userId": "string", "eloAtStart": 1247 },
    "black": { "userId": "string", "eloAtStart": 1189 }
  },
  "board": {
    "points": { "1": { "color": "white", "count": 2 }, ... },
    "bar": { "white": 0, "black": 0 },
    "bearOff": { "white": 3, "black": 1 }
  },
  "currentTurn": "white",
  "diceRoll": [5, 3],
  "diceUsed": [false, false],
  "headMovedThisTurn": false,
  "moveHistory": [ /* array of moves */ ],
  "result": null
}
```

### MatchRecord (ELO Preservation)
| Field | Type | Description |
|-------|------|-------------|
| match_id | UUID | Unique match identifier |
| timestamp | DateTime | Match completion time |
| player1_id | String | Firebase UID |
| player1_elo_before | Int | ELO before match |
| player1_elo_after | Int | ELO after match |
| player2_id | String | Firebase UID |
| player2_elo_before | Int | ELO before match |
| player2_elo_after | Int | ELO after match |
| winner_id | String | Firebase UID of winner |
| win_type | Enum | Normal / Mars |
| move_count | Int | Total moves in game |
| duration_seconds | Int | Match duration |
| move_log | JSON | Complete move history |

---

## NextAgentConfig
```json
{
  "completedStage": 2,
  "nextStage": 3,
  "nextAgent": "TechLead",
  "requiredInput": "02_pm_prd.md",
  "expectedOutput": "03_tl_gherkin_specs.feature",
  "validationCriteria": [
    "All user stories converted to scenarios",
    "Head rule has explicit test cases",
    "Mars detection has test cases",
    "Multiplayer sync scenarios included"
  ]
}
```

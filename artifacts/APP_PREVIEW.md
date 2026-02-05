# Long Nardi - App Preview & Visual Guide

## Document Control
| Field | Value |
|-------|-------|
| Version | 1.0.0 |
| Date | 2026-02-04 |
| Status | Preview |
| Source | Wave 1-6 Implementation |

---

## 📱 App Overview

**Long Nardi** is a mobile game for Azerbaijani backgammon with a **"Heritage Meets Precision"** visual identity, combining traditional Azerbaijani carpet patterns with modern glassmorphism UI.

---

## 🎨 Visual Identity

### Color Palette
```
Primary Colors:
- Carpet Red: #8B2635 (deep burgundy from Azerbaijani carpets)
- Flame Gold: #D4AF37 (inspired by Flames Towers)
- Caspian Blue: #1F4788 (Baku Bay blue)

Neutral Tones:
- Checker Ivory: #F5F5DC (white checkers)
- Checker Ebony: #2C2416 (black checkers)
- Wood Brown: #8B4513 (board texture)

UI Accents:
- Glass White: rgba(255, 255, 255, 0.15) (glassmorphism)
- Shadow: rgba(0, 0, 0, 0.3)
```

### Typography
- **Headings**: Playfair Display (elegant serif)
- **Body/UI**: Inter (clean sans-serif)
- **Numbers**: Tabular numerics for ELO/scores

---

## 📸 Screen-by-Screen Preview

### 1️⃣ Main Menu
```
┌─────────────────────────────────────────┐
│                                         │
│            LONG NARDI                   │
│         ═══════════════                 │
│                                         │
│    [Background: Guba carpet pattern]   │
│                                         │
│   ┌─────────────────────────────────┐  │
│   │                                 │  │
│   │      🎮 PLAY ONLINE             │  │
│   │                                 │  │
│   └─────────────────────────────────┘  │
│                                         │
│   ┌─────────────────────────────────┐  │
│   │                                 │  │
│   │      🤖 SOLO MODE               │  │
│   │                                 │  │
│   └─────────────────────────────────┘  │
│                                         │
│   ┌─────────────────────────────────┐  │
│   │                                 │  │
│   │      📚 TUTORIAL                │  │
│   │                                 │  │
│   └─────────────────────────────────┘  │
│                                         │
│   ┌─────────────────────────────────┐  │
│   │                                 │  │
│   │      ⚙️  SETTINGS               │  │
│   │                                 │  │
│   └─────────────────────────────────┘  │
│                                         │
│         Your ELO: 1247 📊               │
│                                         │
└─────────────────────────────────────────┘
```

**Features:**
- Animated carpet background (4 patterns: Guba, Karabakh, Shirvan, Tabriz)
- Glassmorphism buttons with subtle blur
- Button bounce animation on tap
- Current player ELO displayed at bottom

---

### 2️⃣ Game Board (Main Gameplay)
```
┌─────────────────────────────────────────────────────────────┐
│  ⬅️ Exit          LONG NARDI          📜 History   ⚙️       │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  Opponent: Ali (ELO 1234)  🕐 0:45  [Turn Timer]           │
│                                                             │
│  ╔═══════════════════════════════════════════════════════╗ │
│  ║  13  14  15  16  17  18    19  20  21  22  23  24    ║ │
│  ║  ▼   ▼   ▼   ▼   ▼   ▼     ▼   ▼   ▼   ▼   ▼   ▼    ║ │
│  ║                                                       ║ │
│  ║  ⚫⚫                                        ⚫⚫⚫⚫⚫  ║ │ (Black)
│  ║  ⚫⚫                                        ⚫⚫⚫⚫⚫  ║ │
│  ║  ⚫⚫                                        ⚫⚫⚫⚫⚫  ║ │
│  ║  ⚫                                                   ║ │
│  ║                                                       ║ │
│  ║                    [Dice Area]                       ║ │
│  ║                      🎲 🎲                            ║ │
│  ║                                                       ║ │
│  ║                                                       ║ │
│  ║  ⚪                                                   ║ │
│  ║  ⚪⚪                                        ⚪⚪⚪⚪⚪  ║ │ (White - You)
│  ║  ⚪⚪                                        ⚪⚪⚪⚪⚪  ║ │
│  ║  ⚪⚪                                        ⚪⚪⚪⚪⚪  ║ │
│  ║                                                       ║ │
│  ║  ▲   ▲   ▲   ▲   ▲   ▲     ▲   ▲   ▲   ▲   ▲   ▲    ║ │
│  ║  12  11  10   9   8   7     6   5   4   3   2   1    ║ │
│  ╚═══════════════════════════════════════════════════════╝ │
│                                                             │
│  You: Player (ELO 1247)  🕐 0:58  [Your Timer]             │
│                                                             │
│  [Board Skin: Old Baku carved wood texture]                │
│  [Background: Guba carpet pattern (blurred)]               │
└─────────────────────────────────────────────────────────────┘
```

**Visual Elements:**
- **Board**: Carved wood texture (4 skins: Old Baku, Maiden Tower, Flames Towers, Sheki Palace)
- **Checkers**: 
  - White: Ivory with subtle wood grain
  - Black: Ebony with subtle wood grain
  - Stacking: Offset vertically, max 5 visible per point
  - Selected checker: Gold highlight ring
- **Points**: Alternating burgundy/gold triangular points
- **Dice**: 3D physics dice in center area
- **Turn Timer**: 60s countdown, yellow <10s, red <5s
- **Bear Off**: Checkers slide off to side tray (visible count)

**Animations:**
- Checker movement: Smooth arc motion (300ms)
- Dice throw: Physics-based tumble with bounce
- Point highlighting: Pulse glow for valid moves
- Turn transition: Board flip animation

---

### 3️⃣ Dice Roll Interaction
```
┌─────────────────────────────────────────┐
│                                         │
│         [Center of Game Board]          │
│                                         │
│            ┌───────────┐                │
│            │           │                │
│            │   🎲 🎲   │ ← 3D Dice      │
│            │           │                │
│            │  [Swipe   │                │
│            │   gesture │                │
│            │   here]   │                │
│            │           │                │
│            └───────────┘                │
│                                         │
│         "Swipe to roll dice"            │
│                                         │
│     [Haptic feedback on throw]          │
│     [Dice clatter sound (5 variations)] │
│                                         │
└─────────────────────────────────────────┘

After settling:
┌─────────────────────────────────────────┐
│                                         │
│            ⚀ 5  ⚂ 3                     │
│                                         │
│        "You rolled 5 and 3"             │
│                                         │
│    [Valid moves highlighted on board]   │
│                                         │
└─────────────────────────────────────────┘
```

**Physics:**
- Mass: 0.025kg
- Friction: 0.6
- Bounce: 0.4
- Force: Proportional to swipe speed
- Settle timeout: 3 seconds (forced damping)

**Haptics:**
- Light vibration on bounce
- Long pulse on settling with doubles

---

### 4️⃣ Move Highlighting
```
┌─────────────────────────────────────────┐
│                                         │
│  [When checker selected]                │
│                                         │
│  Point 24: ⚪⚪⚪⚪⚪ ← Selected         │
│           (🟡 Gold ring)                │
│                                         │
│  Valid destinations (pulsing):          │
│  Point 19: 🟢 ▼  (die 5)                │
│  Point 21: 🟢 ▼  (die 3)                │
│                                         │
│  Invalid (blocked):                     │
│  Point 18: 🔴 ▼  (2+ opponent checkers) │
│                                         │
└─────────────────────────────────────────┘
```

**Highlighting:**
- Selected checker: Gold ring glow
- Valid moves: Green pulsing point (800ms cycle)
- Invalid moves: Red X overlay
- Head rule violation: "Head rule" tooltip

---

### 5️⃣ Match End Screen
```
┌─────────────────────────────────────────┐
│                                         │
│        🎉 VICTORY! 🎉                   │
│                                         │
│     [Confetti particle effect]          │
│                                         │
│   ╔═══════════════════════════════╗     │
│   ║                               ║     │
│   ║    You defeated Ali!          ║     │
│   ║                               ║     │
│   ║    Win Type: MARS (2x)        ║     │
│   ║                               ║     │
│   ║    ELO Change:                ║     │
│   ║    1247 → 1271 (+24) 📈       ║     │
│   ║                               ║     │
│   ║    [2s reveal animation]      ║     │
│   ║                               ║     │
│   ╚═══════════════════════════════╝     │
│                                         │
│   ┌─────────────────────────────────┐   │
│   │      🔄 PLAY AGAIN              │   │
│   └─────────────────────────────────┘   │
│                                         │
│   ┌─────────────────────────────────┐   │
│   │      🏠 MAIN MENU               │   │
│   └─────────────────────────────────┘   │
│                                         │
│   [Tar music flourish 3s]               │
│                                         │
└─────────────────────────────────────────┘
```

**Animations:**
- Confetti: Particle system (1000 particles, 3s duration)
- ELO reveal: Count-up animation over 2 seconds
- Victory banner: Slide down from top
- Buttons: Bounce in from bottom

**Audio:**
- Tar (Azerbaijani string instrument) victory music
- Ney (flute) for defeat

---

### 6️⃣ Settings Screen
```
┌─────────────────────────────────────────┐
│  ⬅️ Back           SETTINGS             │
├─────────────────────────────────────────┤
│                                         │
│  🎨 VISUAL THEME                        │
│  ─────────────────────────────────────  │
│                                         │
│  Carpet Pattern:                        │
│  ┌─────┐ ┌─────┐ ┌─────┐ ┌─────┐       │
│  │Guba │ │Karab│ │Shirv│ │Tabri│       │
│  │ ✓   │ │ akh │ │ an  │ │ z   │       │
│  └─────┘ └─────┘ └─────┘ └─────┘       │
│  [Preview thumbnails]                   │
│                                         │
│  Board Skin:                            │
│  ┌─────┐ ┌─────┐ ┌─────┐ ┌─────┐       │
│  │Old  │ │Maide│ │Flame│ │Sheki│       │
│  │Baku │ │n Tow│ │s Tow│ │Pala │       │
│  │ ✓   │ │ er  │ │ ers │ │ ce  │       │
│  └─────┘ └─────┘ └─────┘ └─────┘       │
│                                         │
│  🔊 AUDIO                               │
│  ─────────────────────────────────────  │
│                                         │
│  SFX Volume:        ████████░░ 80%      │
│  Music Volume:      ██████░░░░ 60%      │
│  Ambient Audio:     [ON]  OFF           │
│                                         │
│  ♿ ACCESSIBILITY                       │
│  ─────────────────────────────────────  │
│                                         │
│  Colorblind Mode:   [ON]  OFF           │
│    ├─ Blue stripes (White checkers)    │
│    └─ Orange dots (Black checkers)     │
│                                         │
│  ⚡ PERFORMANCE                         │
│  ─────────────────────────────────────  │
│                                         │
│  Power Save Mode:   ON   [OFF]          │
│    └─ 60 FPS → 30 FPS                  │
│    └─ Auto-enable at 20% battery       │
│                                         │
└─────────────────────────────────────────┘
```

**ScriptableObject Architecture:**
- Carpet patterns: 4 textures (seamless tiling)
- Board skins: 4 carved wood normal maps
- All assets hot-loadable (no code changes)

---

### 7️⃣ History Panel
```
┌─────────────────────────────────────────┐
│  ⬅️ Back         MOVE HISTORY           │
├─────────────────────────────────────────┤
│                                         │
│  Turn 1: White rolled 5, 3              │
│    24 → 19 (die 5)                      │
│    19 → 16 (die 3)                      │
│                                         │
│  Turn 2: Black rolled 6, 2              │
│    12 → 6  (die 6)                      │
│    6  → 4  (die 2)                      │
│                                         │
│  Turn 3: White rolled 4, 4 (doubles)    │
│    24 → 20 (die 4) ⚠️ Head rule         │
│    20 → 16 (die 4)                      │
│    16 → 12 (die 4)                      │
│    12 → 8  (die 4)                      │
│                                         │
│  Turn 4: Black rolled 1, 1 (doubles)    │
│    ... [scrollable]                     │
│                                         │
│  ┌─────────────────────────────────┐    │
│  │      📹 VIEW REPLAY             │    │
│  └─────────────────────────────────┘    │
│                                         │
└─────────────────────────────────────────┘
```

**Features:**
- Scrollable move log
- Turn-by-turn breakdown
- Dice values shown
- Special annotations (Head rule, doubles, Mars)
- Replay button (step forward/backward through moves)

---

### 8️⃣ Matchmaking Screen
```
┌─────────────────────────────────────────┐
│  ⬅️ Cancel     FINDING OPPONENT         │
├─────────────────────────────────────────┤
│                                         │
│         [Animated search spinner]       │
│                                         │
│      🔍 Searching for opponent...       │
│                                         │
│     Your ELO: 1247                      │
│     Range: 1147 - 1347 (±100)           │
│                                         │
│     Expanding search in 45s...          │
│                                         │
│     [Progress bar: 15s elapsed]         │
│                                         │
└─────────────────────────────────────────┘

Match found:
┌─────────────────────────────────────────┐
│                                         │
│      ✅ OPPONENT FOUND!                 │
│                                         │
│   ╔═══════════════════════════════╗     │
│   ║                               ║     │
│   ║    🧑 Ali                      ║     │
│   ║    ELO: 1234                  ║     │
│   ║                               ║     │
│   ║    Accept match?              ║     │
│   ║                               ║     │
│   ║    [10s countdown]            ║     │
│   ║                               ║     │
│   ╚═══════════════════════════════╝     │
│                                         │
│   ┌─────────────────────────────────┐   │
│   │      ✅ ACCEPT                  │   │
│   └─────────────────────────────────┘   │
│                                         │
│   ┌─────────────────────────────────┐   │
│   │      ❌ DECLINE                 │   │
│   └─────────────────────────────────┘   │
│                                         │
└─────────────────────────────────────────┘
```

**Matchmaking Logic:**
- Initial tolerance: ±100 ELO
- Expands every 20s: +100 ELO (max ±500 after 60s)
- 10s accept window
- Returns to queue if declined

---

## 🎵 Audio Design

### Sound Effects
| Event | Sound | Variations | Duration |
|-------|-------|------------|----------|
| Dice roll | Wood clatter | 5 | 0.8s |
| Checker move | Stone click | 3 | 0.2s |
| Checker stack | Stone-on-stone | 3 | 0.3s |
| Button tap | Soft click | 1 | 0.1s |
| Turn timer warning | Bell chime | 1 | 0.5s |
| Victory | Tar flourish | 1 | 3.0s |
| Defeat | Ney low note | 1 | 2.5s |

### Music
- **Ambient**: Soft tar and ney loop (Azerbaijani instruments)
- **Victory**: Upbeat tar melody (Mugham style)
- **Defeat**: Melancholic ney

---

## 🎨 Azerbaijani Cultural Elements

### Carpet Patterns (Backgrounds)
1. **Guba**: Geometric medallions in red/gold
2. **Karabakh**: Floral motifs with deep blues
3. **Shirvan**: Abstract patterns in burgundy
4. **Tabriz**: Intricate arabesque designs

### Board Skins (Carved Wood)
1. **Old Baku**: Weathered wood from old city architecture
2. **Maiden Tower**: Stone texture with tower engravings
3. **Flames Towers**: Modern flame pattern inlays
4. **Sheki Palace**: Ornate shebeke (stained glass) carvings

---

## 📊 HUD Elements

### Top Bar
```
⬅️ Exit    |    Opponent Name (ELO)    |    🕐 0:45    |    📜    ⚙️
```

### Bottom Bar
```
Your Name (ELO)    |    🕐 0:58    |    Dice: 5, 3
```

### Side Panels
```
Left: White Bear Off Count (⚪ ×12)
Right: Black Bear Off Count (⚫ ×8)
```

---

## 🎬 Key Animations

| Element | Animation | Duration | Easing |
|---------|-----------|----------|--------|
| Checker move | Arc motion | 300ms | Ease-in-out |
| Checker placement | Bounce | 200ms | Elastic |
| Dice settle | Physics | 1-3s | Natural |
| Valid move highlight | Pulse glow | 800ms loop | Sine wave |
| Button tap | Scale 0.95x | 100ms | Ease-out |
| ELO reveal | Count-up | 2000ms | Ease-out |
| Victory confetti | Particle burst | 3000ms | Gravity |
| Turn transition | Board flip | 500ms | Ease-in-out |

---

## 📐 Responsive Design

### Phone (Portrait - Primary)
- Board: Full width, 16:9 aspect
- Checkers: Touch-friendly size (44pt minimum)
- Dice area: Lower third of board

### Tablet (Landscape)
- Board: Centered, max 1024px width
- Side panels: Expanded stats/history
- Larger touch targets

---

## 🔒 Multiplayer Visual Feedback

### Connection Status
```
Top-right indicator:
🟢 Connected (60ms ping)
🟡 Unstable (200ms ping)
🔴 Reconnecting... (30s window)
```

### Opponent Move Animation
```
1. Opponent makes move on their device
2. <100ms network sync
3. Your device: Checker animates with "ghost hand" cursor
4. Haptic feedback on move completion
```

### Anti-Cheat Indicators
```
⚠️ "Move rejected by server" (red toast notification)
🚫 "Suspicious activity detected" (warning)
```

---

## 🌟 Special Effects

### Victory Screen
- Gold confetti particles (1000 count)
- Screen shake (subtle, 200ms)
- Slow-motion final checker bear-off
- ELO number "explodes" into new value

### Mars/Oin Win
- **Mars**: Silver confetti + 2x multiplier badge
- **Oin**: Gold confetti + 3x multiplier badge + rare achievement unlock

### Doubles Roll
- Dice glow with gold aura
- Extended haptic pulse
- "Doubles!" text appears above dice

---

## 📦 App Icon & Branding

```
┌─────────────────┐
│                 │
│   🎲  🎲        │  App Icon: 
│                 │  - 3D dice on carpet background
│   ⚪⚫          │  - Burgundy/gold color scheme
│                 │  - "LN" monogram overlay
│                 │
└─────────────────┘
```

---

## 🎯 Performance Targets (Visuals)

- **Frame Rate**: 60 FPS stable
- **Particle Budget**: Max 2000 particles (confetti)
- **Texture Memory**: <150MB total
- **Draw Calls**: <100 per frame
- **Shader Complexity**: Mobile-optimized (no compute shaders)

---

## 🔧 Technical Art

### Shaders
1. **Board**: PBR wood shader with normal mapping
2. **Checkers**: Simple lit with rim lighting
3. **Dice**: PBR with subsurface scattering
4. **Carpet**: Parallax occlusion mapping (optional)
5. **UI**: Glassmorphism (blur + transparency)

### Lighting
- **Directional Light**: Soft top-down (simulates room lighting)
- **Point Lights**: 2x for dice area (dynamic shadows)
- **Ambient**: IBL from Azerbaijani interior HDR

---

## 📱 Platform-Specific Features

### iOS
- **Haptics**: Taptic Engine support (6 feedback types)
- **Dark Mode**: Auto-switches UI chrome
- **3D Touch**: Peek checker destinations

### Android
- **Haptics**: Vibration API (3 intensity levels)
- **Material You**: Dynamic color extraction from carpets
- **Split Screen**: Responsive layout support

---

## ✨ Summary

Long Nardi combines:
- ✅ **Authentic Azerbaijani aesthetics** (carpets, wood, Mugham music)
- ✅ **Modern mobile UX** (glassmorphism, smooth animations)
- ✅ **Physics-based interaction** (3D dice with haptics)
- ✅ **Competitive features** (ELO, matchmaking, leaderboards)
- ✅ **Accessibility** (colorblind mode, power save)

The visual language says: **"This is serious backgammon with cultural soul."**

---

## 🎥 Demo Flow (30-second showcase)

1. **0s**: Main menu (Guba carpet background)
2. **3s**: Tap "Play Online" → Matchmaking spinner
3. **6s**: Match found → Accept
4. **8s**: Board loads (Old Baku skin, checkers animate in)
5. **10s**: Swipe to roll dice (physics tumble)
6. **12s**: Dice settle: 5, 3 (valid moves glow)
7. **14s**: Tap checker on point 24 (gold ring)
8. **16s**: Tap point 19 (checker arcs smoothly)
9. **18s**: Opponent makes move (sync animation)
10. **20s**: Continue gameplay...
11. **25s**: Final move bears off (confetti!)
12. **27s**: Victory screen: "MARS 2x! +24 ELO"
13. **30s**: Fade to logo

---

**End of Preview** 🎮

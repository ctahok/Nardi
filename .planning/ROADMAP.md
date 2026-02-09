# Long Nardi - Development Roadmap

**Project:** Long Nardi - Azerbaijani Backgammon Mobile Game  
**Version:** 1.0.0  
**Date:** 2026-02-04  
**Methodology:** RSDC v4.0 (Recursive State-Driven Coding)

---

## Executive Summary

Based on comprehensive research, this roadmap delivers a production-ready Long Nardi mobile game targeting the $150M+ backgammon apps market. The project prioritizes cultural authenticity, competitive multiplayer, and accessible gameplay.

**Key Research Insights Driving This Roadmap:**
- Market validates opportunity (8.5% CAGR, 500K-1M+ download competitors)
- Cultural theming is key differentiator (no authentic Azerbaijani apps exist)
- Server-authoritative multiplayer essential for ELO integrity
- Simplified scoring (Normal 1x / Mars 3x) improves UX
- Target: Azerbaijan primary, diaspora communities secondary

**Estimated Timeline:** 12-16 weeks  
**Team Size:** 1 developer (with AI assistance)  
**Success Metrics:** 10K downloads Month 1, 4.0+ stars, 40%+ D1 retention

---

## Phase Overview

| Phase | Name | Duration | Key Deliverable | Dependencies |
|-------|------|----------|-----------------|--------------| 
| 00 | Research & Discovery | 3-5 days | Research artifacts | None ✅ |
| 01 | Foundation | 1 week | Core game logic | Phase 00 ✅ |
| 02 | Multiplayer | 2 weeks | Online matchmaking | Phase 01 |
| 03 | Polish | 2 weeks | Cultural theming | Phase 02 |
| 04 | Launch Prep | 1 week | Store submission | Phase 03 |
| 05 | Premium Web | 3-4 days | PixiJS HTML5 game | Phase 01 |

---

## Phase 00: Research & Discovery ✅

**Status:** COMPLETE  
**Duration:** 3-5 days  
**Output:** `.planning/research/*.md`

### Objectives
- Validate Long Nardi rules and variations
- Analyze market size and competitors
- Select technology stack
- Identify risks and mitigation strategies

### Key Findings
- ✅ Market: $150M, 8.5% CAGR
- ✅ Rules: Validated from 3+ authoritative sources
- ✅ Stack: Unity + Photon Fusion + Firebase
- ✅ Differentiator: Cultural authenticity (carpets, Mugham music)
- ✅ Win Types: Simplified to Normal (1x) / Mars (3x)

**Artifacts:**
- [x] `SUMMARY.md` - Domain and market research
- [x] `STACK.md` - Technology analysis
- [x] `FEATURES.md` - Feature landscape
- [x] `PITFALLS.md` - Risk analysis
- [x] `DECISIONS.md` - Key decisions log

---

## Phase 01: Foundation (Week 1)

**Status:** PLANNED  
**Duration:** 1 week  
**Wave:** 1  
**Output:** Core game playable offline

### Objective
Implement correct Long Nardi rules with single-player AI. Focus on rule accuracy and game flow.

### Wave 1: Core Game Logic
**Parallel Tasks:**

#### 1.1 Board & Game State
**Type:** execute  
**Duration:** 2 days  
**Files:**
- `GameState.cs`
- `BoardState.cs`
- `GameEnums.cs`
- `Move.cs`

**Must-Haves:**
- 24-point board with correct initial setup (15 White on 24, 15 Black on 12)
- Counter-clockwise movement for both players
- Move history tracking
- State serialization for save/resume

**Verification:**
- [ ] Unit test: White has 15 on point 24
- [ ] Unit test: Black has 15 on point 12
- [ ] Unit test: Movement is counter-clockwise

---

#### 1.2 Rule Validators
**Type:** execute  
**Duration:** 3 days  
**Depends on:** 1.1  
**Files:**
- `MoveValidator.cs`
- `HeadRuleValidator.cs`
- `BridgeRuleValidator.cs`
- `WinDetector.cs`

**Must-Haves:**
- ✅ Head Rule: Max 1 from start per turn (exception: 6-6/4-4/3-3 first turn)
- ✅ No Hitting: Checkers coexist peacefully
- ✅ Bridge Rule: Cannot trap ALL opponents with 6-point prime
- ✅ Win Detection: Normal (1x) / Mars (3x) - Oin removed

**Verification:**
- [ ] Gherkin: All 24+ rule scenarios pass
- [ ] Unit test: Head rule enforcement
- [ ] Unit test: Bridge rule enforcement
- [ ] Unit test: Win detection (Normal/Mars)

---

#### 1.3 Game Controller
**Type:** execute  
**Duration:** 2 days  
**Depends on:** 1.1, 1.2  
**Files:**
- `GameController.cs`
- `MoveExecutor.cs`
- `LegalMoveGenerator.cs`

**Must-Haves:**
- Turn management
- Dice rolling
- Legal move generation
- Move execution with validation
- Event system for UI updates

**Verification:**
- [ ] Playtest: Complete game vs AI
- [ ] All moves validated before execution
- [ ] Turn switches correctly

---

#### 1.4 AI Opponent
**Type:** execute  
**Duration:** 2 days  
**Depends on:** 1.3  
**Files:**
- `AIController.cs`

**Must-Haves:**
- 3 difficulty levels (Easy, Medium, Hard)
- Legal move selection (not random)
- Human-like mistakes on Easy
- Strategic play on Hard

**Verification:**
- [ ] Win rate test: Easy (70% player win), Medium (50%), Hard (30%)
- [ ] AI only makes legal moves

---

### Phase 01 Verification
**Success Criteria:**
- [ ] Complete game playable vs AI
- [ ] All rules correctly enforced
- [ ] 100% pass on rule compliance tests
- [ ] No crashes or soft locks

---

## Phase 02: Multiplayer (Weeks 2-3)

**Status:** PLANNED  
**Duration:** 2 weeks  
**Waves:** 2-3  
**Output:** Online matchmaking with ELO

### Objective
Add real-time multiplayer with server-authoritative validation, ELO matchmaking, and anti-cheat.

### Wave 2: Networking Foundation
**Parallel Tasks:**

#### 2.1 Photon Fusion Setup
**Type:** execute  
**Duration:** 2 days  
**Files:**
- `NetworkManager.cs`
- Network prefabs

**Must-Haves:**
- Photon Fusion 2 integration
- Server Mode configuration
- Room creation/joining
- Connection management

**Verification:**
- [ ] Two clients can connect to same room
- [ ] Connection stable for 10+ minutes

---

#### 2.2 Network Game State
**Type:** execute  
**Duration:** 3 days  
**Depends on:** 2.1  
**Files:**
- `NetworkGameState.cs`
- `NetworkDice.cs`

**Must-Haves:**
- Server-authoritative dice (seeded random)
- State synchronization (<100ms latency)
- Move validation on server
- RPC commands for dice/moves

**Verification:**
- [ ] Both clients see identical dice rolls
- [ ] Move latency <100ms
- [ ] Server rejects invalid moves

---

#### 2.3 Matchmaking
**Type:** execute  
**Duration:** 2 days  
**Depends on:** 2.1  
**Files:**
- `MatchmakingManager.cs`

**Must-Haves:**
- ELO-based matching (±100 → ±500 tolerance over time)
- Quick match button
- Match found notification
- 10s accept/decline window

**Verification:**
- [ ] Players within 100 ELO matched first
- [ ] Tolerance expands after 60s

---

#### 2.4 ELO System
**Type:** execute  
**Duration:** 2 days  
**Depends on:** 2.2  
**Files:**
- `ELOCalculator.cs`
- `elo.js` (Firebase Cloud Function)

**Must-Haves:**
- K-factor 32 (standard)
- Mars multiplier: 1.5x (so 3x point gain)
- Rating updates after match
- History tracking

**Verification:**
- [ ] Equal players: ±16 for Normal, ±24 for Mars
- [ ] Underdog wins: Higher gain

---

### Wave 3: Multiplayer Polish
**Parallel Tasks:**

#### 3.1 Turn Timer & Anti-Cheat
**Type:** execute  
**Duration:** 2 days  
**Depends on:** 2.2  
**Files:**
- `TurnTimer.cs`
- `AntiCheat.cs`

**Must-Haves:**
- 60s turn timer (server-enforced)
- Warning at 10s (yellow), 5s (red)
- Auto-forfeit on timeout
- Suspicious move detection
- Ban after 5 violations in 60s

**Verification:**
- [ ] Timer syncs across clients
- [ ] Forfeit triggers correctly
- [ ] Cheating attempts blocked and logged

---

#### 3.2 Reconnection
**Type:** execute  
**Duration:** 2 days  
**Depends on:** 2.2  
**Files:**
- `ReconnectionManager.cs`

**Must-Haves:**
- 30s reconnection window
- Max 10 reconnection attempts
- State resync after reconnect
- Pause game during disconnect

**Verification:**
- [ ] Disconnect → reconnect within 30s resumes game
- [ ] State matches before disconnect

---

### Phase 02 Verification
**Success Criteria:**
- [ ] 2+ players can complete online match
- [ ] ELO updates correctly
- [ ] <100ms latency
- [ ] No desync issues
- [ ] Anti-cheat blocks invalid moves

---

## Phase 03: Polish (Weeks 4-5)

**Status:** PLANNED  
**Duration:** 2 weeks  
**Waves:** 4-5  
**Output:** Culturally authentic, polished experience

### Objective
Add Azerbaijani cultural theming, accessibility features, and UI polish.

### Wave 4: Cultural Theming
**Parallel Tasks:**

#### 4.1 Visual Theme System
**Type:** execute  
**Duration:** 3 days  
**Files:**
- `CarpetPattern.cs` (ScriptableObject)
- `BoardSkin.cs` (ScriptableObject)
- 4 carpet textures (Guba, Karabakh, Shirvan, Tabriz)
- 4 board skins (Old Baku, Maiden Tower, Flames Towers, Sheki Palace)

**Must-Haves:**
- Seamless carpet patterns (tiling)
- Carved wood normal maps
- Hot-swappable via ScriptableObjects
- Settings menu integration

**Verification:**
- [ ] All 4 carpets display correctly
- [ ] All 4 boards display correctly
- [ ] Switching themes is instant

---

#### 4.2 Audio System
**Type:** execute  
**Duration:** 2 days  
**Files:**
- `AudioManager.cs`
- Mugham music loops (Tar, Ney)
- SFX: 5 dice variations, 3 checker variations

**Must-Haves:**
- Background Mugham music
- Dice clatter on throw
- Checker click on move
- Victory/defeat music
- Independent volume controls (SFX/Music/Ambient)

**Verification:**
- [ ] Audio plays correctly on iOS/Android
- [ ] Volume controls work independently

---

#### 4.3 UI/UX Polish
**Type:** execute  
**Duration:** 3 days  
**Files:**
- `MainMenuController.cs`
- `BoardView.cs`
- `SettingsController.cs`
- `MatchEndController.cs`

**Must-Haves:**
- Glassmorphism UI style
- Smooth checker animations (300ms arcs)
- Dice physics with settle detection
- Victory confetti (1000 particles)
- ELO reveal animation (2s count-up)

**Verification:**
- [ ] 60 FPS maintained with animations
- [ ] UI feels responsive and polished

---

### Wave 5: Accessibility & Performance
**Parallel Tasks:**

#### 5.1 Accessibility Features
**Type:** execute  
**Duration:** 2 days  
**Files:**
- `ColorblindMode.cs`

**Must-Haves:**
- Colorblind mode: Blue stripes (White), Orange dots (Black)
- High contrast option
- Font size adjustment
- Screen reader support (labels)

**Verification:**
- [ ] Colorblind mode clearly distinguishes checkers
- [ ] Passes WCAG 2.1 AA standards

---

#### 5.2 Performance Optimization
**Type:** execute  
**Duration:** 2 days  
**Files:**
- `PowerSaveMode.cs`
- Performance profiling

**Must-Haves:**
- 60 FPS stable
- Power save mode: 30 FPS at 20% battery
- Memory <512MB
- Battery drain <8%/hour

**Verification:**
- [ ] Performance tests pass
- [ ] Power save activates correctly

---

### Phase 03 Verification
**Success Criteria:**
- [ ] Cultural theming feels authentic
- [ ] Accessibility features work
- [ ] Performance targets met
- [ ] UI is polished and responsive

---

## Phase 05: Premium Web Interface 🎨

**Status:** PLANNED  
**Duration:** 3-4 days  
**Wave:** 1  
**Output:** High-end HTML5 game with PixiJS

### Objective
Create a premium, visually stunning web version of Long Nardi using PixiJS (WebGL) with Azerbaijani cultural aesthetics to replace the basic CSS demo.

### Deliverables

**Plans:** 1 plan

Plans:
- [ ] 05-01-PLAN.md — Premium PixiJS web interface with sound and animations

#### Features
- **PixiJS WebGL Rendering:** Hardware-accelerated 2D graphics
- **Luxury Wood Board:** Walnut/mahogany textures with Sheki Palace geometric patterns
- **3D Glossy Checkers:** Realistic gradients, highlights, shadows
- **Physics Dice Animation:** Tumble, drop, bounce, settle
- **Sound System:** 7 SFX (dice roll, checker move, win/lose with Azerbaijani tar flourish)
- **Smooth Animations:** Checker movement arcs, valid move highlights, victory confetti
- **Glassmorphism UI:** Elegant HUD with backdrop blur
- **Responsive Design:** Scales 1280x800 to 1920x1080

### Technical Stack
- **Graphics:** PixiJS v7.x (WebGL)
- **Audio:** Howler.js v2.2.3
- **Game Logic:** Ported from demo-final.html
- **Fonts:** Playfair Display (headings), Inter (body)

### Phase 05 Verification
**Success Criteria:**
- [ ] Premium board renders with wood textures and patterns
- [ ] 3D glossy checkers with realistic appearance
- [ ] Dice tumble animation with physics
- [ ] All 7 sounds play (or graceful fallback)
- [ ] Complete game playable with AI
- [ ] Custom variant toggle works
- [ ] 60 FPS performance
- [ ] Responsive scaling

---

## Phase 04: Launch Prep (Week 6)

**Status:** PLANNED  
**Duration:** 1 week  
**Wave:** 6  
**Output:** Store-ready build

### Objective
Prepare for App Store and Google Play submission.

### Wave 6: Launch Preparation
**Tasks:**

#### 6.1 Build Configuration
**Type:** execute  
**Duration:** 2 days

**Must-Haves:**
- iOS build (.ipa)
- Android build (.aab)
- Icon and splash screen
- App Store screenshots
- Store descriptions (EN, AZ, RU)

**Verification:**
- [ ] Build size <150MB
- [ ] No crashes on launch
- [ ] Passes store guidelines

---

#### 6.2 Store Setup
**Type:** execute  
**Duration:** 2 days

**Must-Haves:**
- App Store Connect setup
- Google Play Console setup
- Firebase project linked
- Photon app ID configured
- Privacy policy
- Terms of service

**Verification:**
- [ ] Store listings complete
- [ ] IAP products configured
- [ ] Ad networks integrated

---

#### 6.3 Beta Testing
**Type:** checkpoint:human-verify  
**Duration:** 3 days

**Beta Testing Checklist:**
- [ ] 10+ beta testers in Azerbaijan
- [ ] Rules validated by native players
- [ ] Multiplayer stress test
- [ ] Device testing (old Android, new iOS)
- [ ] Feedback collected and addressed

**Resume Signal:** Approved for launch

---

## Success Metrics by Phase

| Phase | Technical | User | Business |
|-------|-----------|------|----------|
| **01** | 100% rule tests pass | Solo playable | - |
| **02** | <100ms latency | Online matches work | - |
| **03** | 60 FPS, <8% battery | 4.0+ star rating | - |
| **04** | Store approval | 10K downloads M1 | $0.50 ARPU |

---

## Risk Mitigation

| Risk | Impact | Mitigation | Owner |
|------|--------|------------|-------|
| Rules wrong | HIGH | Gherkin tests + native validation | Tech Lead |
| Multiplayer lag | HIGH | Photon Fusion + regional servers | Architect |
| Cultural offense | MEDIUM | Consultant review | PM |
| AI too weak | MEDIUM | 5 difficulty levels + playtesting | Developer |
| Low retention | MEDIUM | Tutorial + progressive difficulty | PM |

---

## Resource Requirements

### Development Tools
- Unity 2022.3 LTS (Free until $200K revenue)
- Photon Fusion (Free tier → $95/month at 10K users)
- Firebase (Spark plan free → Blaze at 10K users)
- Photoshop/Illustrator (for assets)
- Audacity (for audio editing)

### Art Assets Needed
- 4 carpet patterns (seamless textures)
- 4 board skins (normal maps)
- Checker models (White, Black, Colorblind variants)
- Dice model (3D)
- UI elements (buttons, frames)

### Audio Assets Needed
- Mugham music loops (3-5 tracks)
- Dice SFX (5 variations)
- Checker SFX (3 variations)
- UI SFX (clicks, swipes)

---

## Budget Estimate

### Development Costs
- Unity Pro: $0 (free tier)
- Photon Fusion: $0 → $95/month (at scale)
- Firebase: $0 → $50/month (at scale)
- Art assets: $500-1000 (if outsourced)
- Audio assets: $300-500 (if outsourced)

**Total First 6 Months:** ~$2,000-5,000

### Revenue Projection (Conservative)
- Month 1: 10K downloads, $500 revenue
- Month 6: 100K downloads, $5,000 revenue
- Month 12: 300K downloads, $15,000 revenue

**Break-even:** Month 3-4

---

## Decision Log

| Date | Decision | Rationale | Impact |
|------|----------|-----------|--------|
| 2026-02-04 | Win types: Normal (1x), Mars (3x), remove Oin | Simpler scoring | Easier to understand |
| 2026-02-04 | Target Azerbaijan primary | Cultural authenticity | Market differentiation |
| 2026-02-04 | Server-authoritative multiplayer | Anti-cheat | Competitive integrity |
| 2026-02-04 | Unity + Photon Fusion | Industry standard | Scalability |

---

## Next Actions

1. **Immediate:** Begin Phase 01 - Foundation (Board & Game State)
2. **This Week:** Implement core rule validators
3. **Week 2:** Complete single-player AI
4. **Week 3:** Begin multiplayer integration
5. **Week 6:** Soft launch in Azerbaijan

---

*Roadmap created using RSDC v4.0 methodology*
*Research-driven planning based on market analysis and domain validation*

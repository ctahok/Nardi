# Long Nardi - Tech Stack Rules (Stage 1: Architect)

## Project Identity
- **Product**: Long Nardi - Azerbaijani Backgammon Mobile Game
- **Codename**: NARDI
- **Version**: 1.0.0

---

## Core Tech Stack

### Game Engine
| Component | Technology | Version | Rationale |
|-----------|------------|---------|-----------|
| Engine | Unity | 2022.3 LTS | Stability, mobile optimization, PhysX |
| Language | C# | 10.0 | Unity standard, strong typing |
| IDE | Rider/VS Code | Latest | Unity integration |

### Multiplayer Infrastructure
| Component | Technology | Rationale |
|-----------|------------|-----------|
| Networking | Photon Fusion | Authoritative server, low latency |
| Matchmaking | Photon Custom Auth | ELO-based pairing |
| Voice (Future) | Photon Voice | Optional social feature |

### Backend Services
| Component | Technology | Rationale |
|-----------|------------|-----------|
| Auth | Firebase Auth | Social logins, guest accounts |
| Database | Firebase Firestore | Real-time sync, offline support |
| Analytics | Firebase Analytics | User behavior tracking |
| Cloud Functions | Firebase Functions | ELO calculations, anti-cheat |

### 3D & Physics
| Component | Technology | Rationale |
|-----------|------------|-----------|
| Physics Engine | Unity PhysX | Realistic dice simulation |
| 3D Rendering | Universal Render Pipeline (URP) | Mobile-optimized, battery efficient |
| Shaders | Shader Graph | Carpet patterns, wood materials |

---

## Skills Registry (Modular Capabilities)

### SKILL-001: LongNardeRules
```yaml
name: LongNardeRules
type: GameLogic
description: Core Long Narde movement and validation
exports:
  - ValidateMove(from, to, diceValue)
  - IsHeadMove(position)
  - CheckMars(boardState)
  - GetLegalMoves(playerState, diceRoll)
constraints:
  - No hitting (all points safe)
  - Counter-clockwise movement only
  - Head rule: max 1 checker from point 24/12 per turn
  - Bridge rule: cannot block all 6 consecutive points
```

### SKILL-002: DicePhysics
```yaml
name: DicePhysics
type: Physics
description: Hyper-realistic 3D dice simulation
exports:
  - ThrowDice(force, torque)
  - GetDiceResult()
  - TriggerHapticFeedback()
dependencies:
  - Unity PhysX
  - Input System (vibration)
constraints:
  - Dice must settle within 3 seconds
  - Random seed from server for multiplayer
```

### SKILL-003: ELORating
```yaml
name: ELORating
type: Backend
description: Player ranking and matchmaking
exports:
  - CalculateNewRating(winner, loser, isMars)
  - FindMatch(playerELO, tolerance)
  - GetLeaderboard(region, count)
constants:
  K_FACTOR: 32
  INITIAL_RATING: 1200
  MARS_MULTIPLIER: 1.5
data_preservation:
  - Never delete historical match records
  - Audit log for all rating changes
```

### SKILL-004: AzerbaijaniTheme
```yaml
name: AzerbaijaniTheme
type: Visual
description: Cultural aesthetic system
exports:
  - LoadCarpetPattern(region)
  - ApplyBoardSkin(motif)
  - GetAudioClip(action)
assets:
  carpets:
    - Guba
    - Karabakh
    - Shirvan
    - Tabriz
  boards:
    - OldBaku
    - MaidenTower
    - FlamesTowers
    - ShekiPalace
extensibility:
  - New patterns via ScriptableObjects
  - No deletion of existing patterns
```

### SKILL-005: GameHistory
```yaml
name: GameHistory
type: Data
description: Move logging and replay
exports:
  - RecordMove(move)
  - GetMoveHistory(gameId)
  - ExportToPGN()
schema:
  Move:
    - turnNumber: int
    - playerId: string
    - diceRoll: int[2]
    - fromPoint: int
    - toPoint: int
    - timestamp: DateTime
```

---

## Directory Structure
```
/LongNardi/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/           # Game state, board logic
│   │   ├── Rules/          # Long Narde validation (SKILL-001)
│   │   ├── Physics/        # Dice physics (SKILL-002)
│   │   ├── Network/        # Photon integration
│   │   ├── ELO/            # Rating system (SKILL-003)
│   │   ├── UI/             # MVVM ViewModels
│   │   └── Audio/          # Sound managers
│   ├── Prefabs/
│   │   ├── Board/
│   │   ├── Checkers/
│   │   └── Dice/
│   ├── Materials/
│   │   ├── Carpets/        # (SKILL-004)
│   │   └── Wood/
│   ├── Audio/
│   │   ├── SFX/
│   │   └── Ambient/
│   └── Scenes/
│       ├── MainMenu.unity
│       ├── Game.unity
│       └── Tutorial.unity
├── Packages/
├── ProjectSettings/
└── ServerFunctions/        # Firebase Cloud Functions
    ├── elo.js
    └── matchmaking.js
```

---

## Coding Standards

### Naming Conventions
| Type | Convention | Example |
|------|------------|---------|
| Classes | PascalCase | `BoardController` |
| Methods | PascalCase | `ValidateMove()` |
| Variables | camelCase | `currentPlayer` |
| Constants | SCREAMING_SNAKE | `MAX_CHECKERS` |
| Private fields | _camelCase | `_boardState` |

### Architecture Patterns
| Layer | Pattern |
|-------|---------|
| Game Logic | State Machine (GameState enum) |
| UI | MVVM with UniRx |
| Networking | Command Pattern (ServerRPC) |
| Data | Repository Pattern |

### Performance Rules
1. Object pooling for checkers and dice
2. LOD for 3D board elements
3. Texture atlasing for carpet patterns
4. Async/await for all network calls
5. 60 FPS target, 30 FPS power-save mode

---

## Data Preservation Mandate

### ELO Spreadsheet Schema (Never Omit)
| Column | Type | Required |
|--------|------|----------|
| match_id | UUID | Yes |
| timestamp | DateTime | Yes |
| player1_id | String | Yes |
| player1_elo_before | Int | Yes |
| player1_elo_after | Int | Yes |
| player2_id | String | Yes |
| player2_elo_before | Int | Yes |
| player2_elo_after | Int | Yes |
| winner_id | String | Yes |
| win_type | Enum(Normal/Mars/Oin) | Yes |
| move_count | Int | Yes |
| duration_seconds | Int | Yes |

### Extensibility Rules
1. Board decorations: Add via ScriptableObject, never delete existing
2. Rule variations: Feature flags, not code removal
3. Carpet patterns: Addressable assets, additive updates
4. Audio: Layered system allowing additions

---

## NextAgentConfig
```json
{
  "completedStage": 1,
  "nextStage": 2,
  "nextAgent": "ProductManager",
  "requiredInput": "00_tech_stack_rules.md",
  "expectedOutput": "02_pm_prd.md",
  "validationCriteria": [
    "PRD includes Vibe section",
    "All Skills referenced",
    "User stories complete"
  ]
}
```

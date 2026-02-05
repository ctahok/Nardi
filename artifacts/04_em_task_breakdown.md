# Long Nardi - Task Breakdown (Stage 4: Engineering Manager)

## Document Control
| Field | Value |
|-------|-------|
| Version | 1.0.0 |
| Status | Draft |
| Author | Engineering Manager Agent |
| Input Artifact | `03_tl_gherkin_specs.feature` |

---

## Wave Structure Overview

| Wave | Focus | Tasks | Est. Hours | Dependencies |
|------|-------|-------|------------|--------------|
| Wave 1 | Project Foundation | 8 | 16 | None |
| Wave 2 | Core Game Logic | 12 | 32 | Wave 1 |
| Wave 3 | Dice Physics | 6 | 16 | Wave 1 |
| Wave 4 | UI/UX Implementation | 10 | 24 | Wave 2, 3 |
| Wave 5 | Multiplayer | 8 | 24 | Wave 2, 4 |
| Wave 6 | Theme & Polish | 6 | 16 | Wave 4 |
| Wave 7 | Integration & Testing | 6 | 16 | All |

**Total**: 56 tasks, ~144 hours

---

# WAVE 1: Project Foundation

## Task W1-001: Create Unity Project Structure
**Priority**: Critical  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Background setup  
**SKILL Dependency**: None

### Description
Initialize Unity 2022.3 LTS project with URP and folder structure from `00_tech_stack_rules.md`.

### Atomic Steps
1. Create new Unity project with URP template
2. Create folder structure: `Scripts/{Core,Rules,Physics,Network,ELO,UI,Audio}`
3. Create folder structure: `Prefabs/{Board,Checkers,Dice}`
4. Create folder structure: `Materials/{Carpets,Wood}`, `Audio/{SFX,Ambient}`
5. Create `Scenes/{MainMenu,Game,Tutorial}.unity`

### Verification Conditions
- [ ] Unity project opens without errors
- [ ] All 7 script folders exist
- [ ] All 3 scenes are loadable
- [ ] URP render pipeline is active (check Graphics settings)

### Artifact
```
/LongNardi/Assets/ directory structure screenshot
```

---

## Task W1-002: Setup Git Repository
**Priority**: Critical  
**Estimated Time**: 30 min  
**Gherkin Reference**: N/A  
**SKILL Dependency**: None

### Description
Initialize git with Unity-appropriate .gitignore.

### Atomic Steps
1. `git init`
2. Add Unity .gitignore (Library/, Temp/, Logs/, etc.)
3. Add `/.tmp/` to .gitignore
4. Initial commit with project structure

### Verification Conditions
- [ ] `git status` shows clean working tree after initial commit
- [ ] `Library/` folder is ignored
- [ ] `/.tmp/` folder is ignored

---

## Task W1-003: Install Core Packages
**Priority**: Critical  
**Estimated Time**: 1 hour  
**Gherkin Reference**: N/A  
**SKILL Dependency**: None

### Description
Install required Unity packages via Package Manager.

### Atomic Steps
1. Install TextMeshPro (for UI text)
2. Install Input System (new input handling)
3. Install UniRx (MVVM reactive)
4. Install DOTween (animations)
5. Configure Input System in Player Settings

### Verification Conditions
- [ ] All packages visible in Package Manager
- [ ] No console errors after restart
- [ ] Input System active in Player Settings

---

## Task W1-004: Create Board Data Model
**Priority**: Critical  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Feature: Long Narde Board Setup  
**SKILL Dependency**: SKILL-001

### Description
Create C# classes for board state representation.

### Code Location
`Assets/Scripts/Core/BoardState.cs`

### Atomic Steps
1. Create `Point` class with `Color` and `Count`
2. Create `BoardState` class with 24-point array
3. Add `Bar` dictionary for both colors
4. Add `BearOff` dictionary for both colors
5. Create `InitialPosition()` method

### Verification Conditions
- [ ] Code compiles without errors
- [ ] `BoardState.InitialPosition()` returns state with White=15 on point 24
- [ ] `BoardState.InitialPosition()` returns state with Black=15 on point 12
- [ ] Unit test: `TestInitialPosition()` passes

### Pseudo-code
```csharp
public class Point {
    public PlayerColor? Occupant;
    public int Count;
}

public class BoardState {
    public Point[] Points = new Point[24];
    public Dictionary<PlayerColor, int> Bar;
    public Dictionary<PlayerColor, int> BearOff;
    
    public static BoardState InitialPosition() {
        var state = new BoardState();
        state.Points[23] = new Point { Occupant = White, Count = 15 }; // 0-indexed: point 24
        state.Points[11] = new Point { Occupant = Black, Count = 15 }; // 0-indexed: point 12
        return state;
    }
}
```

---

## Task W1-005: Create GameState Model
**Priority**: Critical  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Feature: Long Narde Board Setup  
**SKILL Dependency**: SKILL-001, SKILL-005

### Description
Create main game state container with all match information.

### Code Location
`Assets/Scripts/Core/GameState.cs`

### Atomic Steps
1. Create `PlayerInfo` class (userId, eloAtStart)
2. Create `GameState` class with matchId, players, board
3. Add turn tracking (currentTurn, diceRoll, diceUsed)
4. Add headMovedThisTurn boolean
5. Add moveHistory list
6. Create serialization methods for Firestore

### Verification Conditions
- [ ] Code compiles without errors
- [ ] GameState can be instantiated with two players
- [ ] GameState.ToJson() produces valid JSON matching PRD schema
- [ ] Unit test: `TestGameStateSerialization()` passes

---

## Task W1-006: Create Move Model
**Priority**: High  
**Estimated Time**: 1 hour  
**Gherkin Reference**: Feature: Move History Recording  
**SKILL Dependency**: SKILL-005

### Description
Create Move record for history tracking.

### Code Location
`Assets/Scripts/Core/Move.cs`

### Atomic Steps
1. Create `Move` struct with all fields from SKILL-005 schema
2. Add timestamp auto-generation
3. Add ToString() for debugging
4. Add FromJson/ToJson methods

### Verification Conditions
- [ ] Move struct has: turnNumber, playerId, diceRoll[2], fromPoint, toPoint, timestamp
- [ ] Unit test: `TestMoveCreation()` passes

---

## Task W1-007: Create Enums and Constants
**Priority**: High  
**Estimated Time**: 1 hour  
**Gherkin Reference**: Multiple  
**SKILL Dependency**: All

### Description
Define all game enums and constants.

### Code Location
`Assets/Scripts/Core/GameEnums.cs`

### Atomic Steps
1. Create `PlayerColor` enum (White, Black)
2. Create `GameStatus` enum (WaitingForPlayers, InProgress, Completed, Abandoned)
3. Create `WinType` enum (Normal, Mars, Oin)
4. Create `GameConstants` class with HEAD_WHITE=24, HEAD_BLACK=12, etc.

### Verification Conditions
- [ ] All enums defined
- [ ] Constants match PRD specifications
- [ ] No magic numbers in other code files

---

## Task W1-008: Create Unit Test Framework
**Priority**: High  
**Estimated Time**: 1 hour  
**Gherkin Reference**: N/A  
**SKILL Dependency**: None

### Description
Set up Unity Test Framework for TDD.

### Atomic Steps
1. Create `Tests/EditMode` assembly
2. Create `Tests/PlayMode` assembly
3. Create first test file `BoardStateTests.cs`
4. Verify tests run from Test Runner

### Verification Conditions
- [ ] Test Runner window shows test assemblies
- [ ] Sample test executes successfully
- [ ] `npm test` equivalent command documented

---

# WAVE 2: Core Game Logic (SKILL-001)

## Task W2-001: Implement Move Validator - Basic Movement
**Priority**: Critical  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Feature: Checker Movement Mechanics  
**SKILL Dependency**: SKILL-001

### Description
Create move validation for basic counter-clockwise movement.

### Code Location
`Assets/Scripts/Rules/MoveValidator.cs`

### Atomic Steps
1. Create `ValidateMove(BoardState, Move, int dieValue)` method
2. Implement counter-clockwise direction check for White (24→1)
3. Implement counter-clockwise direction check for Black (12→1 wrap to 24→13)
4. Check die value matches distance
5. Return validation result with error message

### Verification Conditions
- [ ] Test: White from 24 to 19 with die=5 → Valid
- [ ] Test: White from 19 to 24 with die=5 → Invalid (wrong direction)
- [ ] Test: Black from 12 to 7 with die=5 → Valid
- [ ] Test: Black from 1 to 24 with die=1 → Valid (wrap)
- [ ] Test: Move distance != die value → Invalid

---

## Task W2-002: Implement Head Rule Validation
**Priority**: Critical  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Feature: Head Rule Enforcement  
**SKILL Dependency**: SKILL-001

### Description
Enforce the Head rule: max 1 checker from starting position per turn.

### Code Location
`Assets/Scripts/Rules/HeadRuleValidator.cs`

### Atomic Steps
1. Create `IsHeadPosition(PlayerColor, int point)` method
2. Create `ValidateHeadMove(GameState, Move)` method
3. Check if headMovedThisTurn and fromPoint is Head
4. Implement first-turn double exception (6-6, 4-4, 3-3)

### Verification Conditions
- [ ] Test: First head move → Valid, sets headMovedThisTurn=true
- [ ] Test: Second head move same turn → Invalid "Head rule violated"
- [ ] Test: First turn with 6-6, second head move → Valid
- [ ] Test: First turn with 5-5, second head move → Invalid

---

## Task W2-003: Implement Blocking Validation
**Priority**: Critical  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Feature: Blocking and Bridge Rules  
**SKILL Dependency**: SKILL-001

### Description
Validate that moves don't land on blocked points.

### Code Location
`Assets/Scripts/Rules/BlockValidator.cs`

### Atomic Steps
1. Create `IsBlocked(BoardState, int point, PlayerColor mover)` method
2. Point is blocked if opponent has 2+ checkers
3. Integrate into MoveValidator

### Verification Conditions
- [ ] Test: Landing on point with 1 opponent checker → Valid
- [ ] Test: Landing on point with 2 opponent checkers → Invalid "Point blocked"
- [ ] Test: Landing on own checker stack → Valid

---

## Task W2-004: Implement Bridge Rule Validation
**Priority**: High  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Feature: Blocking and Bridge Rules  
**SKILL Dependency**: SKILL-001

### Description
Prevent creating 6-point prime that traps all opponent checkers.

### Code Location
`Assets/Scripts/Rules/BridgeRuleValidator.cs`

### Atomic Steps
1. Create `WouldCreateIllegalBridge(BoardState, Move)` method
2. Simulate the move
3. Check for 6 consecutive blocked points
4. Verify if all opponent checkers are behind the bridge
5. If opponent has escaped checker, bridge is legal

### Verification Conditions
- [ ] Test: Creating 6-point prime with opponent escaped → Valid
- [ ] Test: Creating 6-point prime trapping all opponent → Invalid
- [ ] Test: 5-point block → Valid (not a full bridge)

---

## Task W2-005: Implement No-Hitting Rule
**Priority**: Critical  
**Estimated Time**: 1 hour  
**Gherkin Reference**: Feature: No Hitting Rule  
**SKILL Dependency**: SKILL-001

### Description
Ensure checkers coexist on points (no hits).

### Code Location
`Assets/Scripts/Rules/MoveExecutor.cs`

### Atomic Steps
1. Create `ExecuteMove(BoardState, Move)` method
2. When landing on opponent's point, add to point (don't remove opponent)
3. Bar should always remain empty
4. Add assertion that bar count is 0

### Verification Conditions
- [ ] Test: Landing on opponent's single checker → Both coexist
- [ ] Test: After any move, Bar[White] == 0 && Bar[Black] == 0

---

## Task W2-006: Implement Legal Move Generator
**Priority**: Critical  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Multiple  
**SKILL Dependency**: SKILL-001

### Description
Generate all legal moves for current player given dice roll.

### Code Location
`Assets/Scripts/Rules/LegalMoveGenerator.cs`

### Atomic Steps
1. Create `GetLegalMoves(GameState)` method
2. For each die value not yet used
3. For each checker of current player
4. Check if move is valid (direction, blocking, head rule)
5. Return list of valid (fromPoint, toPoint, dieValue) tuples

### Verification Conditions
- [ ] Test: Initial position, roll 5-3 → Exactly 2 legal moves (from head only)
- [ ] Test: Mid-game position → Returns correct count of moves
- [ ] Test: All moves used → Returns empty list

---

## Task W2-007: Implement Bearing Off Logic
**Priority**: High  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Feature: Bearing Off Checkers  
**SKILL Dependency**: SKILL-001

### Description
Handle bearing off checkers when all are in home quadrant.

### Code Location
`Assets/Scripts/Rules/BearingOffValidator.cs`

### Atomic Steps
1. Create `CanBearOff(BoardState, PlayerColor)` method
2. Check all 15 checkers are in home quadrant (points 1-6 for White)
3. Create `ValidateBearOff(BoardState, Move, int dieValue)` method
4. Exact die value bears off
5. Higher die value can bear off from lower point if no higher points occupied

### Verification Conditions
- [ ] Test: All checkers in home, exact roll → Valid bear off
- [ ] Test: All checkers in home, higher roll from highest occupied → Valid
- [ ] Test: Checker outside home → Cannot bear off

---

## Task W2-008: Implement Win Detection
**Priority**: Critical  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Feature: Win Condition Detection  
**SKILL Dependency**: SKILL-001

### Description
Detect game end and win type (Normal/Mars/Oin).

### Code Location
`Assets/Scripts/Rules/WinDetector.cs`

### Atomic Steps
1. Create `CheckWin(GameState)` method
2. If a player has BearOff[color] == 15, they win
3. Check opponent's BearOff count for Mars (0 = Mars)
4. Check if opponent has checkers in winner's home for Oin
5. Return WinType enum

### Verification Conditions
- [ ] Test: White bears off 15, Black has 5 → Normal win
- [ ] Test: White bears off 15, Black has 0 → Mars
- [ ] Test: White bears off 15, Black has 0 AND checker on point 3 → Oin

---

## Task W2-009: Implement Turn Management
**Priority**: High  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Multiple  
**SKILL Dependency**: SKILL-001

### Description
Manage turn progression and dice state.

### Code Location
`Assets/Scripts/Core/TurnManager.cs`

### Atomic Steps
1. Create `StartTurn(GameState)` method
2. Reset headMovedThisTurn to false
3. Create `EndTurn(GameState)` method
4. Switch currentTurn to other player
5. Handle doubles (4 moves instead of 2)

### Verification Conditions
- [ ] Test: After StartTurn, headMovedThisTurn == false
- [ ] Test: After EndTurn, currentTurn switches
- [ ] Test: Doubles give 4 available moves

---

## Task W2-010: Implement Forced Move Selection
**Priority**: Medium  
**Estimated Time**: 1 hour  
**Gherkin Reference**: Scenario: Forced to use higher die  
**SKILL Dependency**: SKILL-001

### Description
When only one move possible, force using higher die value.

### Code Location
`Assets/Scripts/Rules/ForcedMoveResolver.cs`

### Atomic Steps
1. Create `GetForcedMove(GameState)` method
2. If only one die can be used, find which one
3. If both can be used but only one move possible, use higher die
4. Return the forced move or null

### Verification Conditions
- [ ] Test: Only 5 can be used (3 blocked) → Must use 5
- [ ] Test: Only one checker can move with either → Use higher die

---

## Task W2-011: Create Game Controller
**Priority**: Critical  
**Estimated Time**: 3 hours  
**Gherkin Reference**: All game features  
**SKILL Dependency**: SKILL-001

### Description
Main game controller orchestrating all rules.

### Code Location
`Assets/Scripts/Core/GameController.cs`

### Atomic Steps
1. Create MonoBehaviour GameController
2. Inject all validator/executor dependencies
3. Create `TryMove(Move)` method that validates and executes
4. Create events for move made, turn ended, game won
5. Update GameState after each action

### Verification Conditions
- [ ] Test: Full game simulation completes without errors
- [ ] Test: Invalid moves are rejected with proper error
- [ ] Test: Game ends when win condition met

---

## Task W2-012: Implement AI Opponent (Basic)
**Priority**: Medium  
**Estimated Time**: 4 hours  
**Gherkin Reference**: US-010 Solo player AI  
**SKILL Dependency**: SKILL-001

### Description
Create simple AI opponent for solo mode.

### Code Location
`Assets/Scripts/Core/AIPlayer.cs`

### Atomic Steps
1. Create `AIPlayer` class with difficulty levels
2. Beginner: Random legal move
3. Intermediate: Prefer moves that advance, avoid leaving blots
4. Expert: Minimax with limited depth
5. Add move delay for natural feel

### Verification Conditions
- [ ] Test: AI always selects legal move
- [ ] Test: AI completes turn within 3 seconds
- [ ] Test: Difficulty affects move quality (measurable in win rate)

---

# WAVE 3: Dice Physics (SKILL-002)

## Task W3-001: Create Dice Prefab
**Priority**: High  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Feature: 3D Dice Rolling  
**SKILL Dependency**: SKILL-002

### Description
Create 3D dice model with physics components.

### Code Location
`Assets/Prefabs/Dice/Die.prefab`

### Atomic Steps
1. Create cube mesh with rounded edges
2. Add pip textures for faces 1-6
3. Add Rigidbody with mass=0.025, drag=0.5, angularDrag=0.8
4. Add BoxCollider
5. Add PhysicMaterial with friction=0.6, bounciness=0.4

### Verification Conditions
- [ ] Prefab exists and loads without errors
- [ ] Rigidbody values match PRD specifications
- [ ] Pips are clearly visible from all angles

---

## Task W3-002: Implement Dice Thrower
**Priority**: High  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Feature: 3D Dice Rolling  
**SKILL Dependency**: SKILL-002

### Description
Implement swipe-to-throw dice mechanic.

### Code Location
`Assets/Scripts/Physics/DiceThrower.cs`

### Atomic Steps
1. Create `DiceThrower` MonoBehaviour
2. Detect swipe gesture direction and speed
3. Apply force vector to dice Rigidbodies
4. Add random torque for tumble variety
5. Spawn dice at "cupped hand" position

### Verification Conditions
- [ ] Dice respond to swipe gestures
- [ ] Force is proportional to swipe speed
- [ ] Dice tumble naturally with varied results

---

## Task W3-003: Implement Dice Result Detection
**Priority**: Critical  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Scenario: Dice result detection  
**SKILL Dependency**: SKILL-002

### Description
Detect which face is up when dice settle.

### Code Location
`Assets/Scripts/Physics/DiceResultDetector.cs`

### Atomic Steps
1. Create `DiceResultDetector` component
2. Wait for Rigidbody velocity < threshold
3. Raycast upward from dice center
4. Map hit face to pip value (1-6)
5. Fire OnDiceSettled event with values

### Verification Conditions
- [ ] Test: Dice value correctly detected for all faces
- [ ] Test: Detection only fires when dice are stationary
- [ ] Test: Both dice values returned as array

---

## Task W3-004: Implement Dice Settle Timeout
**Priority**: High  
**Estimated Time**: 1 hour  
**Gherkin Reference**: Scenario: Dice settle within time limit  
**SKILL Dependency**: SKILL-002

### Description
Force dice to settle if taking too long.

### Code Location
`Assets/Scripts/Physics/DiceSettleEnforcer.cs`

### Atomic Steps
1. Start 3-second timer on throw
2. If timer expires and dice still moving
3. Apply damping force to quickly stop dice
4. Trigger settle detection

### Verification Conditions
- [ ] Test: Dice always settle within 3.5 seconds
- [ ] Test: Natural settle (< 3s) is not interrupted
- [ ] Test: Forced settle looks natural (not instant snap)

---

## Task W3-005: Implement Haptic Feedback
**Priority**: Medium  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Scenario: Haptic feedback on dice events  
**SKILL Dependency**: SKILL-002

### Description
Add vibration feedback for dice events.

### Code Location
`Assets/Scripts/Physics/DiceHaptics.cs`

### Atomic Steps
1. Create `DiceHaptics` component
2. Light vibration on each bounce (collision event)
3. Medium vibration on settle
4. Long vibration on doubles
5. Use mobile haptic APIs (iOS/Android)

### Verification Conditions
- [ ] Test: Device vibrates on bounce (mobile only)
- [ ] Test: Doubles trigger distinct longer vibration
- [ ] Test: Haptics can be disabled in settings

---

## Task W3-006: Implement Server-Authoritative Dice (Multiplayer)
**Priority**: High  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Scenario: Server-authoritative dice  
**SKILL Dependency**: SKILL-002

### Description
Ensure dice results are determined by server for online play.

### Code Location
`Assets/Scripts/Physics/NetworkDice.cs`

### Atomic Steps
1. Create `NetworkDice` that receives seed from server
2. Use seeded random for physics initial conditions
3. Deterministic simulation ensures same result on both clients
4. Server validates final result

### Verification Conditions
- [ ] Test: Same seed produces identical dice results
- [ ] Test: Client cannot manipulate dice outcome
- [ ] Test: Results match between two clients

---

# WAVE 4: UI/UX Implementation

## Task W4-001: Create Main Menu Scene
**Priority**: High  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Screen 1: Main Menu (PRD)  
**SKILL Dependency**: SKILL-004

### Description
Implement main menu UI per PRD wireframe.

### Code Location
`Assets/Scenes/MainMenu.unity`, `Assets/Scripts/UI/MainMenuController.cs`

### Atomic Steps
1. Create canvas with carpet background (Guba default)
2. Add Long Nardi logo with animation
3. Create buttons: Play Online, Solo Mode, How to Play
4. Add player avatar/ELO display
5. Add settings and trophy icons

### Verification Conditions
- [ ] Screenshot matches PRD wireframe
- [ ] Buttons navigate to correct scenes
- [ ] Carpet pattern displays correctly

---

## Task W4-002: Create Game Board UI
**Priority**: Critical  
**Estimated Time**: 4 hours  
**Gherkin Reference**: Screen 2: Game Board (PRD)  
**SKILL Dependency**: SKILL-004

### Description
Implement game board with all visual elements.

### Code Location
`Assets/Scenes/Game.unity`, `Assets/Scripts/UI/BoardView.cs`

### Atomic Steps
1. Create 3D board with 24 point positions
2. Create checker prefab with both player colors
3. Add dice roll area in center
4. Create top/bottom player info bars
5. Create action bar (Undo, History, Resign)

### Verification Conditions
- [ ] All 24 points are interactable
- [ ] Checkers display in stacks correctly
- [ ] Dice area accepts input

---

## Task W4-003: Implement Move Highlighting
**Priority**: High  
**Estimated Time**: 2 hours  
**Gherkin Reference**: US-012 Legal moves highlighted  
**SKILL Dependency**: SKILL-001, SKILL-004

### Description
Highlight legal move destinations when checker selected.

### Code Location
`Assets/Scripts/UI/MoveHighlighter.cs`

### Atomic Steps
1. When checker touched, get legal moves from LegalMoveGenerator
2. Highlight valid destination points with glow
3. Dim invalid points
4. Clear highlights on deselect or move

### Verification Conditions
- [ ] Selecting checker shows legal destinations
- [ ] Only valid moves are highlighted
- [ ] Highlights clear after move

---

## Task W4-004: Implement Checker Drag & Drop
**Priority**: High  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Feature: Checker Movement  
**SKILL Dependency**: SKILL-001

### Description
Allow drag and drop to move checkers.

### Code Location
`Assets/Scripts/UI/CheckerDragHandler.cs`

### Atomic Steps
1. Create drag handler for checker prefab
2. Track drag position with pointer
3. On drop, validate move
4. If valid, animate to destination
5. If invalid, snap back with shake

### Verification Conditions
- [ ] Checkers can be dragged
- [ ] Valid drops are accepted
- [ ] Invalid drops snap back

---

## Task W4-005: Implement Match End Screen
**Priority**: High  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Screen 3: Match End (PRD)  
**SKILL Dependency**: SKILL-003

### Description
Create victory/defeat screen with ELO update.

### Code Location
`Assets/Scripts/UI/MatchEndController.cs`

### Atomic Steps
1. Create modal overlay
2. Display win/loss with type (Mars, etc.)
3. Animate ELO change (before → after)
4. Show match duration and move count
5. Add buttons: Rematch, New Opponent, View Replay

### Verification Conditions
- [ ] Screenshot matches PRD wireframe
- [ ] ELO animation plays
- [ ] Buttons function correctly

---

## Task W4-006: Create History Panel
**Priority**: Medium  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Feature: Move History Recording  
**SKILL Dependency**: SKILL-005

### Description
Scrollable list of moves during game.

### Code Location
`Assets/Scripts/UI/HistoryPanel.cs`

### Atomic Steps
1. Create slide-out panel
2. Populate with move list from GameState.moveHistory
3. Format each move: "Turn 5: 5-3, 24→19, 19→16"
4. Auto-scroll to latest move
5. Close on outside tap

### Verification Conditions
- [ ] Panel shows all moves
- [ ] Format is readable
- [ ] Panel opens/closes smoothly

---

## Task W4-007: Implement Settings Screen
**Priority**: Medium  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Multiple settings scenarios  
**SKILL Dependency**: SKILL-004

### Description
Settings for audio, themes, accessibility.

### Code Location
`Assets/Scripts/UI/SettingsController.cs`

### Atomic Steps
1. Create settings modal
2. Add toggle: SFX, Music, Ambient
3. Add theme selectors: Carpet, Board
4. Add accessibility: Colorblind mode, Text size
5. Persist to PlayerPrefs

### Verification Conditions
- [ ] All toggles function
- [ ] Theme changes apply immediately
- [ ] Settings persist across sessions

---

## Task W4-008: Implement Tutorial Flow
**Priority**: High  
**Estimated Time**: 4 hours  
**Gherkin Reference**: Feature: New Player Tutorial  
**SKILL Dependency**: SKILL-001

### Description
Interactive tutorial teaching Long Nardi rules.

### Code Location
`Assets/Scenes/Tutorial.unity`, `Assets/Scripts/UI/TutorialController.cs`

### Atomic Steps
1. Create step-by-step tutorial flow
2. Step 1: Board setup explanation
3. Step 2: Head rule demonstration
4. Step 3: No-hitting demonstration
5. Step 4: Win conditions (Mars)
6. Force practice moves with validation

### Verification Conditions
- [ ] Tutorial covers all key rules
- [ ] Player must complete practice moves
- [ ] Tutorial can be skipped/replayed

---

## Task W4-009: Implement ELO Display and Leaderboard
**Priority**: Medium  
**Estimated Time**: 2 hours  
**Gherkin Reference**: US-052, US-053  
**SKILL Dependency**: SKILL-003

### Description
Player stats screen with ELO chart and leaderboard.

### Code Location
`Assets/Scripts/UI/StatsController.cs`

### Atomic Steps
1. Create stats tab in main menu
2. Display current ELO with rank icon
3. Add line chart of ELO over time
4. Add leaderboard tabs (Global, Regional)
5. Fetch data from Firebase

### Verification Conditions
- [ ] ELO displays correctly
- [ ] Chart renders historical data
- [ ] Leaderboard loads and displays

---

## Task W4-010: Create Replay Viewer
**Priority**: Low  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Scenario: Replay completed game  
**SKILL Dependency**: SKILL-005

### Description
Step-through replay of completed games.

### Code Location
`Assets/Scripts/UI/ReplayController.cs`

### Atomic Steps
1. Create replay scene variant
2. Load moveHistory from selected match
3. Add forward/back buttons
4. Display dice values for each turn
5. Animate moves on step

### Verification Conditions
- [ ] Replay loads any completed game
- [ ] Forward/back navigation works
- [ ] Board state matches move history

---

# WAVE 5: Multiplayer (Photon Fusion)

## Task W5-001: Setup Photon Fusion
**Priority**: Critical  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Multiplayer infrastructure  
**SKILL Dependency**: None

### Description
Install and configure Photon Fusion SDK.

### Atomic Steps
1. Import Photon Fusion package
2. Create Photon App ID in dashboard
3. Configure realtime settings
4. Create NetworkRunner prefab
5. Test connection to Photon cloud

### Verification Conditions
- [ ] Photon connected (log shows "Connected to Region")
- [ ] App ID is in .env, not hardcoded
- [ ] No console errors

---

## Task W5-002: Implement Matchmaking
**Priority**: Critical  
**Estimated Time**: 4 hours  
**Gherkin Reference**: Feature: Matchmaking  
**SKILL Dependency**: SKILL-003

### Description
ELO-based matchmaking queue.

### Code Location
`Assets/Scripts/Network/MatchmakingManager.cs`

### Atomic Steps
1. Create matchmaking queue system
2. Search for opponents within ELO tolerance (±100)
3. Expand tolerance over time if no match
4. Display searching UI with cancel option
5. On match, create room and join both players

### Verification Conditions
- [ ] Players matched within 30 seconds (or tolerance expanded)
- [ ] ELO range respected
- [ ] Both players join same room

---

## Task W5-003: Implement Network Game State Sync
**Priority**: Critical  
**Estimated Time**: 4 hours  
**Gherkin Reference**: Feature: Real-time Game Synchronization  
**SKILL Dependency**: SKILL-001

### Description
Synchronize GameState across network.

### Code Location
`Assets/Scripts/Network/NetworkGameState.cs`

### Atomic Steps
1. Create NetworkBehaviour for GameState
2. Use [Networked] properties for sync
3. Implement ServerRPC for moves
4. Implement ClientRPC for state updates
5. Handle latency compensation

### Verification Conditions
- [ ] Move on client A appears on client B < 100ms
- [ ] Board state is identical on both clients
- [ ] No desync after 50 moves

---

## Task W5-004: Implement Reconnection Logic
**Priority**: High  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Scenario: Reconnection after disconnect  
**SKILL Dependency**: None

### Description
Handle disconnection and reconnection.

### Code Location
`Assets/Scripts/Network/ReconnectionManager.cs`

### Atomic Steps
1. Detect disconnection
2. Show reconnecting UI
3. Attempt reconnect for 30 seconds
4. On success, resync game state
5. On failure, forfeit match

### Verification Conditions
- [ ] Disconnect during game shows reconnecting UI
- [ ] Successful reconnect resumes game
- [ ] 30-second timeout triggers forfeit

---

## Task W5-005: Implement Turn Timer
**Priority**: High  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Scenario: Turn timer enforcement  
**SKILL Dependency**: None

### Description
60-second turn timer with enforcement.

### Code Location
`Assets/Scripts/Network/TurnTimer.cs`

### Atomic Steps
1. Create countdown timer (60 seconds per turn)
2. Display timer in UI
3. Server enforces timeout
4. On timeout, forfeit turn (or match after multiple)
5. Sync timer across clients

### Verification Conditions
- [ ] Timer counts down visibly
- [ ] Timeout triggers turn skip
- [ ] Timer synced between clients

---

## Task W5-006: Implement Chat/Emotes (Optional)
**Priority**: Low  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Social features  
**SKILL Dependency**: None

### Description
Quick emote communication during match.

### Code Location
`Assets/Scripts/Network/EmoteManager.cs`

### Atomic Steps
1. Create emote panel (Good game, Well played, etc.)
2. Send emote via Photon RPC
3. Display emote bubble on opponent's side
4. Add rate limiting (1 per 5 seconds)

### Verification Conditions
- [ ] Emotes visible to both players
- [ ] Rate limiting works
- [ ] Can disable in settings

---

## Task W5-007: Implement Anti-Cheat Basics
**Priority**: Medium  
**Estimated Time**: 3 hours  
**Gherkin Reference**: US-025 Report cheaters  
**SKILL Dependency**: None

### Description
Server-side validation and reporting.

### Code Location
`Assets/Scripts/Network/AntiCheat.cs`, `ServerFunctions/anticheat.js`

### Atomic Steps
1. Server validates all moves
2. Reject invalid moves from client
3. Log suspicious patterns
4. Create report button in UI
5. Store reports in Firestore

### Verification Conditions
- [ ] Modified client cannot execute invalid moves
- [ ] Reports stored correctly
- [ ] Suspicious activity logged

---

## Task W5-008: Implement ELO Cloud Function
**Priority**: Critical  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Feature: ELO Rating Calculations  
**SKILL Dependency**: SKILL-003

### Description
Firebase Cloud Function for ELO updates.

### Code Location
`ServerFunctions/elo.js`

### Atomic Steps
1. Create `onMatchComplete` function
2. Calculate new ELO using formula from PRD
3. Apply Mars multiplier if applicable
4. Write MatchRecord to Firestore (all required columns)
5. Update player documents

### Verification Conditions
- [ ] ELO updates correctly after match
- [ ] Mars matches give 1.5x K-factor
- [ ] MatchRecord has all 12 required fields

---

# WAVE 6: Theme & Polish (SKILL-004)

## Task W6-001: Create Carpet Pattern Materials
**Priority**: Medium  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Feature: Visual Theme Customization  
**SKILL Dependency**: SKILL-004

### Description
Create tileable carpet pattern materials.

### Code Location
`Assets/Materials/Carpets/`

### Atomic Steps
1. Source/create Guba pattern texture
2. Source/create Karabakh pattern texture
3. Source/create Shirvan pattern texture
4. Source/create Tabriz pattern texture
5. Create materials with proper tiling

### Verification Conditions
- [ ] 4 carpet materials exist
- [ ] Patterns tile seamlessly
- [ ] Colors match Azerbaijani originals

---

## Task W6-002: Create Board Skins
**Priority**: Medium  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Feature: Visual Theme Customization  
**SKILL Dependency**: SKILL-004

### Description
Create board skin variants with cultural motifs.

### Code Location
`Assets/Materials/Wood/`, `Assets/Prefabs/Board/`

### Atomic Steps
1. Create OldBaku skin (stone texture, fortress motif)
2. Create MaidenTower skin (tower carving)
3. Create FlamesTowers skin (modern, sleek)
4. Create ShekiPalace skin (ornate, colorful)
5. Add as ScriptableObject variants

### Verification Conditions
- [ ] 4 board skins selectable
- [ ] Skins swap in settings
- [ ] Textures render correctly on mobile

---

## Task W6-003: Implement Audio System
**Priority**: Medium  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Feature: Audio Experience  
**SKILL Dependency**: SKILL-004

### Description
Add all sound effects and music.

### Code Location
`Assets/Audio/`, `Assets/Scripts/Audio/AudioManager.cs`

### Atomic Steps
1. Source/create dice roll sounds (5 variants)
2. Source/create checker click sounds (3 variants)
3. Source/create victory tar flourish
4. Source/create defeat ney melody
5. Implement AudioManager with pooling

### Verification Conditions
- [ ] Dice rolls play sound
- [ ] Checker moves play sound
- [ ] Victory/defeat music plays

---

## Task W6-004: Implement Animation Polish
**Priority**: Medium  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Visual fidelity  
**SKILL Dependency**: None

### Description
Add juice animations throughout UI.

### Code Location
`Assets/Scripts/UI/Animations/`

### Atomic Steps
1. Button press scale animation
2. Checker placement bounce
3. Score increment animation
4. ELO change reveal animation
5. Victory confetti effect

### Verification Conditions
- [ ] Buttons feel tactile
- [ ] Animations are smooth (60 FPS)
- [ ] Animations can be reduced (accessibility)

---

## Task W6-005: Implement Colorblind Mode
**Priority**: Medium  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Accessibility  
**SKILL Dependency**: None

### Description
Add patterns to differentiate checker colors.

### Code Location
`Assets/Scripts/Accessibility/ColorblindMode.cs`

### Atomic Steps
1. Create checker variant with stripe pattern (White)
2. Create checker variant with dot pattern (Black)
3. Toggle in accessibility settings
4. Update board point colors for clarity

### Verification Conditions
- [ ] Checkers distinguishable without color
- [ ] Mode toggleable in settings
- [ ] No visual artifacts

---

## Task W6-006: Implement Power Save Mode
**Priority**: Low  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Performance - battery efficiency  
**SKILL Dependency**: None

### Description
30 FPS mode for battery conservation.

### Code Location
`Assets/Scripts/Core/PowerSaveMode.cs`

### Atomic Steps
1. Add power save toggle in settings
2. Reduce target frame rate to 30
3. Reduce physics simulation quality
4. Disable non-essential particle effects
5. Monitor battery usage

### Verification Conditions
- [ ] Frame rate drops to 30 in power save
- [ ] Game remains playable
- [ ] Battery usage decreases (test metric)

---

# WAVE 7: Integration & Testing

## Task W7-001: End-to-End Solo Game Test
**Priority**: Critical  
**Estimated Time**: 2 hours  
**Gherkin Reference**: All solo game features  
**SKILL Dependency**: All

### Description
Full playthrough test of solo mode.

### Verification Conditions
- [ ] Start game against AI
- [ ] Complete full game to victory/defeat
- [ ] Move history recorded
- [ ] Win type detected correctly
- [ ] No crashes or errors

### Test Artifact
```
Recorded video of full game playthrough
```

---

## Task W7-002: End-to-End Multiplayer Test
**Priority**: Critical  
**Estimated Time**: 3 hours  
**Gherkin Reference**: All multiplayer features  
**SKILL Dependency**: All

### Description
Two-device multiplayer test.

### Verification Conditions
- [ ] Matchmaking finds opponent
- [ ] Game syncs between devices
- [ ] Dice results match on both
- [ ] ELO updates after match
- [ ] Reconnection works

### Test Artifact
```
Recorded video of multiplayer match (both devices)
```

---

## Task W7-003: Rule Compliance Audit
**Priority**: Critical  
**Estimated Time**: 2 hours  
**Gherkin Reference**: All rule features  
**SKILL Dependency**: SKILL-001

### Description
Verify all Long Nardi rules are correctly implemented.

### Verification Conditions
- [ ] Head rule enforced with exceptions
- [ ] No hitting (checkers coexist)
- [ ] Bridge rule prevents illegal primes
- [ ] Counter-clockwise movement only
- [ ] Mars/Oin detection correct

### Test Artifact
```
Rule compliance checklist with pass/fail for each scenario
```

---

## Task W7-004: Performance Profiling
**Priority**: High  
**Estimated Time**: 2 hours  
**Gherkin Reference**: Non-functional requirements (PRD)  
**SKILL Dependency**: None

### Description
Profile app against PRD performance targets.

### Verification Conditions
- [ ] 60 FPS during gameplay (Unity Profiler)
- [ ] < 5 second cold start
- [ ] < 150 MB installed size
- [ ] < 512 MB RAM peak
- [ ] < 8% battery per hour

### Test Artifact
```
Performance report with metrics and profiler screenshots
```

---

## Task W7-005: Build iOS and Android
**Priority**: Critical  
**Estimated Time**: 3 hours  
**Gherkin Reference**: Cross-platform  
**SKILL Dependency**: None

### Description
Create release builds for both platforms.

### Atomic Steps
1. Configure iOS build settings
2. Configure Android build settings
3. Build .ipa for iOS
4. Build .apk/.aab for Android
5. Test on physical devices

### Verification Conditions
- [ ] iOS build runs on iPhone
- [ ] Android build runs on device
- [ ] No platform-specific bugs
- [ ] App store requirements met

---

## Task W7-006: Documentation Finalization
**Priority**: Medium  
**Estimated Time**: 2 hours  
**Gherkin Reference**: N/A  
**SKILL Dependency**: None

### Description
Finalize all project documentation.

### Atomic Steps
1. Update README with setup instructions
2. Document all Skills with usage examples
3. Create CONTRIBUTING guide
4. Add license file
5. Archive decision journal

### Verification Conditions
- [ ] New developer can setup project from docs
- [ ] All Skills documented
- [ ] Decision journal complete

---

## NextAgentConfig
```json
{
  "completedStage": 4,
  "nextStage": 5,
  "nextAgent": "Developer",
  "requiredInput": "04_em_task_breakdown.md",
  "expectedOutput": "Codebase implementation",
  "currentWave": 1,
  "validationCriteria": [
    "Each task produces atomic code (<15 lines per commit)",
    "Verification conditions met before proceeding",
    "Walkthrough artifacts created for complex tasks",
    "State updated after each task"
  ]
}
```

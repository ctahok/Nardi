# Long Nardi - Gherkin Specifications (Stage 3: Tech Lead)

@LongNardi @GameRules @Multiplayer

## Document Control
| Field | Value |
|-------|-------|
| Version | 1.0.0 |
| Status | Draft |
| Author | Tech Lead Agent |
| Input Artifact | `02_pm_prd.md` |
| SKILL Dependencies | SKILL-001, SKILL-002, SKILL-003, SKILL-004, SKILL-005 |

---

# Feature: Long Narde Core Movement Rules
# SKILL-001: LongNardeRules

@Critical @SKILL-001
Feature: Long Narde Board Setup
  As a Long Nardi player
  I want the board to be set up correctly
  So that I can play an authentic game

  Background:
    Given a new game is started
    And the board has 24 points numbered 1 to 24

  @Setup
  Scenario: Initial checker placement for White
    Then White should have 15 checkers on point 24
    And point 24 should be White's "Head" position
    And White should bear off towards point 1

  @Setup
  Scenario: Initial checker placement for Black
    Then Black should have 15 checkers on point 12
    And point 12 should be Black's "Head" position
    And Black should bear off towards points 1 through 12 (via 24)

  @Setup
  Scenario: Board orientation
    Then both players should move counter-clockwise
    And White moves from 24 towards 1
    And Black moves from 12 towards 1 (wrapping through 24)

---

@Critical @SKILL-001 @HeadRule
Feature: Head Rule Enforcement
  As a Long Nardi player
  I want the Head rule to be strictly enforced
  So that the game follows authentic Azerbaijani rules

  Background:
    Given it is White's turn
    And White has checkers on point 24 (Head)
    And no checkers have been moved from Head this turn

  @HeadRule
  Scenario: First checker from Head is allowed
    When White rolls dice showing 5 and 3
    And White moves a checker from point 24 to point 19 (using 5)
    Then the move should be valid
    And headMovedThisTurn should be true

  @HeadRule
  Scenario: Second checker from Head is blocked
    Given White has already moved one checker from Head this turn
    When White attempts to move another checker from point 24
    Then the move should be rejected
    And error message should say "Head rule: only one checker may leave the Head per turn"

  @HeadRule @Exception
  Scenario Outline: Double exception on first turn - 6-6
    Given it is the very first turn of the game
    And White rolls <dice>
    When White moves first checker from point 24
    Then White should be allowed to move a second checker from point 24
    Because "Opening doubles 6-6, 4-4, or 3-3 allow two Head moves"

    Examples:
      | dice  |
      | 6, 6  |
      | 4, 4  |
      | 3, 3  |

  @HeadRule @Exception
  Scenario: Non-qualifying doubles do not get exception
    Given it is the very first turn of the game
    And White rolls 5, 5
    When White moves first checker from point 24
    Then White should NOT be allowed to move a second checker from point 24

---

@Critical @SKILL-001 @NoHitting
Feature: No Hitting Rule (Safe Points)
  As a Long Nardi player
  I want all points to be safe from hitting
  So that the game differs from Western Backgammon

  @NoHitting
  Scenario: Landing on opponent's single checker
    Given Black has 1 checker on point 20
    And White has a checker on point 24
    When White rolls 4
    And White moves checker from 24 to 20
    Then the move should be valid
    And both checkers should coexist on point 20
    And Black's checker should NOT be sent to the bar

  @NoHitting
  Scenario: Bar should always be empty
    Given a game is in progress
    Then the bar should always have 0 checkers for both players

---

@High @SKILL-001 @Blocking
Feature: Blocking and Bridge Rules
  As a Long Nardi player
  I want blocking rules to be enforced
  So that fair play is maintained

  @Blocking
  Scenario: Two checkers create a block
    Given White has 2 checkers on point 18
    And Black attempts to land on point 18
    Then Black's move should be rejected
    And error message should say "Point 18 is blocked"

  @BridgeRule
  Scenario: Bridge rule prevents total blockade
    Given White has 2+ checkers on points 18, 17, 16, 15, 14, 13
    And Black has all remaining checkers behind point 19
    When White attempts to complete the 6-point prime
    Then the move should be rejected if it would trap all Black checkers
    And error message should say "Bridge rule: cannot block all opponent checkers"

  @BridgeRule
  Scenario: Bridge is allowed if opponent has escaped checkers
    Given White has 2+ checkers on points 18, 17, 16, 15, 14, 13
    And Black has at least one checker past point 13
    Then the 6-point prime is legal

---

@High @SKILL-001 @Movement
Feature: Checker Movement Mechanics
  As a Long Nardi player
  I want to move checkers according to dice rolls
  So that I can progress towards bearing off

  @Movement
  Scenario: Valid move using single die
    Given White has a checker on point 20
    And White rolls 5 and 3
    When White moves checker from 20 to 15 (using 5)
    Then the move should be valid
    And dice value 5 should be marked as used
    And dice value 3 should remain available

  @Movement
  Scenario: Using both dice on same checker
    Given White has a checker on point 24
    And White rolls 5 and 3
    When White moves checker from 24 to 19 (using 5)
    And White moves same checker from 19 to 16 (using 3)
    Then both moves should be valid
    And checker should end on point 16

  @Movement @Doubles
  Scenario: Doubles give four moves
    Given White rolls 4 and 4
    Then White should have 4 moves of 4 pips each
    And White can distribute these across multiple checkers
    But still respecting Head rule (max 1 from Head unless exception)

  @Movement
  Scenario: Forced to use higher die when only one move possible
    Given White can only make one legal move
    And the options are using 5 or using 3
    Then White must use the 5 (higher value)

---

@High @SKILL-001 @BearingOff
Feature: Bearing Off Checkers
  As a Long Nardi player
  I want to bear off my checkers
  So that I can win the game

  Background:
    Given all of White's checkers are in the home quadrant (points 1-6)

  @BearingOff
  Scenario: Exact roll bears off
    Given White has a checker on point 4
    And White rolls 4
    When White bears off the checker from point 4
    Then the move should be valid
    And White's bear off count should increase by 1

  @BearingOff
  Scenario: Higher roll bears off from lower point
    Given White has a checker on point 3
    And White has no checkers on points 4, 5, 6
    And White rolls 5
    When White bears off the checker from point 3
    Then the move should be valid (using the 5 to bear off from 3)

  @BearingOff
  Scenario: Cannot bear off with checkers outside home
    Given White has 14 checkers in home quadrant
    And White has 1 checker on point 10
    When White attempts to bear off
    Then the move should be rejected
    And error message should say "All checkers must be in home quadrant to bear off"

---

@High @SKILL-001 @WinConditions
Feature: Win Condition Detection
  As a Long Nardi player
  I want win conditions to be detected automatically
  So that the game ends correctly

  @Win @Normal
  Scenario: Normal win
    Given White bears off their 15th checker
    And Black has at least 1 checker borne off
    Then the game should end
    And White should be declared winner
    And win type should be "Normal"
    And White should receive 1 point

  @Win @Mars
  Scenario: Mars (double points)
    Given White bears off their 15th checker
    And Black has 0 checkers borne off
    And Black has no checkers in White's home quadrant
    Then win type should be "Mars"
    And White should receive 2 points

  @Win @Oin
  Scenario: Oin (triple points - rare)
    Given White bears off their 15th checker
    And Black has 0 checkers borne off
    And Black has at least 1 checker in White's home quadrant (points 1-6)
    Then win type should be "Oin"
    And White should receive 3 points

---

# Feature: Dice Physics
# SKILL-002: DicePhysics

@High @SKILL-002
Feature: 3D Dice Rolling
  As a player
  I want realistic dice physics
  So that the game feels immersive

  @DicePhysics
  Scenario: Dice throw responds to gesture
    Given it is my turn
    When I perform a swipe gesture on the dice area
    Then the dice should be thrown with force proportional to swipe speed
    And the dice should tumble realistically
    And the dice should bounce off board edges

  @DicePhysics
  Scenario: Dice settle within time limit
    When dice are thrown
    Then they should come to rest within 3 seconds
    If not settled, force early settle animation

  @DicePhysics
  Scenario: Dice result detection
    When dice have settled
    Then the upward-facing value should be detected via raycast
    And the values should be displayed in the UI
    And the values should be added to the game state

  @DicePhysics @Haptic
  Scenario: Haptic feedback on dice events
    When dice bounce on the board
    Then device should vibrate lightly
    When dice settle showing doubles
    Then device should vibrate with long pulse

  @DicePhysics @Multiplayer
  Scenario: Server-authoritative dice in online play
    Given I am in an online match
    When I throw dice
    Then the random seed should come from the server
    And both players should see identical results
    And results should be tamper-proof

---

# Feature: ELO Rating System
# SKILL-003: ELORating

@High @SKILL-003
Feature: ELO Rating Calculations
  As a competitive player
  I want my ELO to update correctly
  So that I can track my skill progression

  @ELO
  Scenario: ELO update after normal win
    Given Player A has ELO 1200
    And Player B has ELO 1200
    When Player A wins with Normal victory
    Then Player A's new ELO should be approximately 1216
    And Player B's new ELO should be approximately 1184
    And the change should be recorded in match history

  @ELO @Mars
  Scenario: ELO update after Mars win
    Given Player A has ELO 1200
    And Player B has ELO 1200
    When Player A wins with Mars victory
    Then the K-factor should be multiplied by 1.5
    And Player A's new ELO should be approximately 1224
    And Player B's new ELO should be approximately 1176

  @ELO @Underdog
  Scenario: Underdog win gives more points
    Given Player A has ELO 1000
    And Player B has ELO 1400
    When Player A wins
    Then Player A should gain significantly more than 16 points
    And Player B should lose significantly more than 16 points

  @ELO @DataPreservation
  Scenario: Full match record is preserved
    When a match completes
    Then a MatchRecord should be written to database
    And it should include all required fields:
      | match_id | player1_id | player1_elo_before | player1_elo_after |
      | player2_id | player2_elo_before | player2_elo_after |
      | winner_id | win_type | move_count | duration_seconds |
    And the record should never be deleted

---

@Medium @SKILL-003
Feature: Matchmaking
  As a competitive player
  I want to be matched with similar-skill opponents
  So that games are fair and engaging

  @Matchmaking
  Scenario: ELO-based matching
    Given I am searching for a match
    And my ELO is 1247
    Then I should be matched with players between 1147-1347 (±100 tolerance)
    And tolerance should expand over time if no match found

  @Matchmaking
  Scenario: Match found notification
    When a suitable opponent is found
    Then I should see their avatar and ELO
    And I should have 10 seconds to accept
    And declining returns me to queue

---

# Feature: Azerbaijani Theme System
# SKILL-004: AzerbaijaniTheme

@Medium @SKILL-004
Feature: Visual Theme Customization
  As a player
  I want to customize the visual theme
  So that I can personalize my experience

  @Theme @Carpets
  Scenario Outline: Carpet background selection
    Given I am on the settings screen
    When I select the <pattern> carpet pattern
    Then the game background should display <pattern> design
    And the pattern should tile seamlessly

    Examples:
      | pattern   |
      | Guba      |
      | Karabakh  |
      | Shirvan   |
      | Tabriz    |

  @Theme @Boards
  Scenario Outline: Board skin selection
    Given I am on the settings screen
    When I select the <motif> board skin
    Then the board should display <motif> carved wood design
    And the texture should have realistic depth

    Examples:
      | motif        |
      | OldBaku      |
      | MaidenTower  |
      | FlamesTowers |
      | ShekiPalace  |

  @Theme @Extensibility
  Scenario: Adding new theme assets
    Given a new carpet pattern "Baku" is added to the asset bundle
    Then it should appear in the settings without app update
    And existing patterns should remain available
    And no data migration should be required

---

@Medium @SKILL-004
Feature: Audio Experience
  As a player
  I want immersive audio
  So that the game feels tactile and cultural

  @Audio
  Scenario: Dice roll sound
    When I throw the dice
    Then I should hear wood clatter
    And the sound should vary slightly each throw

  @Audio
  Scenario: Checker movement sound
    When I move a checker
    Then I should hear a satisfying click
    And stacking should play stone-on-stone sound

  @Audio
  Scenario: Victory music
    When I win a match
    Then I should hear a tar (string instrument) flourish
    And the music should be approximately 3 seconds

  @Audio @Settings
  Scenario: Independent audio controls
    Given I am on settings
    Then I should be able to toggle SFX independently
    And I should be able to toggle ambient audio independently
    And I should be able to toggle music independently

---

# Feature: Game History and Replay
# SKILL-005: GameHistory

@Medium @SKILL-005
Feature: Move History Recording
  As a player
  I want my moves recorded
  So that I can review and learn

  @History
  Scenario: Move recording
    When I make a move from point 24 to point 19
    Then a Move record should be created with:
      | turnNumber | playerId | diceRoll | fromPoint | toPoint | timestamp |
    And the move should be appended to moveHistory array

  @History
  Scenario: View move log during game
    Given I am in a game
    When I tap the History button
    Then I should see a scrollable list of all moves
    And each move should show turn number, dice, and positions

  @Replay
  Scenario: Replay completed game
    Given I am viewing my match history
    When I select a completed match
    And I tap "View Replay"
    Then I should see the board at initial position
    And I should be able to step forward through each move
    And I should be able to step backward
    And I should see dice values for each turn

---

# Feature: Multiplayer Synchronization

@High @Multiplayer
Feature: Real-time Game Synchronization
  As an online player
  I want moves to sync in real-time
  So that both players see the same game state

  @Sync
  Scenario: Move synchronization
    Given I am in an online match
    When my opponent makes a move
    Then I should see the move animate within 100ms
    And my game state should match theirs exactly

  @Sync @Reconnection
  Scenario: Reconnection after disconnect
    Given I disconnected from an online match
    When I reconnect within 30 seconds
    Then I should rejoin the same match
    And my board state should be synchronized
    And my timer should resume from where it was

  @Sync @TurnTimer
  Scenario: Turn timer enforcement
    Given it is my turn
    And I have 60 seconds to move
    When 60 seconds elapse without a move
    Then my turn should be forfeited
    And the game should proceed to opponent's turn

---

# Feature: Onboarding

@High @Onboarding
Feature: New Player Tutorial
  As a new player
  I want an interactive tutorial
  So that I can learn Long Nardi rules

  @Tutorial
  Scenario: Tutorial covers Head rule
    Given I am in the tutorial
    When I reach the Head rule section
    Then the tutorial should highlight point 24 (White's Head)
    And it should explain "Only one checker may leave this point per turn"
    And I should practice making a Head move
    And I should be prevented from moving a second checker from Head

  @Tutorial
  Scenario: Tutorial covers no-hitting
    Given I am in the tutorial
    When I reach the no-hitting section
    Then the tutorial should show opponent's checker
    And it should explain "In Long Nardi, you cannot hit opponent's checkers"
    And I should practice landing on a point with opponent's checker
    And both checkers should coexist

  @Tutorial
  Scenario: Tutorial covers Mars
    Given I am in the tutorial
    When I reach the win conditions section
    Then the tutorial should explain "Mars = 2x points when opponent has none borne off"
    And it should show an example Mars position

---

## NextAgentConfig
```json
{
  "completedStage": 3,
  "nextStage": 4,
  "nextAgent": "EngineeringManager",
  "requiredInput": "03_tl_gherkin_specs.feature",
  "expectedOutput": "04_em_task_breakdown.md",
  "validationCriteria": [
    "All scenarios mapped to tasks",
    "Tasks have verification conditions",
    "Tasks are atomic (<15 lines code)",
    "Dependencies clearly defined",
    "Wave structure established"
  ]
}
```

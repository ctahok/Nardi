# Long Nardi - Development Setup Guide

## Quick Start

### Prerequisites
- Unity 2022.3 LTS or later
- .NET Standard 2.1
- Android SDK (for Android builds)
- Xcode 14+ (for iOS builds, macOS only)

### Install Dependencies

1. **Photon Fusion**
   - Open Unity Package Manager (Window > Package Manager)
   - Add package from git URL: `https://github.com/PhotonEngine/Fusion`
   - Or download from Unity Asset Store: "Photon Fusion"

2. **Firebase SDK**
   - Download Firebase Unity SDK from https://firebase.google.com/download/unity
   - Import `FirebaseAuth.unitypackage` and `FirebaseDatabase.unitypackage`

3. **TextMeshPro** (built-in)
   - Should auto-import when opening project
   - If not: Window > Package Manager > search "TextMeshPro" > Install

### Project Structure

```
LongNardi/
├── Assets/
│   ├── Scenes/
│   │   └── TestScene.unity          # Main test scene
│   ├── Scripts/
│   │   ├── Core/                    # Game state, board, moves
│   │   ├── Rules/                   # Move validation, head rule, bridge
│   │   ├── Physics/                 # Dice throwing, haptics
│   │   ├── Network/                 # Photon Fusion multiplayer
│   │   ├── UI/                      # Menus, board view, settings
│   │   ├── Theme/                   # Carpet patterns, board skins
│   │   ├── Audio/                   # Sound manager
│   │   ├── ELO/                     # Rating calculations
│   │   ├── Testing/                 # Test suites (W7-001 to W7-004)
│   │   ├── Accessibility/           # Colorblind mode
│   │   └── Performance/             # Power save mode
│   ├── Prefabs/
│   │   ├── Board/                   # Board game object
│   │   ├── Checkers/                # White/Black checker prefabs
│   │   └── Dice/                    # 3D dice prefabs
│   ├── Materials/
│   │   ├── Carpets/                 # Guba, Karabakh, Shirvan, Tabriz
│   │   └── Wood/                    # Old Baku, Maiden Tower, etc.
│   └── Audio/
│       ├── SFX/                     # Dice, checker clicks
│       └── Ambient/                 # Tar, Ney music
├── ServerFunctions/
│   └── elo.js                       # Firebase Cloud Function for ELO
└── Tests/
    └── EditMode/                    # Unit tests
```

### Running Tests

#### Option 1: Run All Tests (Recommended)
```bash
# Open TestScene.unity in Unity Editor
# In Hierarchy, find "GameManager" GameObject
# In Inspector, enable test components:
#   - SoloGameTest: Check "Run On Start"
#   - MultiplayerGameTest: Check "Run On Start"
#   - RuleComplianceAudit: Check "Run On Start"
#   - PerformanceProfiler: Check "Run On Start"
# Press Play
```

#### Option 2: Run Individual Tests
Right-click any test script in Inspector:
- **SoloGameTest** → Context Menu → "Run Solo Game Test"
- **MultiplayerGameTest** → Context Menu → "Run Multiplayer Test"
- **RuleComplianceAudit** → Context Menu → "Run Rule Compliance Audit"
- **PerformanceProfiler** → Context Menu → "Run Performance Profile"

#### Option 3: Run from Unity Test Runner
```bash
# Window > General > Test Runner
# PlayMode tab
# Click "Run All"
```

### Performance Monitoring

The **PerformanceProfiler** shows real-time stats in the Game view:

```
FPS: 60 | RAM: 245MB
```

- **Green FPS** = >55 FPS (good)
- **Red FPS** = <55 FPS (needs optimization)

### Building for Mobile

#### Android Build
```bash
# File > Build Settings
# Select "Android"
# Click "Switch Platform"
# Player Settings:
#   - Minimum API Level: Android 7.0 (API 24)
#   - Target API Level: Android 13 (API 33)
#   - Scripting Backend: IL2CPP
#   - Target Architectures: ARM64
# Click "Build" → LongNardi.apk
```

#### iOS Build
```bash
# File > Build Settings
# Select "iOS"
# Click "Switch Platform"
# Player Settings:
#   - Minimum iOS Version: 12.0
#   - Target SDK: Device SDK
#   - Architecture: ARM64
# Click "Build" → Xcode project
# Open .xcodeproj in Xcode
# Sign with Apple Developer account
# Build to device
```

### Expected Test Results

#### W7-001: Solo Game Test (8 tests)
- ✓ Game initialization
- ✓ Dice rolling
- ✓ Basic moves
- ✓ Head rule enforcement
- ✓ Blocking
- ✓ Move history
- ✓ Win detection
- ✓ AI opponent

#### W7-002: Multiplayer Test (9 tests)
- ✓ Network connection (host + client)
- ✓ Matchmaking & ELO pairing
- ✓ Dice synchronization
- ✓ Move synchronization
- ✓ Turn timer
- ✓ Reconnection logic
- ✓ Anti-cheat validation
- ✓ Win detection & ELO update
- ✓ Latency performance

#### W7-003: Rule Compliance Audit (24+ scenarios)
- ✓ Board setup (White point 24, Black point 12)
- ✓ Head rule (1 checker/turn, 6-6/4-4/3-3 exception)
- ✓ No hitting (checkers coexist)
- ✓ Blocking (2+ checkers)
- ✓ Bridge rule (no 6-point primes trapping all)
- ✓ Movement mechanics
- ✓ Bearing off
- ✓ Win conditions (Normal/Mars/Oin)

#### W7-004: Performance Profile (8 tests)
- ✓ Load time <5s
- ✓ 60 FPS stable
- ✓ Memory <512MB
- ✓ Build size <150MB
- ✓ Rendering optimized
- ✓ Physics <3s settle
- ✓ Network <100ms latency
- ✓ Battery <8%/hour

### Troubleshooting

#### "Photon Fusion not found"
```bash
# Install Photon Fusion from Asset Store or Package Manager
# Tools > Photon > Fusion > Setup
```

#### "Firebase SDK missing"
```bash
# Download from https://firebase.google.com/download/unity
# Import FirebaseAuth and FirebaseDatabase packages
# Assets > Import Package > Custom Package
```

#### "Compile errors"
```bash
# Ensure Unity 2022.3 LTS
# .NET Standard 2.1 compatibility level
# Edit > Project Settings > Player > Other Settings > Api Compatibility Level
```

#### Low FPS in editor
```bash
# Editor FPS is not representative
# Build to device for accurate performance
# Or use Profiler: Window > Analysis > Profiler
```

### Next Steps

1. **Run all tests** to verify implementation
2. **Open Unity Profiler** (Window > Analysis > Profiler) for detailed metrics
3. **Build to Android/iOS** for mobile testing
4. **Configure Firebase** project for ELO sync
5. **Configure Photon** App ID for multiplayer

### Performance Targets

| Metric | Target | Critical |
|--------|--------|----------|
| FPS | 60 | >55 |
| Load Time | <5s | <7s |
| Memory | <512MB | <640MB |
| Build Size | <150MB | <200MB |
| Latency | <100ms | <150ms |
| Battery | <8%/hour | <10%/hour |

### Contact & Support

- **Tech Stack**: `/artifacts/00_tech_stack_rules.md`
- **PRD**: `/artifacts/02_pm_prd.md`
- **Gherkin Specs**: `/artifacts/03_tl_gherkin_specs.feature`
- **Task Breakdown**: `/artifacts/04_em_task_breakdown.md`

---

**Ready to test!** Open Unity, load `TestScene.unity`, and press Play. All tests will run automatically if "Run On Start" is enabled.

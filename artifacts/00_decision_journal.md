# Long Nardi - Decision Journal

## Purpose
Glass Box Protocol: Logging all architectural and implementation decisions with full rationale.

---

## Decision Block #001
**Timestamp**: Stage 1 - Architect Initialization  
**Context**: Selecting primary game engine and tech stack for Long Nardi

### Options Considered

| Option | Pros | Cons |
|--------|------|------|
| **Unity + C#** | Industry standard, excellent 3D physics, Photon integration, asset store | Larger build size, licensing costs at scale |
| **Godot + GDScript** | Open source, lightweight, good 2D/3D | Smaller ecosystem, less multiplayer tooling |
| **Flutter + Flame** | Single codebase, Dart familiarity | Weak 3D support, no native physics engine |
| **Unreal Engine** | Photorealistic graphics | Overkill for board game, steep learning curve |

### Rationale
**Selected: Unity + C#** with Photon Fusion for multiplayer

1. **3D Physics Requirement**: Unity's PhysX engine provides hyper-realistic dice physics (tumble, bounce, vibration) out of the box
2. **Cross-Platform**: Single codebase deploys to iOS/Android with native performance
3. **Multiplayer**: Photon Fusion offers authoritative server, ELO matchmaking APIs, and proven scale
4. **Asset Pipeline**: Azerbaijani carpet textures and wood-carved boards can leverage Unity's material system
5. **Battery Efficiency**: Unity's render pipeline can be optimized for mobile (LOD, occlusion culling)

---

## Decision Block #002
**Timestamp**: Stage 2 - Product Manager PRD  
**Context**: Defining the "Vibe" (Visual Personality) for Long Nardi

### Options Considered

| Option | Pros | Cons |
|--------|------|------|
| Modern Minimalist | Clean, universal appeal | Loses cultural identity |
| Ottoman Imperial | Ornate, impressive | Not specifically Azerbaijani |
| Soviet Retro | Nostalgic for older players | Negative associations |
| **Heritage Meets Precision** | Authentic Azerbaijani, modern UX | Requires careful asset curation |

### Rationale
**Selected: "Heritage Meets Precision"**

1. **Cultural Authenticity**: Guba/Karabakh carpet patterns are distinctly Azerbaijani, not generic "Middle Eastern"
2. **Modern Execution**: Glassmorphism UI elements over traditional backgrounds create contemporary feel
3. **Competitive Positioning**: No other Nardi app has this level of cultural detail
4. **Extensibility**: Carpet/board themes can be expanded for regional varieties (Shirvan, Tabriz)
5. **Audio Identity**: Tar and ney instruments are culturally appropriate and legally clearable

---

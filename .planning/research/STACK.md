# Technology Stack Research

**Project:** Long Nardi Mobile Game  
**Date:** 2026-02-04  
**Domain:** Mobile Board Games, Multiplayer

---

## Recommended Stack

| Layer | Technology | Version | Purpose |
|-------|-----------|---------|---------|
| **Game Engine** | Unity | 2022.3 LTS | Core development |
| **Networking** | Photon Fusion 2 | Latest | Multiplayer synchronization |
| **Backend** | Firebase | - | Auth, database, analytics |
| **Cloud Functions** | Firebase Functions | Node.js 18 | ELO calculations |
| **Physics** | Unity PhysX | Built-in | Dice simulation |
| **Audio** | Unity Audio | Built-in | SFX and music |
| **UI** | Unity UI + TextMeshPro | Built-in | Interface |

---

## Engine Comparison

### Why Unity (Not Godot/Unreal)

| Factor | Unity | Godot | Unreal |
|--------|-------|-------|--------|
| Mobile Optimization | ⭐⭐⭐ | ⭐⭐ | ⭐⭐ |
| Multiplayer Support | ⭐⭐⭐ | ⭐ | ⭐⭐ |
| Board Game Examples | ⭐⭐⭐ | ⭐⭐ | ⭐ |
| Build Size | ⭐⭐⭐ | ⭐⭐⭐ | ⭐ |
| Learning Curve | ⭐⭐ | ⭐⭐⭐ | ⭐ |
| Community | ⭐⭐⭐ | ⭐⭐ | ⭐⭐⭐ |
| Cost | Free (until $200K) | Free | 5% revenue |

**Verdict:** Unity is industry standard for mobile board games with best multiplayer ecosystem.

---

## Networking: Photon Fusion 2

### Why Photon Fusion (Not Mirror/Netcode)

**Photon Fusion 2 Advantages:**
- ✅ Server-authoritative by design (anti-cheat)
- ✅ Built for Unity (seamless integration)
- ✅ State synchronization (efficient bandwidth)
- ✅ Tick-based simulation (consistent)
- ✅ Lag compensation (fair play)
- ✅ Free for development (pay when scaling)

**Competitor Comparison:**

| Feature | Photon Fusion | Mirror | Unity Netcode |
|---------|--------------|--------|---------------|
| Server Authority | ⭐⭐⭐ | ⭐⭐ | ⭐⭐ |
| Ease of Use | ⭐⭐⭐ | ⭐⭐ | ⭐⭐ |
| Performance | ⭐⭐⭐ | ⭐⭐ | ⭐⭐⭐ |
| Documentation | ⭐⭐⭐ | ⭐⭐ | ⭐⭐⭐ |
| Price | Pay-as-grow | Free | Free |

### Photon Fusion Key Concepts

**Network Simulation Loop:**
```
Tick-based simulation at consistent time steps
NetworkBehaviour base class for all synced objects
State synchronization with delta compression
```

**Replication Modes:**
- **Server Mode:** Dedicated server, best for competitive
- **Host Mode:** One player is host, good for casual
- **Shared Mode:** All clients equal, vulnerable to cheating

**For Long Nardi:** Use Server Mode (authoritative, anti-cheat)

### Performance Optimization

**Object Pooling:**
```csharp
// Critical for checkers/dice spawning
// Pre-instantiate instead of Instantiate/Destroy
NetworkObjectProvider for pooling
```

**Tick Rate Configuration:**
```
Server Tick Rate: 30-60 ticks/second
Send Rate: 30 messages/second
Interpolation Delay: 100ms
```

**Interest Management:**
- Only sync visible/active objects
- Reduce bandwidth by 80%
- Critical for 1000+ concurrent games

---

## Backend: Firebase

### Why Firebase

**Advantages:**
- ✅ Free tier generous (50K reads/day)
- ✅ Real-time database (live leaderboards)
- ✅ Authentication (Google, Apple, Anonymous)
- ✅ Cloud Functions (serverless logic)
- ✅ Analytics (user behavior)
- ✅ Crashlytics (stability monitoring)

**Services Used:**

| Service | Purpose | Usage |
|---------|---------|-------|
| **Authentication** | User login | Anonymous + Google + Apple |
| **Realtime DB** | Game state, ELO | Leaderboards, match history |
| **Cloud Functions** | ELO calculations | Post-match rating updates |
| **Analytics** | User tracking | Retention, engagement |
| **Crashlytics** | Error tracking | Stability monitoring |

### Firebase Pricing

**Spark Plan (Free):**
- Auth: 10K users/month
- Database: 100 simultaneous connections
- Cloud Functions: 125K invocations/month
- **Sufficient for:** 0-10K MAU

**Blaze Plan (Pay-as-you-go):**
- Database: $5/GB stored
- Functions: $0.40/million invocations
- **Required for:** 10K+ MAU

**Estimated Costs:**
- 10K users: $0 (Spark)
- 100K users: ~$50/month
- 1M users: ~$500/month

---

## Physics: Unity PhysX

### Dice Physics Configuration

**Rigidbody Settings:**
```
Mass: 0.025 kg (realistic for die)
Drag: 0.5
Angular Drag: 0.5
Use Gravity: true
Interpolate: Interpolate
Collision Detection: Continuous
```

**Collider Settings:**
```
Box Collider (slightly smaller than visual)
Size: 0.018 x 0.018 x 0.018
Center: 0, 0, 0
```

**Physics Material:**
```
Dynamic Friction: 0.6
Static Friction: 0.6
Bounciness: 0.4
Friction Combine: Average
Bounce Combine: Average
```

### Performance Considerations

**Settle Detection:**
```csharp
// Check velocity magnitude < threshold
// Timeout after 3 seconds
// Force damping if needed
```

**Mobile Optimization:**
- Reduce physics timestep on low-end devices
- Disable physics when dice at rest
- Use trigger colliders for board boundaries

---

## Audio System

### Audio Categories

| Category | Format | Load Type | Compression |
|----------|--------|-----------|-------------|
| Music (Mugham) | Ogg Vorbis | Streaming | High quality |
| SFX (Dice) | WAV | Decompress on load | Low (short) |
| Ambient | Ogg Vorbis | Compressed in memory | Medium |

### Audio Manager Architecture

```csharp
public class AudioManager : MonoBehaviour
{
    // Pools for concurrent sounds
    private Queue<AudioSource> sfxPool;
    
    // Background music
    private AudioSource musicSource;
    
    // Settings persistence
    private float masterVolume = 1.0f;
    private float sfxVolume = 1.0f;
    private float musicVolume = 0.7f;
}
```

### Platform Considerations

**iOS:**
- Use Unity Audio (no special requirements)
- Support silent mode detection
- Background audio handling

**Android:**
- Low-latency audio on some devices
- Volume button handling
- Audio focus management

---

## Build Configuration

### Target Platforms

| Platform | Minimum Version | Architecture |
|----------|-----------------|--------------|
| iOS | 12.0 | ARM64 |
| Android | 7.0 (API 24) | ARM64, ARMv7 |

### Build Settings

**iOS:**
```
Target SDK: Device SDK
Target minimum iOS: 12.0
Architecture: ARM64
Scripting Backend: IL2CPP
API Compatibility: .NET Standard 2.1
```

**Android:**
```
Target API: 33 (Android 13)
Minimum API: 24 (Android 7.0)
Scripting Backend: IL2CPP
Target Architectures: ARM64
Build System: Gradle
```

### Build Size Optimization

**IL2CPP Configuration:**
```
C++ Compiler: Release
Engine Stripping: Medium
Script Debugging: Disabled
```

**Asset Optimization:**
- Texture compression: ASTC (iOS), ETC2 (Android)
- Mesh compression: Medium
- Audio compression: Vorbis for music, ADPCM for SFX

**Expected Sizes:**
- iOS: 120-140 MB
- Android: 110-130 MB

---

## Performance Targets

### Runtime Performance

| Metric | Target | Acceptable | Measurement |
|--------|--------|------------|-------------|
| FPS | 60 | 55+ | Unity Profiler |
| Frame Time | 16.6ms | 18ms | Unity Profiler |
| Memory | 300MB | 512MB | Profiler / Xcode |
| Loading | 3s | 5s | Stopwatch |
| Battery | 6%/hr | 8%/hr | Device logs |

### Network Performance

| Metric | Target | Acceptable |
|--------|--------|------------|
| Latency | <100ms | <150ms |
| Packet Loss | <1% | <3% |
| Jitter | <20ms | <50ms |
| Bandwidth | <5KB/s | <10KB/s |

---

## Development Tools

### Required Tools

| Tool | Purpose | Cost |
|------|---------|------|
| Unity Editor | Development | Free |
| Visual Studio / Rider | Coding | Free / $149 |
| Photon Dashboard | Multiplayer mgmt | Free tier |
| Firebase Console | Backend mgmt | Free tier |
| Xcode (Mac) | iOS build | Free |
| Android Studio | Android build | Free |

### Recommended Assets

| Asset | Purpose | Cost |
|-------|---------|------|
| TextMeshPro | UI text | Free (built-in) |
| DOTween | Animations | Free |
| Odin Inspector | Editor tools | $55 |

---

## Dependencies

### Unity Packages

```json
{
  "dependencies": {
    "com.unity.textmeshpro": "3.0.6",
    "com.unity.physics": "1.0.0",
    "com.unity.netcode.gameobjects": "1.5.0",
    "com.unity.services.core": "1.12.0"
  }
}
```

### External SDKs

1. **Photon Fusion 2**
   - Import from Asset Store
   - App ID required (free from Photon dashboard)

2. **Firebase Unity SDK**
   - Download from firebase.google.com
   - Import FirebaseAuth, FirebaseDatabase

3. **Unity IAP (optional)**
   - Built-in package
   - Configure for App Store / Play Store

---

## Security Considerations

### Anti-Cheat Measures

1. **Server-Authoritative:**
   - Never trust client
   - Validate all moves server-side
   - Rollback invalid actions

2. **Move Validation:**
   - Check dice match server seed
   - Verify move is legal
   - Prevent duplicate moves

3. **Rate Limiting:**
   - Max 1 move/second
   - Detect bot patterns
   - Ban suspicious accounts

### Data Security

1. **Player Data:**
   - Encrypt sensitive data
   - Use HTTPS for all requests
   - Follow GDPR/privacy laws

2. **Authentication:**
   - Use Firebase Auth tokens
   - Refresh tokens regularly
   - Secure account linking

---

## Scalability Plan

### Phase 1: Launch (0-10K users)
- Photon: Shared Cloud (free)
- Firebase: Spark plan (free)
- CDN: Not needed
- Estimated cost: $0

### Phase 2: Growth (10K-100K users)
- Photon: Premium Cloud ($95/month)
- Firebase: Blaze plan (~$50/month)
- CDN: Firebase Hosting
- Estimated cost: $145/month

### Phase 3: Scale (100K-1M users)
- Photon: Enterprise (custom pricing)
- Firebase: Blaze plan (~$500/month)
- CDN: CloudFlare
- Estimated cost: $1000+/month

---

## Migration Path

### If Unity Fails

**Alternative: Godot**
- Rewrite in GDScript
- Use WebRTC for multiplayer (more complex)
- Pros: Open source, smaller builds
- Cons: Less multiplayer support, smaller community

**Alternative: Flutter + Flame**
- Dart language
- Good for 2D games
- Firebase integration good
- Cons: No built-in multiplayer

---

## Summary

**Recommended Stack:**
- **Engine:** Unity 2022.3 LTS
- **Networking:** Photon Fusion 2 (Server Mode)
- **Backend:** Firebase (Auth, Realtime DB, Functions)
- **Physics:** Unity PhysX
- **Audio:** Unity Audio

**Why This Stack:**
- Industry standard for mobile board games
- Best multiplayer support
- Scales from 0 to 1M users
- Strong anti-cheat capabilities
- Cost-effective (free to start)

**Confidence:** HIGH - This is battle-tested by thousands of mobile games.

---

**Sources:**
- Photon Engine Documentation
- Unity Documentation
- Firebase Documentation
- Apptopia: Top Board Game Apps Analysis
- Gamedev Reports: Multiplayer Framework Comparison

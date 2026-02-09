# Backgammon Sound Effects - Free Sources

## Required Sound Files

Place these MP3 files in `LongNardi/assets/sounds/`:

1. **dice_roll.mp3** - Dice rolling and tumbling sound
2. **checker_move.mp3** - Checker clicking on board
3. **checker_stack.mp3** - Multiple checkers stacking (optional)
4. **bear_off.mp3** - Checker removal/bear-off sound
5. **win.mp3** - Victory fanfare
6. **lose.mp3** - Defeat sound (optional)
7. **doubles.mp3** - Special doubles notification

## Free Sound Sources

### 1. Freesound.org (Best Option)
**URL:** https://freesound.org

**Search Terms:**
- "dice roll" → dice_roll.mp3
- "wood click" or "checker click" → checker_move.mp3
- "wood stack" → checker_stack.mp3
- "success" or "fanfare" → win.mp3
- "fail" → lose.mp3
- "ding" or "bell" → doubles.mp3

**Recommended Sounds:**
- **Dice Roll:** https://freesound.org/people/InspectorJ/sounds/410725/ (Dice, Multiple, Rolling)
- **Checker Move:** https://freesound.org/people/kwahmah_02/sounds/256116/ (Wood Click)
- **Win Sound:** https://freesound.org/people/FunWithSound/sounds/456966/ (Success Fanfare)

**License:** Most sounds on Freesound are CC0 (Public Domain) or CC-BY (attribution required)

### 2. Zapsplat.com
**URL:** https://www.zapsplat.com

**Free with account** (attribution in credits)

**Search Terms:**
- "dice" → Great dice rolling sounds
- "wood block" → Checker movement
- "game win" → Victory sounds

### 3. Mixkit.co
**URL:** https://mixkit.co/free-sound-effects/

**License:** Free to use, no attribution required

**Categories:**
- Game/Multimedia → dice and click sounds
- Bells/Alarms → doubles notification

### 4. OpenGameArt.org
**URL:** https://opengameart.org/art-search-advanced?keys=dice

**License:** Varies (check individual sounds)

### 5. BBC Sound Effects
**URL:** http://bbcsfx.acropolis.org.uk/

**Search:** "dice", "wood", "game"
**License:** Free for personal/educational use

## Quick Download Instructions

1. **Create account** on Freesound.org (free)
2. **Download these specific sounds:**
   - Dice: https://freesound.org/people/InspectorJ/sounds/410725/
   - Wood Click: https://freesound.org/people/kwahmah_02/sounds/256116/
   - Success: https://freesound.org/people/FunWithSound/sounds/456966/
3. **Rename files:**
   - 410725__inspectorj__dice-roll.wav → dice_roll.mp3 (convert to MP3)
   - 256116__kwahmah-02__wood-click.wav → checker_move.mp3
   - 456966__funwithsound__success.wav → win.mp3
4. **Convert to MP3** using:
   - Online: https://online-audio-converter.com/
   - Command line: `ffmpeg -i input.wav -b:a 128k output.mp3`
5. **Place in** `LongNardi/assets/sounds/`

## Sound Specifications

- **Format:** MP3 (128kbps recommended)
- **Duration:** 
  - Dice: 0.5-1.5 seconds
  - Checker: 0.1-0.3 seconds
  - Win/Lose: 1-3 seconds
  - Doubles: 0.3-0.5 seconds
- **Sample Rate:** 44100 Hz
- **Channels:** Mono or Stereo

## Alternative: Generate Sounds

If you can't download sounds, the game already has **Web Audio API fallback** that generates simple tones. The sounds will work but won't be as realistic.

## Testing Sounds

After adding MP3 files:

1. Open `nardi-premium.html` in browser
2. Open Console (F12)
3. Look for: "Sound file [name] not found" messages
4. If no errors → sounds loaded successfully
5. Play game and verify each sound plays correctly

## Attribution (If Required)

If using CC-BY licensed sounds, add to credits:

```
Sound Effects:
- Dice Roll by InspectorJ (freesound.org) - CC-BY 3.0
- Wood Click by kwahmah_02 (freesound.org) - CC0
- Success Fanfare by FunWithSound (freesound.org) - CC0
```

---

**Current Status:** Game uses Web Audio API fallback tones. Real sounds will enhance experience significantly!

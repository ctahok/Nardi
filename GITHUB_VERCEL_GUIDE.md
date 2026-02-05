# Long Nardi - GitHub, Vercel & WebGL Guide

**Date:** 2026-02-04  
**Project:** Long Nardi - Azerbaijani Backgammon  
**Status:** Phase 01 Complete

---

## PART 1: GitHub Repository Setup ✅

### Step 1: Create GitHub Repository

1. Go to https://github.com
2. Click "New Repository"
3. Name: `long-nardi` (or your preferred name)
4. Make it Public or Private
5. **DO NOT** initialize with README (we already have one)
6. Click "Create Repository"

### Step 2: Push Local Code to GitHub

**Option A: Using Git Command Line (Recommended)**

Open terminal/command prompt and run:

```bash
# Navigate to project
cd C:\TFS\RSDC_Nardi

# Add remote repository (replace YOUR_USERNAME with your GitHub username)
git remote add origin https://github.com/YOUR_USERNAME/long-nardi.git

# Rename branch to main (optional but recommended)
git branch -M main

# Push to GitHub
git push -u origin main
```

**Option B: Using GitHub Desktop (Easier)**

1. Download GitHub Desktop: https://desktop.github.com
2. Click "Add existing repository"
3. Select folder: `C:\TFS\RSDC_Nardi`
4. Click "Publish repository"
5. Sign in to GitHub
6. Click "Publish"

### Step 3: Verify Upload

Check that these are uploaded:
- ✅ `LongNardi/` folder (Unity project)
- ✅ `artifacts/` folder (Planning docs)
- ✅ `.planning/` folder (Research & roadmap)
- ✅ `README.md`

### Repository Structure After Push

```
long-nardi/ (GitHub repo)
├── .git/                      # Git metadata
├── LongNardi/                 # Unity project
│   ├── Assets/
│   │   ├── Scripts/          # All C# code
│   │   ├── Scenes/           # Unity scenes
│   │   └── ...
│   ├── demo.html             # Web demo
│   └── demo-fixed.html       # Fixed web demo
├── artifacts/                 # RSDC planning artifacts
├── .planning/                 # Research & roadmap
├── .gitignore                # Git ignore file
└── README.md                 # Project readme
```

---

## PART 2: HTML5 Demo (No Unity Required) 🎮

### Quick Start - Play Immediately

**Two versions available:**

#### Version A: Original Demo (Simplified, has bugs)
- File: `demo.html`
- Location: `C:\TFS\RSDC_Nardi\LongNardi\demo.html`
- **Just double-click to open in browser**

#### Version B: Fixed Demo (RECOMMENDED) ✅
- File: `demo-fixed.html` **(NEW - Just Created)**
- Location: `C:\TFS\RSDC_Nardi\LongNardi\demo-fixed.html`
- **Double-click to play - all bugs fixed!**

### What's Fixed in demo-fixed.html

✅ **Checker duplication bug** - Now properly subtracts from source  
✅ **Starting count display** - Shows 15 checkers with count badge  
✅ **Multiple roll bug** - Can't roll twice without playing  
✅ **Auto turn switching** - Turn ends automatically after both dice used  
✅ **Win detection** - Normal (1x) and Mars (3x)  
✅ **Cleaner UI** - Better checker stacking, responsive design

### Features in Fixed Demo

- **Single player vs Simple AI**
- **Counter-clockwise movement** (both players)
- **Head Rule** (1 from start per turn, exception 6-6/4-4/3-3)
- **No hitting** (checkers coexist)
- **Blocking** (2+ opponent checkers block)
- **Bearing off** (home quadrant points 1-6)
- **Win types:** Normal (1x), Mars (3x)

### How to Play the Demo

1. **Open** `demo-fixed.html` in Chrome/Firefox/Edge
2. **Click "Roll Dice"**
3. **Click a white checker** to select it
4. **Click green dot (●)** to move to valid destination
5. **Use both dice**, then click "End Turn"
6. **AI will play** automatically
7. **First to bear off 15 checkers wins!**

### Hosting on Vercel (Web Demo Only)

**You CAN host the HTML5 demo on Vercel:**

1. **Push to GitHub first** (see Part 1)
2. Go to https://vercel.com
3. Sign up with GitHub
4. Click "New Project"
5. Import your `long-nardi` repository
6. **Configure:**
   - Framework: `Other`
   - Root Directory: `LongNardi`
   - Build Command: (leave empty)
   - Output Directory: (leave empty)
7. Click "Deploy"
8. **Vercel will host `demo-fixed.html` at:**
   - `https://your-project.vercel.app/demo-fixed.html`

**Note:** This only hosts the simplified HTML5 demo, not the full Unity game.

---

## PART 3: WebGL Build for Full Game 🌐

### IMPORTANT: Requires Unity

To build the **full Unity game** for web, you need:
- ✅ Unity 2022.3 LTS installed
- ✅ WebGL Build Support module

### Step-by-Step WebGL Build

#### Step 1: Install Unity WebGL Support

1. Open **Unity Hub**
2. Click **Installs** tab
3. Click gear icon on Unity 2022.3
4. Click **Add Modules**
5. Check **"WebGL Build Support"**
6. Click **Install**

#### Step 2: Open Project in Unity

1. Unity Hub → **Projects** tab
2. Click **Add**
3. Select folder: `C:\TFS\RSDC_Nardi\LongNardi`
4. Click **Open**

#### Step 3: Configure WebGL Build Settings

1. **File → Build Settings**
2. Select **WebGL** platform
3. Click **Switch Platform** (takes a few minutes)
4. Click **Player Settings** button

**Player Settings:**
```
Resolution and Presentation:
- Default Canvas Width: 1280
- Default Canvas Height: 720

Publishing Settings:
- Compression Format: Gzip
- Name: Long Nardi
- Template: Default
```

#### Step 4: Build WebGL

1. **File → Build Settings**
2. Click **Build**
3. Create folder: `WebGL_Build`
4. Click **Select Folder**
5. Wait for build (5-10 minutes)

**Build Output:**
```
WebGL_Build/
├── index.html          # Main entry point
├── Build/
│   ├── webgl.data.gz
│   ├── webgl.framework.js.gz
│   └── webgl.wasm.gz
└── TemplateData/       # Unity logo, styles
```

#### Step 5: Deploy to Vercel

**Option A: Manual Upload**

1. Go to https://vercel.com
2. Click "New Project"
3. Click "Upload" tab
4. Drag `WebGL_Build` folder
5. Click "Deploy"

**Option B: Git Integration (Better)**

1. Create new folder in your repo:
```bash
mkdir WebGL
copy WebGL_Build\* WebGL\
git add WebGL/
git commit -m "Add WebGL build"
git push
```

2. On Vercel:
   - Import your repository
   - Root Directory: `WebGL`
   - Framework: `Other`
   - Deploy

**Your game will be live at:**
`https://long-nardi.vercel.app`

---

## Summary: What You Can Do RIGHT NOW

### ✅ Without Unity (Immediate)

| Action | File | How |
|--------|------|-----|
| **Play demo** | `demo-fixed.html` | Double-click, opens in browser |
| **Push to GitHub** | All files | Git commands or GitHub Desktop |
| **Host on Vercel** | HTML5 demo | Import GitHub repo to Vercel |

### ⚠️ Requires Unity Installation

| Action | Requirements | Result |
|--------|--------------|--------|
| **Build WebGL** | Unity + WebGL module | Full game in browser |
| **Build iOS/Android** | Unity + platform SDKs | Mobile apps |
| **Test multiplayer** | Unity + Photon | Online play |
| **Edit code** | Unity + IDE | Modify gameplay |

---

## Quick Reference Commands

### Git Commands

```bash
# Push to GitHub
git add .
git commit -m "Your message"
git push origin main

# Check status
git status

# View history
git log --oneline
```

### Unity Build Commands

```bash
# Via Unity CLI (advanced)
Unity -quit -batchmode -buildWebGLPlayer "C:\Build\WebGL"
```

---

## Recommendations

### For Immediate Testing:
✅ **Use `demo-fixed.html`** - Opens in any browser, no installation needed

### For Sharing with Friends:
✅ **Push to GitHub** → **Deploy to Vercel** (free hosting)

### For Full Experience:
⚠️ **Install Unity 2022.3 LTS** → **Build WebGL** → **Deploy**

### For Mobile App Stores:
⚠️ **Requires Unity** → **Build iOS/Android** → **Submit to App Store/Play Store**

---

## Need Help?

### HTML5 Demo Issues:
- Check browser console (F12) for errors
- Try Chrome or Firefox
- Disable ad blockers

### Unity Build Issues:
- Ensure WebGL module installed
- Check build logs in Unity Console
- Try Development Build first (easier debugging)

### Vercel Deployment Issues:
- Check build logs on Vercel dashboard
- Verify GitHub repo is public (or connect private)
- Ensure correct root directory selected

---

## Next Steps

1. ✅ **Right now:** Play `demo-fixed.html` in browser
2. 📋 **Today:** Push to GitHub for backup
3. 🌐 **This week:** Deploy HTML5 demo to Vercel
4. ⚙️ **Soon:** Install Unity for full WebGL build
5. 📱 **Later:** Build mobile apps for stores

---

**Questions? Check the documentation:**
- `LongNardi/QUICK_START.txt` - Quick reference
- `LongNardi/DEV_SETUP.md` - Full setup guide
- `LongNardi/PROJECT_SUMMARY.md` - Project overview

---

*Guide created 2026-02-04 - Phase 01 Complete*

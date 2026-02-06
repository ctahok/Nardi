# Long Nardi - Vercel Deployment Guide

## Quick Deploy (2 minutes)

### Step 1: Login to Vercel
```bash
vercel login
```
- This will open a browser window
- Click "Continue with GitHub" or create account
- Authorize Vercel

### Step 2: Deploy
```bash
cd /mnt/c/TFS/RSDC_Nardi/vercel-deploy
vercel --prod
```

### Step 3: Get Your URL
After deployment, you'll see:
```
🔍  Inspect: https://vercel.com/ctahok/nardi/xxxxxxxx
✅  Production: https://nardi-xxx.vercel.app
```

**Your demo will be live at:** `https://nardi-xxx.vercel.app`

---

## What's Deployed?

### Main Demo: `/`
- **Features:** Complete game with custom variant toggle
- **URL:** `https://your-url.vercel.app/`

### Test Suite: `/test`
- **Features:** Automated tests for custom variant
- **URL:** `https://your-url.vercel.app/test`

---

## Custom Domain (Optional)

To use a custom domain:
1. Go to Vercel Dashboard: https://vercel.com/dashboard
2. Select your project
3. Go to "Settings" → "Domains"
4. Add your domain (e.g., `nardi-game.com`)

---

## Updating the Deployment

After making changes:
```bash
cd /mnt/c/TFS/RSDC_Nardi/vercel-deploy
vercel --prod
```

Or enable Git Integration:
1. Go to Vercel Dashboard
2. Import your GitHub repo
3. Auto-deploy on every push to main

---

**Deployed:** 2026-02-06
**Version:** Phase 01 Complete (Custom Variant + Bug Fixes)

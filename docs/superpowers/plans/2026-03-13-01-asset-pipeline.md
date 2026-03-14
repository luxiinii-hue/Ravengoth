# Phase 01: Asset Pipeline — Implementation Plan

> **For agentic workers:** REQUIRED: Use superpowers:subagent-driven-development (if subagents available) or superpowers:executing-plans to implement this plan. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Process all raw assets from `Potential Assets/` — split sprite sheets, clean up backgrounds, organize into Unity's `Assets/` folder structure, and verify imports.

**Architecture:** Python scripts + ImageMagick + rembg for processing outside Unity; results copied into Unity project's Assets folder where Unity auto-imports them. Unity sprite import settings configured via `.meta` files or manual inspector setup.

**Tech Stack:** Python 3 + Pillow, ImageMagick (`magick`), `rembg` (GPU-accelerated via CUDA), `exiftool`

---

## File Map

**Scripts to create (temporary, in project root):**
- `tools/split_ui_spritesheet.py` — splits UI asset spritesheet into individual icons
- `tools/split_map_assets.py` — extracts individual vegetation/prop sprites from Assets_source sheets
- `tools/process_characters.py` — resizes character art to game-appropriate sizes, ensures clean transparency

**Unity destination folders to create:**
- `RavenGoth/Assets/Art/Characters/`
- `RavenGoth/Assets/Art/Effects/Aiza/`
- `RavenGoth/Assets/Art/Effects/Generic/`
- `RavenGoth/Assets/Art/Environment/`
- `RavenGoth/Assets/Art/Icons/Skills/`
- `RavenGoth/Assets/Art/Icons/UI/`
- `RavenGoth/Assets/Art/UI/`
- `RavenGoth/Assets/Fonts/`
- `RavenGoth/Assets/Audio/Music/` (placeholder)
- `RavenGoth/Assets/Audio/SFX/` (placeholder)

---

### Task 1: Create Unity folder structure

**Files:**
- Create: All destination folders listed above

- [ ] **Step 1: Create the full folder hierarchy inside RavenGoth/Assets**

```bash
mkdir -p RavenGoth/Assets/{Art/{Characters,Effects/{Aiza,Generic},Environment,Icons/{Skills,UI},UI},Fonts,Audio/{Music,SFX},Animations/{Characters,Effects},Prefabs/{Characters,Enemies,Projectiles,Effects,Environment},Scripts/{Core,Characters,Combat,Enemies,Camp,Level,UI,Data},ScriptableObjects/{Characters,Abilities,Enemies,SkillTree},Resources}
```

- [ ] **Step 2: Verify structure exists**

```bash
find RavenGoth/Assets -type d | head -40
```

- [ ] **Step 3: Commit**

```bash
git add RavenGoth/Assets/
git commit -m "chore: create Unity project folder structure"
```

---

### Task 2: Process and import character sprites

The four character PNGs are single-pose illustrations at varying sizes:
- Aïza.png: 2830x2641 (very large, needs downsizing)
- Raa(w)r.png: 755x793
- GoblinMage.png: 653x640
- WoodElf.png: 267x592

All need to be:
1. Background-removed (rembg) if needed — inspect first
2. Resized to consistent game-scale (target: ~128-200px tall for in-game sprites)
3. Saved as clean PNGs with transparency

**Files:**
- Create: `tools/process_characters.py`
- Output: `RavenGoth/Assets/Art/Characters/{Aiza,Raawr,GoblinMage,WoodElf}.png`

- [ ] **Step 1: Inspect current character sprites for background quality**

```bash
cd "Potential Assets/Characters"
for f in *.png; do exiftool -ImageSize -BitDepth -ColorType "$f"; done
```

Check if backgrounds are already transparent or need rembg processing.

- [ ] **Step 2: Write character processing script**

```python
# tools/process_characters.py
"""
Process character sprites:
- Remove background if needed (rembg)
- Resize to consistent game height (180px tall, preserve aspect ratio)
- Save to Unity Assets folder
"""
from PIL import Image
from rembg import remove
import os

SOURCE_DIR = "Potential Assets/Characters"
DEST_DIR = "RavenGoth/Assets/Art/Characters"
TARGET_HEIGHT = 180  # pixels — adjust for game feel

# Map source filenames to clean output names
CHARACTER_MAP = {
    "Aïza.png": "Aiza.png",
    "Raa(w)r.png": "Raawr.png",
    "GoblinMage.png": "GoblinMage.png",
    "WoodElf.png": "WoodElf.png",
}

os.makedirs(DEST_DIR, exist_ok=True)

for src_name, dst_name in CHARACTER_MAP.items():
    src_path = os.path.join(SOURCE_DIR, src_name)
    dst_path = os.path.join(DEST_DIR, dst_name)

    img = Image.open(src_path).convert("RGBA")

    # Check if background removal is needed (if not already transparent)
    # rembg is safe to run even on already-transparent images
    img = remove(img)

    # Resize preserving aspect ratio
    aspect = img.width / img.height
    new_height = TARGET_HEIGHT
    new_width = int(new_height * aspect)
    img = img.resize((new_width, new_height), Image.LANCZOS)

    # Trim transparent borders
    bbox = img.getbbox()
    if bbox:
        img = img.crop(bbox)

    img.save(dst_path)
    print(f"Processed {src_name} -> {dst_name} ({img.size[0]}x{img.size[1]})")

print("Done! Character sprites saved to", DEST_DIR)
```

- [ ] **Step 3: Run the processing script**

```bash
python tools/process_characters.py
```

Expected: 4 cleaned, resized PNGs in `RavenGoth/Assets/Art/Characters/`

- [ ] **Step 4: Visually verify output** — open each processed sprite and confirm clean transparency and appropriate size.

- [ ] **Step 5: Commit**

```bash
git add RavenGoth/Assets/Art/Characters/ tools/process_characters.py
git commit -m "feat: process and import character sprites"
```

---

### Task 3: Split UI spritesheet

The UI spritesheet (`UI asset spritesheet.jpg`, 1408x768) contains 8 icons in a 4x2 grid. Each icon is approximately 352x384. These are: STR, SPEED, HP, MAGICKA, Settings, Inventory, SkillTree, Bestiary.

**Files:**
- Create: `tools/split_ui_spritesheet.py`
- Output: 8 individual PNGs in `RavenGoth/Assets/Art/Icons/UI/`

- [ ] **Step 1: Write UI spritesheet splitter**

```python
# tools/split_ui_spritesheet.py
"""
Split the 4x2 UI spritesheet into individual icon PNGs.
Grid: 4 columns x 2 rows, source is 1408x768 -> each cell ~352x384
"""
from PIL import Image
from rembg import remove
import os

SRC = "Potential Assets/UI Assets/UI asset spritesheet.jpg"
DEST = "RavenGoth/Assets/Art/Icons/UI"
os.makedirs(DEST, exist_ok=True)

img = Image.open(SRC)
cols, rows = 4, 2
cell_w = img.width // cols   # 352
cell_h = img.height // rows  # 384

# Name each cell (left-to-right, top-to-bottom) based on visual inspection
NAMES = [
    "Icon_STR",      "Icon_SPEED",    "Icon_HP",       "Icon_MAGICKA",
    "Icon_Settings",  "Icon_Inventory", "Icon_SkillTree", "Icon_Bestiary",
]

for idx, name in enumerate(NAMES):
    col = idx % cols
    row = idx // cols
    x = col * cell_w
    y = row * cell_h
    cell = img.crop((x, y, x + cell_w, y + cell_h)).convert("RGBA")

    # Remove white/light background
    cell = remove(cell)

    # Trim transparent borders
    bbox = cell.getbbox()
    if bbox:
        cell = cell.crop(bbox)

    cell.save(os.path.join(DEST, f"{name}.png"))
    print(f"Extracted {name} ({cell.size[0]}x{cell.size[1]})")

print("Done!")
```

- [ ] **Step 2: Run splitter**

```bash
python tools/split_ui_spritesheet.py
```

- [ ] **Step 3: Verify 8 individual icon PNGs exist with clean transparency**

- [ ] **Step 4: Commit**

```bash
git add RavenGoth/Assets/Art/Icons/UI/ tools/split_ui_spritesheet.py
git commit -m "feat: split UI spritesheet into individual icons"
```

---

### Task 4: Split map/environment asset sheets

`Assets_source.png` and `Assets_source_1.png` (both 688x384) are packed sprite sheets with trees, bushes, and vegetation props. These appear to be the same image duplicated. We need to extract individual props.

**Files:**
- Create: `tools/split_map_assets.py`
- Output: Individual prop PNGs in `RavenGoth/Assets/Art/Environment/`

- [ ] **Step 1: Compare the two source files to confirm if they're duplicates**

```bash
magick compare -metric AE "Potential Assets/Mapelements/Assets_source.png" "Potential Assets/Mapelements/Assets_source_1.png" null: 2>&1
```

If AE=0, they're identical and we only need to process one.

- [ ] **Step 2: Write map asset splitter**

Since these are irregularly packed (not a grid), we use connected-component extraction:

```python
# tools/split_map_assets.py
"""
Extract individual sprites from the packed vegetation spritesheet.
Uses alpha-channel connected components to find each sprite.
"""
from PIL import Image
import numpy as np
from scipy import ndimage
import os

SRC = "Potential Assets/Mapelements/Assets_source.png"
DEST = "RavenGoth/Assets/Art/Environment"
os.makedirs(DEST, exist_ok=True)

img = Image.open(SRC).convert("RGBA")
arr = np.array(img)

# Create binary mask from alpha channel (non-transparent pixels)
alpha = arr[:, :, 3]
mask = alpha > 10  # threshold to ignore anti-aliasing artifacts

# Label connected components
labeled, num_features = ndimage.label(mask)
print(f"Found {num_features} sprites")

MIN_SIZE = 16  # ignore components smaller than 16x16

count = 0
for i in range(1, num_features + 1):
    component = labeled == i
    rows_any = np.any(component, axis=1)
    cols_any = np.any(component, axis=0)
    y_min, y_max = np.where(rows_any)[0][[0, -1]]
    x_min, x_max = np.where(cols_any)[0][[0, -1]]

    w = x_max - x_min + 1
    h = y_max - y_min + 1

    if w < MIN_SIZE or h < MIN_SIZE:
        continue

    sprite = img.crop((x_min, y_min, x_max + 1, y_max + 1))
    sprite.save(os.path.join(DEST, f"vegetation_{count:03d}.png"))
    print(f"  vegetation_{count:03d}: {w}x{h}")
    count += 1

print(f"Extracted {count} sprites to {DEST}")
```

- [ ] **Step 3: Run splitter and inspect results**

```bash
pip install scipy  # if not already installed
python tools/split_map_assets.py
```

- [ ] **Step 4: Manually review extracted sprites** — some may need merging (tree trunk + canopy split apart) or discarding.

- [ ] **Step 5: Commit**

```bash
git add RavenGoth/Assets/Art/Environment/ tools/split_map_assets.py
git commit -m "feat: extract environment sprites from asset sheet"
```

---

### Task 5: Copy Ent character animation frames

The Ent sprites are already individual 128x128 frames — just copy them over.

**Files:**
- Copy: `Potential Assets/Mapelements/Ent_*.png` → `RavenGoth/Assets/Art/Environment/`

- [ ] **Step 1: Copy Ent sprites**

```bash
cp "Potential Assets/Mapelements/Ent_man"*.png RavenGoth/Assets/Art/Environment/
cp "Potential Assets/Mapelements/Ent_woman"*.png RavenGoth/Assets/Art/Environment/
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Art/Environment/Ent_*
git commit -m "feat: import Ent character animation frames"
```

---

### Task 6: Copy and organize spell effect frames

Spell effects are already individual frames. Copy and organize by spell.

**Files:**
- Copy: `Potential Assets/Spell effects/StarShot_Q/` → `RavenGoth/Assets/Art/Effects/Aiza/StarShot/`
- Copy: `Potential Assets/Spell effects/Supernova_R/` → `RavenGoth/Assets/Art/Effects/Aiza/Supernova/`
- Copy: `Potential Assets/Spell effects/Dark-Bolt*` → `RavenGoth/Assets/Art/Effects/Generic/DarkBolt/`
- Copy: `Potential Assets/Spell effects/Fire-bomb*` → `RavenGoth/Assets/Art/Effects/Generic/FireBomb/`
- Copy: `Potential Assets/Spell effects/Lightning*` → `RavenGoth/Assets/Art/Effects/Generic/Lightning/`

- [ ] **Step 1: Create effect subdirectories and copy**

```bash
mkdir -p RavenGoth/Assets/Art/Effects/Aiza/{StarShot,Supernova}
mkdir -p RavenGoth/Assets/Art/Effects/Generic/{DarkBolt,FireBomb,Lightning}

cp "Potential Assets/Spell effects/StarShot_Q/"*.png RavenGoth/Assets/Art/Effects/Aiza/StarShot/
cp "Potential Assets/Spell effects/Supernova_R/"*.png RavenGoth/Assets/Art/Effects/Aiza/Supernova/
cp "Potential Assets/Spell effects/"Dark-Bolt*.png RavenGoth/Assets/Art/Effects/Generic/DarkBolt/
cp "Potential Assets/Spell effects/"Fire-bomb*.png RavenGoth/Assets/Art/Effects/Generic/FireBomb/
cp "Potential Assets/Spell effects/"Lightning*.png RavenGoth/Assets/Art/Effects/Generic/Lightning/
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Art/Effects/
git commit -m "feat: import spell effect animation frames"
```

---

### Task 7: Copy skill/spell icons

100 icon PNGs (50 + 50 variants). Copy all to a flat icons folder.

- [ ] **Step 1: Copy icons**

```bash
cp "Potential Assets/spellandskillicons/"*.png RavenGoth/Assets/Art/Icons/Skills/
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Art/Icons/Skills/
git commit -m "feat: import skill and spell icons"
```

---

### Task 8: Copy pre-split UI icons

The individual UI icons (HP, STR, MAGICKA, etc.) from `Potential Assets/UI Assets/` are already separate PNGs.

- [ ] **Step 1: Copy existing UI icons**

```bash
cp "Potential Assets/UI Assets/UI_Icon_"*.png RavenGoth/Assets/Art/Icons/UI/
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Art/Icons/UI/
git commit -m "feat: import individual UI icons"
```

---

### Task 9: Import fonts

- [ ] **Step 1: Copy fonts to Unity project**

```bash
cp "Potential Assets/fonts/"*.ttf RavenGoth/Assets/Fonts/
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Fonts/
git commit -m "feat: import font files"
```

---

### Task 10: Final asset audit

- [ ] **Step 1: Count and verify all imported assets**

```bash
echo "=== Character Sprites ==="
ls RavenGoth/Assets/Art/Characters/
echo "=== Effects ==="
find RavenGoth/Assets/Art/Effects -name "*.png" | wc -l
echo "=== Environment ==="
ls RavenGoth/Assets/Art/Environment/
echo "=== Icons ==="
find RavenGoth/Assets/Art/Icons -name "*.png" | wc -l
echo "=== Fonts ==="
ls RavenGoth/Assets/Fonts/
```

- [ ] **Step 2: Document any missing assets that will need placeholders**

Expected gaps:
- No tilemap tiles for gameplay levels (gothic city walls, floors, etc.)
- No enemy sprites
- No audio files (music, SFX)
- No projectile sprites (comet, tendril, etc.)

These will be created as simple placeholders in their respective implementation phases.

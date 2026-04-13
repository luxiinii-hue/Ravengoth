"""Batch-generate gothic city props for Ravengoth."""
import concurrent.futures
import traceback
from generate_prop import generate_prop

# Gothic city props - each tuple: (Name, prompt, height_px)
PROPS = [
    # City/Street props
    ("GothicFountain",
     "pixel art top-down 2D game prop, broken gothic stone fountain with dark water, cracked basin, gargoyle spout, dark fantasy style, black background, no text",
     128),
    ("GargoyleStatue",
     "pixel art top-down 2D game prop, stone gargoyle statue perched on pedestal, gothic dark fantasy, weathered stone, black background, no text",
     96),
    ("GothicBrazier",
     "pixel art top-down 2D game prop, iron brazier with flickering orange fire, gothic dark fantasy medieval, ornate metalwork, black background, no text",
     80),
    ("HangingLantern",
     "pixel art top-down 2D game prop, wrought iron hanging lantern with dim orange glow, gothic medieval dark fantasy, black background, no text",
     64),
    ("BrokenPillar",
     "pixel art top-down 2D game prop, crumbling stone pillar broken at top, gothic ruins dark fantasy, moss and cracks, black background, no text",
     128),
    ("WoodenCoffin",
     "pixel art top-down 2D game prop, old wooden coffin slightly open, dark gothic horror, brass fittings, black background, no text",
     96),
    ("SkullPile",
     "pixel art top-down 2D game prop, small pile of skulls and bones on ground, gothic dark fantasy horror, black background, no text",
     64),
    ("SewerGrate",
     "pixel art top-down 2D game prop, iron sewer grate on stone floor, dark green slime, gothic city underground, black background, no text",
     64),
    ("RavenPerch",
     "pixel art top-down 2D game prop, wooden post with black raven sitting on top, gothic dark fantasy, black background, no text",
     96),
    ("GothicCandelabra",
     "pixel art top-down 2D game prop, tall standing candelabra with dripping candles, gothic dark fantasy, ornate iron, black background, no text",
     96),
    ("RuinedMarketStall",
     "pixel art top-down 2D game prop, destroyed wooden market stall with torn fabric awning, gothic medieval dark fantasy ruins, black background, no text",
     96),
    ("TorchSconce",
     "pixel art top-down 2D game prop, wall-mounted iron torch sconce with flame, gothic castle dark fantasy, black background, no text",
     64),
    ("DarkBookshelf",
     "pixel art top-down 2D game prop, tall dark wooden bookshelf with old dusty books, gothic library dark fantasy, black background, no text",
     128),
    ("BonePile",
     "pixel art top-down 2D game prop, scattered pile of bones and ribcage on dungeon floor, gothic dark fantasy horror, black background, no text",
     48),
    ("GothicArchway",
     "pixel art top-down 2D game prop, ornate gothic stone archway with pointed arch and carved details, dark fantasy cathedral entrance, black background, no text",
     160),
]

def gen_one(args):
    name, prompt, height = args
    try:
        return name, generate_prop(name, prompt, height), None
    except Exception as e:
        traceback.print_exc()
        return name, None, str(e)

if __name__ == "__main__":
    # Run 3 at a time to avoid rate limits
    results = []
    with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:
        futures = {pool.submit(gen_one, p): p[0] for p in PROPS}
        for f in concurrent.futures.as_completed(futures):
            name, path, err = f.result()
            if err:
                print(f"[FAIL] {name}: {err}")
            else:
                print(f"[OK]   {name}: {path}")
            results.append((name, path, err))

    print("\n=== SUMMARY ===")
    ok = [r for r in results if r[2] is None]
    fail = [r for r in results if r[2] is not None]
    print(f"Success: {len(ok)}/{len(results)}")
    for name, path, _ in ok:
        print(f"  + {name}")
    if fail:
        print(f"Failed: {len(fail)}")
        for name, _, err in fail:
            print(f"  - {name}: {err}")

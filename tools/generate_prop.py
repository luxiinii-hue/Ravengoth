"""Generate a single prop sprite using Replicate flux-schnell, then process it."""
import replicate
import urllib.request
import subprocess
import sys
import os

OUTDIR = os.path.join(os.path.dirname(__file__), "..", "Generated Props")

def generate_prop(name: str, prompt: str, height: int = 128):
    """Generate a prop, remove background, trim and resize."""
    os.makedirs(OUTDIR, exist_ok=True)
    raw_path = os.path.join(OUTDIR, f"{name}.png")
    nobg_path = os.path.join(OUTDIR, f"{name}_nobg.png")
    final_path = os.path.join(OUTDIR, f"{name}_final.png")

    if os.path.exists(final_path):
        print(f"[SKIP] {name} already exists at {final_path}")
        return final_path

    # 1. Generate with Replicate
    print(f"[GEN] {name}: {prompt}")
    output = replicate.run(
        "black-forest-labs/flux-schnell",
        input={
            "prompt": prompt,
            "num_outputs": 1,
            "aspect_ratio": "1:1",
            "output_format": "png",
            "go_fast": True,
        },
    )
    url = output[0].url if hasattr(output[0], "url") else str(output[0])
    print(f"[DL]  {name}: {url}")
    urllib.request.urlretrieve(url, raw_path)

    # 2. Remove background
    print(f"[BG]  {name}: removing background")
    subprocess.run(["rembg", "i", raw_path, nobg_path], check=True,
                   capture_output=True)

    # 3. Trim + resize
    print(f"[TRIM] {name}: trim + resize to {height}px")
    subprocess.run([
        "magick", nobg_path,
        "-trim", "+repage",
        "-resize", f"x{height}",
        "-filter", "Point",
        final_path,
    ], check=True, capture_output=True)

    print(f"[DONE] {name}: {final_path}")
    return final_path


if __name__ == "__main__":
    if len(sys.argv) < 3:
        print("Usage: python generate_prop.py <Name> <prompt> [height]")
        sys.exit(1)
    name = sys.argv[1]
    prompt = sys.argv[2]
    height = int(sys.argv[3]) if len(sys.argv) > 3 else 128
    generate_prop(name, prompt, height)

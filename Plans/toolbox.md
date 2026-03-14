# Pepruvia Development Toolbox
This file informs AI agents of available CLI tools and preferred usage patterns for this workspace.

## Image & Asset Processing
- **ImageMagick (`magick`)**: Use for batch resizing, format conversion, and spritesheet generation.
  - *Hint:* Prefer `magick` over `convert` (v7+ syntax).
- **FFmpeg (`ffmpeg`)**: Use for GIF creation and audio processing.
- **ExifTool (`exiftool`)**: Use to inspect image dimensions and metadata without loading the full file.

## Data & Text
- **jq (`jq`)**: Primary tool for querying and modifying `data/*.json` files.
- **ripgrep (`rg`)**: Use for fast, project-wide code searches.
- **bat (`bat`)**: Use for reading files with syntax highlighting (better for code context).

## Python Environment
- **Python 3.x**: Main engine runtime.
- **Pillow (PIL)**: Installed via pip. Use for custom pixel-level manipulation scripts.
- **pyg (pygame-ce)**: The game framework. Use for running/testing `main.py`.

## Documentation & Flow
- **Graphviz (`dot`)**: Use to visualize the `StateMachine` or complex logic flows.
- **Pandoc (`pandoc`)**: Use to export `.md` logs or plans to other formats if requested.

Microsoft.DotNet.SDK.8 for checking script compilation
rembg Tools are also installed With nvidia gpu
NVIDIA CUDA toolkit
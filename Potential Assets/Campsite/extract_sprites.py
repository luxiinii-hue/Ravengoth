import cv2
import numpy as np
import os

image_path = 'campsite_transparent.png'
out_dir = 'sprites'

if not os.path.exists(out_dir):
    os.makedirs(out_dir)

# Read the image with alpha channel
img = cv2.imread(image_path, cv2.IMREAD_UNCHANGED)
if img is None:
    print(f"Error: Could not read {image_path}")
    exit(1)

# Extract alpha channel
if img.shape[2] == 4:
    alpha_channel = img[:, :, 3]
else:
    print("Error: Image does not have an alpha channel")
    exit(1)

# Threshold the alpha channel to create a binary mask
_, mask = cv2.threshold(alpha_channel, 10, 255, cv2.THRESH_BINARY)

# Find contours
contours, _ = cv2.findContours(mask, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)

sprite_count = 0
for cnt in contours:
    # Filter out very small contours (noise)
    area = cv2.contourArea(cnt)
    if area < 50: # Adjust minimum area threshold if necessary
        continue

    # Get bounding box
    x, y, w, h = cv2.boundingRect(cnt)

    # Add a small padding (optional, maybe 1 pixel)
    pad = 2
    x1 = max(0, x - pad)
    y1 = max(0, y - pad)
    x2 = min(img.shape[1], x + w + pad)
    y2 = min(img.shape[0], y + h + pad)

    # Crop the image
    sprite = img[y1:y2, x1:x2]

    # Save the sprite
    sprite_filename = os.path.join(out_dir, f'sprite_{sprite_count:03d}.png')
    cv2.imwrite(sprite_filename, sprite)
    sprite_count += 1

print(f"Successfully extracted {sprite_count} sprites to the '{out_dir}' directory.")

"""
LAST SIGNAL - brand asset compositor.

Takes the Blender-rendered transparent artwork and produces the finished
presentation logo, application icon at every required size, Windows .ico,
macOS .icns and the copies that Unity imports for the main menu and player
icon.

Run:  python3 UnityProject/Tools/Branding/compose_branding.py
"""

import os
import struct

from PIL import Image, ImageDraw, ImageFilter, ImageChops
import numpy as np

REPO_ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
LOGOS = os.path.join(REPO_ROOT, "Logos")
EXPORTS = os.path.join(LOGOS, "Game_LastSignal", "Exports")
ICONS = os.path.join(LOGOS, "Game_LastSignal", "Application_Icon")
ANIM = os.path.join(LOGOS, "Game_LastSignal", "Animations")
UNITY_ART = os.path.join(REPO_ROOT, "UnityProject", "Assets", "_Project", "Resources", "Branding")
APP_ICON = os.path.join(REPO_ROOT, "UnityProject", "Assets", "_Project", "Art", "AppIcon")

SIGNAL = (63, 224, 255)
EMBER = (255, 108, 40)
DEEP = (6, 20, 27)
MID = (13, 42, 54)


def log(msg):
    print("[COMPOSE] " + msg)


def open_rgba(path):
    return Image.open(path).convert("RGBA")


def trim(image):
    """Crop to the visible alpha bounds so artwork fills its slot."""
    bbox = image.split()[3].getbbox()
    return image.crop(bbox) if bbox else image


def gradient(size, top, bottom, radial=0.0):
    w, h = size
    y = np.linspace(0.0, 1.0, h)[:, None]
    x = np.linspace(0.0, 1.0, w)[None, :]
    base = np.zeros((h, w, 3), dtype=np.float32)
    for c in range(3):
        base[:, :, c] = top[c] * (1.0 - y) + bottom[c] * y
    if radial > 0:
        cx, cy = 0.5, 0.42
        d = np.sqrt((x - cx) ** 2 * (w / h) ** 2 + (y - cy) ** 2)
        glow = np.clip(1.0 - d / radial, 0.0, 1.0) ** 2
        for c in range(3):
            base[:, :, c] += glow * 26.0 * (0.6 + 0.4 * c / 2.0)
    return Image.fromarray(np.clip(base, 0, 255).astype(np.uint8))


def vignette(image, strength=0.55):
    w, h = image.size
    y = np.linspace(-1.0, 1.0, h)[:, None]
    x = np.linspace(-1.0, 1.0, w)[None, :]
    r = np.sqrt(x * x + y * y) / 1.414
    mask = np.clip(1.0 - strength * (r ** 1.7), 0.0, 1.0)
    arr = np.asarray(image).astype(np.float32)
    arr *= mask[:, :, None]
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8))


def grain(image, amount=3.0, seed=11):
    rng = np.random.default_rng(seed)
    arr = np.asarray(image).astype(np.float32)
    noise = rng.normal(0.0, amount, arr.shape[:2])[:, :, None]
    arr += noise
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8))


def bloom(image, radius=40, strength=0.9):
    arr = np.asarray(image).astype(np.float32)
    alpha = arr[:, :, 3:4] / 255.0
    bright = arr[:, :, :3] * alpha
    glow = Image.fromarray(np.clip(bright, 0, 255).astype(np.uint8), "RGB")
    glow = glow.filter(ImageFilter.GaussianBlur(radius))
    return Image.fromarray(
        np.clip(np.asarray(glow).astype(np.float32) * strength, 0, 255).astype(np.uint8),
        "RGB")


def compose_presentation():
    canvas_size = (2560, 1440)
    bg = gradient(canvas_size, (12, 34, 44), (4, 11, 15), radial=0.85)
    bg = bg.convert("RGBA")

    logo = trim(open_rgba(os.path.join(EXPORTS, "LAST_SIGNAL_Logo_Transparent.png")))
    target_width = int(canvas_size[0] * 0.62)
    logo = logo.resize((target_width, int(logo.height * target_width / logo.width)),
                       Image.LANCZOS)

    # Soft cyan aura behind the emblem, matching the logo's own light.
    aura = Image.new("RGBA", canvas_size, (0, 0, 0, 0))
    ad = ImageDraw.Draw(aura)
    cx, cy = 1280, 470
    for r in range(420, 40, -20):
        a = int(16 * (1.0 - r / 460.0) ** 1.4)
        ad.ellipse([cx - r, cy - r * 0.85, cx + r, cy + r * 0.85],
                   fill=(SIGNAL[0], SIGNAL[1], SIGNAL[2], max(0, a)))
    aura = aura.filter(ImageFilter.GaussianBlur(60))
    bg = Image.alpha_composite(bg, aura)

    glow = bloom(logo, radius=34, strength=0.55).convert("RGBA")
    glow.putalpha(logo.split()[3].filter(ImageFilter.GaussianBlur(26)))
    pos = ((canvas_size[0] - logo.width) // 2, (canvas_size[1] - logo.height) // 2 + 40)
    bg.alpha_composite(glow, dest=(pos[0], pos[1]))
    bg.alpha_composite(logo, dest=(pos[0], pos[1]))

    bg = vignette(bg.convert("RGB"), 0.62)
    bg = grain(bg, 2.2)
    out = os.path.join(EXPORTS, "LAST_SIGNAL_Logo_Presentation.png")
    bg.save(out, optimize=True)
    log("presentation -> " + out)

    # Web/small variant used by the main menu.
    small = bg.resize((1280, 720), Image.LANCZOS)
    small.save(os.path.join(EXPORTS, "LAST_SIGNAL_Logo_Presentation_1280.png"),
               optimize=True)


def compose_menu_background():
    size = (1920, 1080)
    bg = gradient(size, (10, 30, 40), (3, 9, 13), radial=1.05).convert("RGBA")

    glyph = trim(open_rgba(os.path.join(EXPORTS, "LAST_SIGNAL_Glyph_Transparent.png")))
    target = int(size[1] * 0.58)
    ratio = target / glyph.height
    glyph = glyph.resize((max(1, int(glyph.width * ratio)), target), Image.LANCZOS)
    arr = np.asarray(glyph).astype(np.float32)
    arr[:, :, 0] *= 0.30
    arr[:, :, 1] *= 0.82
    arr[:, :, 2] *= 1.0
    arr[:, :, 3] *= 0.085
    glyph = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8))
    bg.alpha_composite(glyph, (int(size[0] * 0.62), int(size[1] * 0.20)))

    bg = vignette(bg.convert("RGB"), 0.72)
    bg = grain(bg, 2.0)
    bg.convert("RGB").save(
        os.path.join(UNITY_ART, "LAST_SIGNAL_Menu_Background.jpg"), quality=92)
    log("menu background -> " + UNITY_ART)


def compose_scrim():
    width, height = 512, 8
    x = np.linspace(0.0, 1.0, width)
    alpha = (np.clip(1.0 - x / 0.86, 0.0, 1.0) ** 1.55 * 238.0).astype(np.uint8)
    arr = np.zeros((height, width, 4), dtype=np.uint8)
    arr[:, :, 3] = alpha[None, :]
    image = Image.fromarray(arr)
    image.save(os.path.join(UNITY_ART, "LAST_SIGNAL_Menu_Scrim.png"), optimize=True)
    log("menu scrim -> " + UNITY_ART)


def rounded_mask(size, radius):
    mask = Image.new("L", size, 0)
    d = ImageDraw.Draw(mask)
    d.rounded_rectangle([0, 0, size[0] - 1, size[1] - 1], radius=radius, fill=255)
    return mask


def compose_icon(size=2048):
    plate = gradient((size, size), (18, 52, 66), (5, 14, 20), radial=1.15).convert("RGBA")

    # Inner rim light.
    rim = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    rd = ImageDraw.Draw(rim)
    inset = int(size * 0.055)
    rd.rounded_rectangle([inset, inset, size - inset, size - inset],
                         radius=int(size * 0.16), outline=(90, 190, 215, 90),
                         width=max(2, size // 300))
    plate = Image.alpha_composite(plate, rim)

    glyph = trim(open_rgba(os.path.join(EXPORTS, "LAST_SIGNAL_Glyph_Transparent.png")))
    target = int(size * 0.66)
    ratio = min(target / glyph.width, target / glyph.height)
    glyph = glyph.resize((int(glyph.width * ratio), int(glyph.height * ratio)),
                         Image.LANCZOS)
    # Drop shadow to lift the glyph off the plate.
    shadow = Image.new("RGBA", glyph.size, (0, 0, 0, 0))
    shadow.paste((0, 0, 0, 150), (0, 0), glyph.split()[3])
    shadow = shadow.filter(ImageFilter.GaussianBlur(size // 120))
    gx = (size - glyph.width) // 2
    gy = (size - glyph.height) // 2
    plate.alpha_composite(shadow, (gx + size // 120, gy + size // 90))

    glow = bloom(glyph, radius=size / 40, strength=0.8).convert("RGBA")
    glow.putalpha(glyph.split()[3].filter(ImageFilter.GaussianBlur(size / 90)))
    plate.alpha_composite(glow, (gx, gy))
    plate.alpha_composite(glyph, (gx, gy))

    mask = rounded_mask((size, size), int(size * 0.205))
    plate.putalpha(mask)

    out = os.path.join(ICONS, "LAST_SIGNAL_Icon_Plate_2048.png")
    plate.save(out, optimize=True)
    log("icon plate -> " + out)

    # Transparent variant: the glyph alone on a clear field, for stores,
    # overlays and any context that supplies its own plate.
    clear = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    clear.alpha_composite(glyph, (gx, gy))
    clear.save(os.path.join(ICONS, "LAST_SIGNAL_Icon_Transparent_2048.png"),
               optimize=True)
    log("icon transparent -> " + ICONS)
    return plate


def write_ico(images, path):
    """Multi-size ICO with embedded PNG payloads (Vista and later)."""
    entries, payloads, offset = [], [], 6 + 16 * len(images)
    for img in images:
        import io
        buf = io.BytesIO()
        img.save(buf, format="PNG")
        data = buf.getvalue()
        w, h = img.size
        entries.append(struct.pack("<BBBBHHII",
                                   0 if w >= 256 else w,
                                   0 if h >= 256 else h,
                                   0, 0, 1, 32, len(data), offset))
        payloads.append(data)
        offset += len(data)
    with open(path, "wb") as handle:
        handle.write(struct.pack("<HHH", 0, 1, len(images)))
        for entry in entries:
            handle.write(entry)
        for data in payloads:
            handle.write(data)
    log("ico -> " + path)


def export_icon_set(plate):
    sizes = [1024, 512, 256, 128, 64, 48, 32, 16]
    images = {}
    for s in sizes:
        img = plate.resize((s, s), Image.LANCZOS)
        images[s] = img
        img.save(os.path.join(ICONS, "LAST_SIGNAL_Icon_%d.png" % s), optimize=True)

    write_ico([images[s] for s in (256, 128, 64, 48, 32, 16)],
              os.path.join(ICONS, "LAST_SIGNAL.ico"))

    iconset = os.path.join(ICONS, "LAST_SIGNAL.iconset")
    os.makedirs(iconset, exist_ok=True)
    pairs = [("16x16", 16), ("16x16@2x", 32), ("32x32", 32), ("32x32@2x", 64),
             ("128x128", 128), ("128x128@2x", 256), ("256x256", 256),
             ("256x256@2x", 512), ("512x512", 512), ("512x512@2x", 1024)]
    for name, s in pairs:
        plate.resize((s, s), Image.LANCZOS).save(
            os.path.join(iconset, "icon_%s.png" % name), optimize=True)
    os.system('iconutil -c icns "%s" -o "%s"' %
              (iconset, os.path.join(ICONS, "LAST_SIGNAL.icns")))
    log("icns written")


def export_unity_art(plate):
    os.makedirs(UNITY_ART, exist_ok=True)
    logo = trim(open_rgba(os.path.join(EXPORTS, "LAST_SIGNAL_Logo_Transparent.png")))
    logo.resize((1600, 800), Image.LANCZOS).save(
        os.path.join(UNITY_ART, "LAST_SIGNAL_Logo.png"), optimize=True)
    plate.resize((1024, 1024), Image.LANCZOS).save(
        os.path.join(UNITY_ART, "LAST_SIGNAL_Icon_1024.png"), optimize=True)
    glyph = trim(open_rgba(os.path.join(EXPORTS, "LAST_SIGNAL_Glyph_Transparent.png")))
    glyph.resize((512, 512), Image.LANCZOS).save(
        os.path.join(UNITY_ART, "LAST_SIGNAL_Glyph.png"), optimize=True)
    presentation = open_rgba(os.path.join(EXPORTS, "LAST_SIGNAL_Logo_Presentation_1280.png"))
    presentation.convert("RGB").resize((1920, 1080), Image.LANCZOS).save(
        os.path.join(UNITY_ART, "LAST_SIGNAL_Menu_Background.jpg"), quality=90)
    log("unity art -> " + UNITY_ART)

    os.makedirs(APP_ICON, exist_ok=True)
    for s in (1024, 512, 256, 128, 64, 48, 32, 16):
        plate.resize((s, s), Image.LANCZOS).save(
            os.path.join(APP_ICON, "LAST_SIGNAL_AppIcon_%d.png" % s), optimize=True)
    log("unity app icons -> " + APP_ICON)


def main():
    for folder in (EXPORTS, ICONS, ANIM):
        os.makedirs(folder, exist_ok=True)
    compose_presentation()
    plate = compose_icon()
    export_icon_set(plate)
    export_unity_art(plate)
    compose_menu_background()
    compose_scrim()
    log("done")


if __name__ == "__main__":
    main()

#!/usr/bin/env python3
"""Stage37.1: pixel comparison of two render folders written by ParkStage371ShaderRender (same items layout).
Usage: python3 -I Tools/Stage371/compare_renders.py <dirA> <dirB> <outJson> [diffImageDir]
For every PNG present in both folders: mean/max absolute difference (0..255 per channel), and the share of pixels
whose largest channel difference exceeds 1, 4 and 16. Optionally writes |A-B| x8 images."""
import json
import os
import sys

import numpy as np
from PIL import Image


def main(a, b, out, diff_dir=None):
    res = {}
    for f in sorted(os.listdir(a)):
        if not f.endswith(".png") or not os.path.exists(os.path.join(b, f)):
            continue
        x = np.asarray(Image.open(os.path.join(a, f)).convert("RGB")).astype(int)
        y = np.asarray(Image.open(os.path.join(b, f)).convert("RGB")).astype(int)
        d = np.abs(x - y)
        m = d.max(axis=2)
        res[f] = {"meanAbs": round(float(d.mean()), 4), "max": int(d.max()),
                  "pixelsOver1": round(float((m > 1).mean()), 5), "pixelsOver4": round(float((m > 4).mean()), 5),
                  "pixelsOver16": round(float((m > 16).mean()), 5)}
        if diff_dir:
            os.makedirs(diff_dir, exist_ok=True)
            Image.fromarray(np.clip(d * 8, 0, 255).astype(np.uint8)).save(os.path.join(diff_dir, f))
        print(f, res[f])
    json.dump({"a": a, "b": b, "images": res}, open(out, "w"), indent=1)


if __name__ == "__main__":
    main(*sys.argv[1:])

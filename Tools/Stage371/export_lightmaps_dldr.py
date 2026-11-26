#!/usr/bin/env python3
"""Stage37.1: export the original lightmap atlases exactly as the APK stores them, for the restored GLSL shaders.

The game's GLES3 programs decode lightmaps as double-LDR (unity_Lightmap_HDR.x * rgb), because the APK lightmaps
are Texture2D objects with m_LightmapFormat = 1 (DoubleLDR). The project's Radiance .hdr copies are re-encoded by the
Standalone importer as RGBM (unity_Lightmap_HDR = (5,1,0,1)), which that code cannot read. This tool writes, per
lightmap referenced by Assets/ParkProject/Recovery356/SceneLighting.json, the APK Texture2D image data byte-for-byte
(compressed format and full mip chain as stored) plus its metadata; ParkStage371DldrLightmaps (editor) turns them into
Texture2D assets with the same format, mips, sampler settings and m_LightmapFormat.
It also decodes mip 0 and checks it against the Stage35.6 PNG decode of the same texture.

Usage: python3 -I Tools/Stage371/export_lightmaps_dldr.py <apkDir> <projectDir>
"""
import hashlib
import json
import os
import sys

import numpy as np
import texture2ddecoder
import UnityPy
from PIL import Image

ASTC_BLOCKS = {48: (4, 4), 49: (5, 5), 50: (6, 6), 51: (8, 8), 52: (10, 10), 53: (12, 12)}


def main(apk, project):
    lighting = json.load(open(os.path.join(project, "Assets/ParkProject/Recovery356/SceneLighting.json")))
    out_dir = os.path.join(project, "Assets/ParkProject/Stage371_Generated/LightmapsDLDR/Source")
    os.makedirs(out_dir, exist_ok=True)
    rows = []
    keys = sorted({m["colorKey"] for s in lighting["scenes"] for m in s["maps"] if m.get("colorKey")})
    envs = {}
    for key in keys:
        file, pid = key.rsplit(":", 1)
        env = envs.setdefault(file, UnityPy.load(os.path.join(apk, file)))
        obj = next(o for o in env.objects if o.path_id == int(pid))
        tex = obj.read()
        tree = obj.read_typetree()
        fmt = tree["m_TextureFormat"]
        assert fmt in ASTC_BLOCKS, f"{key}: format {fmt} not handled"
        bw, bh = ASTC_BLOCKS[fmt]
        data = bytes(tex.image_data)
        w, h, mips = tree["m_Width"], tree["m_Height"], tree["m_MipCount"]
        expected = 0
        for m in range(mips):
            mw, mh = max(1, w >> m), max(1, h >> m)
            expected += ((mw + bw - 1) // bw) * ((mh + bh - 1) // bh) * 16
        assert len(data) == expected, f"{key}: {len(data)} bytes, expected {expected} for {mips} mips"
        # mip 0 decoded must equal the Stage35.6 PNG (which was produced from the same bytes)
        mip0 = ((w + bw - 1) // bw) * ((h + bh - 1) // bh) * 16
        bgra = np.frombuffer(texture2ddecoder.decode_astc(data[:mip0], w, h, bw, bh), np.uint8).reshape(h, w, 4)
        rgba = bgra[:, :, [2, 1, 0, 3]][::-1]  # Unity texture rows are bottom-up, PNG rows top-down
        name = "texture_" + file.replace(".", "_") + "_" + pid
        png = os.path.join(project, "Assets/ParkProject/Stage356_Generated/Lightmaps", name + ".png")
        png_px = np.asarray(Image.open(png).convert("RGBA"))
        same = bool(np.array_equal(png_px, rgba))
        maxdiff = int(np.abs(png_px.astype(int) - rgba.astype(int)).max())
        with open(os.path.join(out_dir, name + ".bytes"), "wb") as f:
            f.write(data)
        rows.append({"key": key, "name": name, "apkName": tree["m_Name"], "width": w, "height": h, "mipCount": mips,
                     "textureFormat": fmt, "lightmapFormat": tree["m_LightmapFormat"], "colorSpace": tree["m_ColorSpace"],
                     "filterMode": tree["m_TextureSettings"]["m_FilterMode"], "aniso": tree["m_TextureSettings"]["m_Aniso"],
                     "mipBias": tree["m_TextureSettings"]["m_MipBias"], "wrapU": tree["m_TextureSettings"]["m_WrapU"],
                     "wrapV": tree["m_TextureSettings"]["m_WrapV"], "bytes": len(data),
                     "sha256": hashlib.sha256(data).hexdigest(), "mip0EqualsStage356Png": same, "mip0MaxDiffVsPng": maxdiff})
        print(f"{key} {tree['m_Name']} {w}x{h} fmt {fmt} mips {mips} lightmapFormat {tree['m_LightmapFormat']} -> {name}.bytes; mip0 == PNG: {same} (max diff {maxdiff})")
    with open(os.path.join(out_dir, "LightmapsDLDR.json"), "w") as f:
        json.dump({"tool": "Tools/Stage371/export_lightmaps_dldr.py", "lightmaps": rows}, f, indent=1)
        f.write("\n")


if __name__ == "__main__":
    main(*sys.argv[1:])
